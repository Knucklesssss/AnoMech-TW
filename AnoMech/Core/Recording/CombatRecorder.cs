using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Numerics;
using System.Text;
using AnoMech.Pointers;
using FFXIVClientStructs.FFXIV.Client.Game.Character;
using FFXIVClientStructs.FFXIV.Client.Game.Object;
using Dalamud.Game.ClientState.Objects.Types;
using Dalamud.Hooking;

namespace AnoMech.Core.Recording;

/// <summary>
/// 真副本錄影機：保存封包與客戶端狀態；擷取覆蓋以 start.coverage 為準。
///
/// 為什麼要它：FFLogs 給得到「什麼時候放了什麼招」，但**給不到座標**，也給不到
/// BNpcBase（決定模型）、頭標、連線、塔的位置、場地 MapEffect。這些只有在
/// client 端當場錄才有。兩者互補——FFLogs 對時間軸，這支對空間與 id。
///
/// id 有兩種、兩種都要記：`snap` 走 GameObjectId，封包（cast／control）走 EntityId。
/// 只記一種就無法把「誰放的招」對到「誰站在哪」——obj 事件同時帶兩者當作對照表。
///
/// 錄什麼（全部帶相對秒數）：
///   spawn / despawn  物件生滅（BNpcBase、BNpcName、座標、朝向、半徑、TimelineState）
///   cast             施法開始（actionId、詠唱長度、目標、施法者座標與朝向）
///   control          ActorControl（頭標 / 連線 / tether / director 類事件）
///   mapeffect        場地外觀變化（就是換階段場景的那個機制）
///   status           玩家與隊友身上的 buff/debuff 增減
///   snap             每 100ms 一次的全體座標快照（站位就是從這裡還原）
///
/// 安全性：所有 hook 一律呼叫 Original，detour 內全程 try/catch——
/// 錄影是診斷工具，**絕不能因為它讓遊戲出事**。
/// </summary>
internal sealed unsafe partial class CombatRecorder : IDisposable
{
    private const float SnapshotIntervalSeconds = 0.1f;
    private const int MaximumDirectorDataBytes = 64 * 1024;

    private readonly Hook<PacketDispatcherPointers.HandleActorCastPacketDelegate>? castHook;
    private readonly Hook<PacketDispatcherPointers.HandleActorControlPacketDelegate>? controlHook;
    private readonly Hook<PacketDispatcherPointers.HandleSpawnObjectPacketDelegate>? spawnHook;
    private readonly Hook<ReceiveActionEffectDelegate>? effectHook;
    private readonly Hook<Pointers.EventFrameworkPointers.SetDirectorDataDelegate>? dirDataHook;
    // 特效三通道（2026-08-21 補，維護者：「特效等等都必須要抓」）。三個 sig 都是
    // 模擬端自己在呼叫的 TC 已驗證函式（VfxFunctions），拿來掛 hook 零新增風險。
    private readonly Hook<Pointers.VfxDataPointers.CreateActorCharacterVfxDelegate>? actorVfxHook;
    private readonly Hook<Pointers.VfxObjectPointers.CreateDelegate>? staticVfxHook;
    private readonly Hook<Pointers.VfxDataPointers.DtorDelegate>? actorVfxDtorHook;
    private readonly Hook<Pointers.VfxObjectPointers.UpdateDelegate>? staticVfxUpdateHook;
    private Hook<CleanupRenderDelegate>? staticVfxCleanupHook;
    private readonly Hook<Pointers.VfxContainerPointers.SetTetherDelegate>? tetherHook;

    // ActionEffect＝招式**實際落下**。瞬發技（無詠唱條）永遠不會經過 HandleActorCastPacket，
    // 只有這條路徑才錄得到。2026-08-19 實證：牙尾連旋讀完後真正造成傷害的
    // 銳牙大迴旋(26389)／邪尾大迴旋(26390) 在整份錄影的 cast 事件裡**一次都沒有**，
    // 因為它們是瞬發 —— 少了這個 hook，所有瞬發機制在資料裡都不存在。
    // VfxObjectCompat.CleanupRender has the verified vtable[1] signature. The hook is
    // installed lazily from a live VfxObject rather than guessing a standalone native sig.
    private unsafe delegate void CleanupRenderDelegate(
        FFXIVClientStructs.FFXIV.Client.Graphics.Scene.VfxObject* thisPtr);

    private readonly VfxCaptureTracker vfxTracker = new();
    private bool cleanupRenderHookAttempted;
    private bool vfxTrackingCappedLogged;
    private int captureSeq;
    // Native VFX may arrive on another thread or after a new session started.
    // A cause is valid only on the originating thread and for the same writer.
    [ThreadStatic]
    private static (CombatRecorder? Owner, RecordingWriter? Writer, int Sequence) activeCauseSeq;
    private int? CurrentCauseSequence =>
        ReferenceEquals(activeCauseSeq.Owner, this) && ReferenceEquals(activeCauseSeq.Writer, writer)
            ? activeCauseSeq.Sequence : null;
    // VfxObjectCompat proves CleanupRender at vtable[1]; the partial hook code reads this
    // address only while a live object is in hand.
    private const int CleanupRenderVtblIndex = 1;
    private unsafe delegate void ReceiveActionEffectDelegate(
        uint casterEntityId, Character* caster, Vector3* targetPos,
        ActionEffectHandler.Header* header, ActionEffectHandler.TargetEffects* effects,
        GameObjectId* targetIds);

    private RecordingWriter? writer;
    private readonly object recordingGate = new();
    private long startedAt;
    private float sinceSnapshot;
    private readonly Dictionary<ulong, string> knownObjects = new();
    private readonly Dictionary<ulong, RecordedObjectState> knownObjectStates = new();
    private readonly Dictionary<ulong, Dictionary<(uint StatusId, uint SourceId), RecordedStatus>> knownStatuses = new();
    private readonly Dictionary<(uint StatusId, uint SourceId), RecordedStatus> sampledStatuses = new();
    private readonly List<(uint StatusId, uint SourceId)> removedStatuses = new();

    private readonly record struct RecordedStatus(uint SourceId, ushort Param, float RemainingTime);

    public bool IsRecording
    {
        get
        {
            lock (recordingGate) return writer?.IsHealthy == true;
        }
    }

    public string? CurrentPath { get; private set; }
    public int EventCount { get; private set; }
    public string? LastError { get; private set; }
    public int WriteErrorCount { get; private set; }

    /// <summary>每類事件的計數。回傳快照，避免 UI 列舉時撞上 hook 執行緒的寫入。</summary>
    public IReadOnlyDictionary<string, int> Counts
    {
        get
        {
            lock (recordingGate) return new Dictionary<string, int>(counts);
        }
    }
    private readonly Dictionary<string, int> counts = new();

    /// <summary>
    /// 錄影資料的 schema 版本。轉換器靠它判斷這份錄影有沒有 eff／omenDelay／targetable
    /// 等後補欄位——**沒有版本號的錄影缺欄時零訊號**：轉換器照跑、場景照播、
    /// 畫面上看不出來（2026-09-02 稽核：FRU 8/28、8/30 與 M8S 8/30 三份全部缺欄且無人察覺）。
    /// </summary>
    public const int SchemaVersion = 3; // native header／VFX identity、transform、lifetime、cause

    /// <summary>每場錄影各 hook 的掛載／有效捕獲兩態。</summary>
    public IReadOnlyDictionary<string, (bool Live, bool Fired)> HookStates
    {
        get
        {
            lock (recordingGate)
            {
                return new Dictionary<string, (bool, bool)>
                {
                    ["cast"] = (castHook != null, hookFired.Contains("cast")),
                    ["control"] = (controlHook != null, hookFired.Contains("control")),
                    ["actorVfx"] = (actorVfxHook != null, hookFired.Contains("actorVfx")),
                    ["actorVfxDtor"] = (actorVfxDtorHook != null, hookFired.Contains("actorVfxDtor")),
                    ["staticVfx"] = (staticVfxHook != null, hookFired.Contains("staticVfx")),
                    ["staticVfxUpdate"] = (staticVfxUpdateHook != null, hookFired.Contains("staticVfxUpdate")),
                    ["staticVfxCleanup"] = (staticVfxCleanupHook != null, hookFired.Contains("staticVfxCleanup")),
                    ["spawn"] = (spawnHook != null, hookFired.Contains("spawn")),
                    ["effect"] = (effectHook != null, hookFired.Contains("effect")),
                    ["dirdata"] = (dirDataHook != null, hookFired.Contains("dirdata")),
                    ["tether"] = (tetherHook != null, hookFired.Contains("tether")),
                };
            }
        }
    }

    private readonly HashSet<string> hookFired = new();
    private int observedWriterErrorCount;

    private readonly record struct RecordedObjectState(
        bool Targetable, bool Visible, uint ModelChara, float Scale, float Hitbox,
        ulong WMain, ulong WOff, string Name, uint NameId);

    /// <summary>ActorControl 裡的接線類別（cat 35＝設定接線）計數。tether 自檢的對照組。</summary>
    private int controlCat35Count;

    public CombatRecorder()
    {
        castHook = TryHook(PacketDispatcherPointers.HandleActorCastPacket, CastDetour, nameof(castHook));
        controlHook = TryHook(PacketDispatcherPointers.HandleActorControlPacket, ControlDetour, nameof(controlHook));
        spawnHook = TryHook(PacketDispatcherPointers.HandleSpawnObjectPacket, SpawnDetour, nameof(spawnHook));
        try
        {
            var addr = (nint)ActionEffectHandler.MemberFunctionPointers.Receive;
            effectHook = Plugin.GameInterop.HookFromAddress<ReceiveActionEffectDelegate>(addr, EffectDetour);
            effectHook.Enable();
        }
        catch (Exception ex)
        {
            Plugin.Log.Warning($"[CombatRecorder] ActionEffect hook 掛載失敗，瞬發技不會被錄到：{ex.Message}");
        }
        // SetDirectorData＝director 二進位資料流（2026-08-21 補）：階段／場景狀態的
        // 最後一個未錄通道——EnvControl 已實證只管眼球動畫，場地變換不在裡面。
        dirDataHook = TryHook(Pointers.EventFrameworkPointers.SetDirectorData, DirDataDetour, nameof(dirDataHook));
        actorVfxHook = TryHook(Pointers.VfxDataPointers.ActorVfxCreate, ActorVfxDetour, nameof(actorVfxHook));
        staticVfxHook = TryHook(Pointers.VfxObjectPointers.Create, StaticVfxDetour, nameof(staticVfxHook));
        actorVfxDtorHook = TryHook(Pointers.VfxDataPointers.Dtor, ActorVfxDtorDetour, nameof(actorVfxDtorHook));
        staticVfxUpdateHook = TryHook(Pointers.VfxObjectPointers.Update, StaticVfxUpdateDetour, nameof(staticVfxUpdateHook));
        tetherHook = TryHook(Pointers.VfxContainerPointers.SetTether, TetherDetour, nameof(tetherHook));
        // NPC 戰鬥台詞（2026-08-21 盤點補）：boss 喊話常是機制預告（「聚集吧——」），
        // 復刻演出要有。只收 NPC 對話類，玩家聊天一個字都不碰（隱私＋雜訊）。
        Plugin.ChatGui.ChatMessage += OnChatMessage;
    }

    private void OnChatMessage(Dalamud.Game.Text.XivChatType type, int timestamp,
                               ref Dalamud.Game.Text.SeStringHandling.SeString sender,
                               ref Dalamud.Game.Text.SeStringHandling.SeString message, ref bool isHandled)
    {
        try
        {
            if (writer == null) return;
            if (type is not (Dalamud.Game.Text.XivChatType.NPCDialogue
                          or Dalamud.Game.Text.XivChatType.NPCDialogueAnnouncements)) return;
            Write("chat", $"\"type\":{(ushort)type},\"who\":\"{Escape(sender.TextValue)}\","
                        + $"\"text\":\"{Escape(message.TextValue)}\"");
        }
        catch { }
    }

    private static string CStr(byte* p)
    {
        var n = 0;
        while (n < 128 && p[n] != 0) n++;
        return Encoding.UTF8.GetString(p, n);
    }

    private uint recordingTerritory;

    public void Start(string reason)
    {
        if (Plugin.GameInstance.World.Map.IsInInstance || Plugin.ObjectTable.LocalPlayer == null)
        {
            LastError = "請登入並離開模擬場景後再開始錄製。";
            return;
        }
        // 進副本會觸發兩次起錄（TerritoryChanged 一次、DutyStarted 再一次），
        // 同一個 territory 已經在錄就沿用，不重起。
        var territoryNow = Plugin.ClientState.TerritoryType;
        lock (recordingGate)
        {
            if (writer?.IsHealthy == true && recordingTerritory == territoryNow)
            {
                Plugin.Log.Information($"[錄影] 已在錄同一個 territory（{territoryNow}），沿用（{reason}）");
                return;
            }

            StopLocked();
            ResetSessionLocked();

            RecordingWriter? opened = null;
            var territory = Plugin.ClientState.TerritoryType;
            var directory = Path.Combine(Plugin.PluginInterface.ConfigDirectory.FullName, "recordings");
            var baseName = $"{DateTime.Now:yyyyMMdd-HHmmss}-t{territory}";
            var path = Path.Combine(directory, $"{baseName}.jsonl.inprogress");
            CurrentPath = path;
            try
            {
                Directory.CreateDirectory(directory);
                opened = OpenUniqueWriter(directory, baseName, out path);
                CurrentPath = path;
                writer = opened;
                startedAt = Stopwatch.GetTimestamp();
                recordingTerritory = territory;

                // start 本身也必須成功寫入，否則這場不應顯示成正在錄影。
                if (WriteCoreLocked(opened, "start",
                        $"\"reason\":\"{Escape(reason)}\",\"territory\":{territory},"
                      + $"\"ver\":{SchemaVersion},\"plugin\":\"{Escape(PluginVersion)}\",\"seal\":\"rename-v1\","
                      + $"\"timebase\":\"monotonic\",\"snapshotInterval\":{F(SnapshotIntervalSeconds)},"
                      + "\"coverage\":{\"actorAnimation\":\"sampled\",\"bgmState\":\"sampled\","
                      + "\"layoutIdentity\":\"sampled\",\"soundLifecycle\":\"unavailable\","
                      + "\"animationLifecycle\":\"unavailable\",\"layoutLifecycle\":\"unavailable\"}") == 0)
                {
                    Plugin.Log.Information($"[錄影] 起錄標頭寫入失敗：{CurrentPath}");
                    return;
                }

                Plugin.Log.Information($"[錄影] 開始：{CurrentPath}（{reason}）");
            }
            catch (Exception ex)
            {
                if (opened != null)
                {
                    opened.Close();
                    SyncWriterDiagnosticsLocked(opened);
                }
                writer = null;
                CurrentPath = path;
                RecordExternalErrorLocked(ex);
                ResetCaptureStateLocked();
                Plugin.Log.Information($"[錄影] 開始失敗：{ex.Message}");
            }
        }
    }

    private static RecordingWriter OpenUniqueWriter(string directory, string baseName, out string path)
    {
        path = Path.Combine(directory, $"{baseName}.jsonl.inprogress");
        for (var suffix = 0; suffix < 10000; suffix++)
        {
            var finalizedPath = Path.Combine(directory, suffix == 0
                ? $"{baseName}.jsonl"
                : $"{baseName}-{suffix}.jsonl");
            path = finalizedPath + ".inprogress";
            if (File.Exists(finalizedPath) || Directory.Exists(finalizedPath)) continue;
            FileStream stream;
            try
            {
                stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.Read,
                                        4096, FileOptions.SequentialScan);
            }
            catch (IOException) when (File.Exists(path) || Directory.Exists(path))
            {
                // Only an existing path is a collision. Permission, quota, and other I/O
                // errors are rethrown and become visible through LastError.
                continue;
            }

            try
            {
                var text = new StreamWriter(stream, new UTF8Encoding(false), 4096)
                {
                    // Keep each successful line immediately visible; Tick still calls Flush
                    // explicitly to surface stream errors at the normal 100ms boundary.
                    AutoFlush = true,
                };
                return new RecordingWriter(text);
            }
            catch
            {
                stream.Dispose();
                throw;
            }
        }

        throw new IOException($"錄影檔名碰撞超過上限：{baseName}");
    }

    /// <summary>插件版號（AssemblyVersion）。寫進 start 事件當作「這份錄影錄得到什麼」的依據。</summary>
    private static string PluginVersion =>
        typeof(CombatRecorder).Assembly.GetName().Version?.ToString() ?? "0.0.0.0";

    public void Stop()
    {
        lock (recordingGate) StopLocked();
    }

    private void StopLocked()
    {
        var current = writer;
        if (current == null)
        {
            ResetCaptureStateLocked();
            return;
        }

        FlushActionMetadataLocked();
        if (!ReferenceEquals(writer, current)) return;

        // Flush before writing stop so a pending stream failure cannot be hidden by a
        // deceptively complete stop event. Stop.events is deliberately the pre-stop count.
        if (!current.TryFlush())
        {
            SyncWriterDiagnosticsLocked(current);
            FailWriterLocked(current);
            return;
        }

        var eventsBeforeStop = EventCount;
        var tetherCount = counts.GetValueOrDefault("tether");
        if (controlCat35Count > 0 && tetherCount == 0)
            Plugin.Log.Information($"[錄影] ⚠ tether hook 掛上但整場沒觸發（cat35={controlCat35Count}）"
                         + "——接線資料只剩 ActorControl 一條證據，見 BACKLOG P-099");

        var stop = WriteCoreLocked(current, "stop",
            $"\"events\":{eventsBeforeStop},\"errors\":{WriteErrorCount},\"complete\":true");
        if (stop == 0 || !ReferenceEquals(writer, current)) return;

        var flushed = current.TryFlush();
        SyncWriterDiagnosticsLocked(current);
        var closed = current.Close();
        SyncWriterDiagnosticsLocked(current);
        writer = null;
        ResetCaptureStateLocked();

        if (!flushed || !closed)
        {
            Plugin.Log.Information($"[錄影] ⚠ 封口失敗（{CurrentPath}）：{LastError}");
            return;
        }

        // Publish a sealed .jsonl only after every writer operation, including Close,
        // succeeded. A failed finalization remains .inprogress and converters reject it.
        try
        {
            var pendingPath = CurrentPath ?? throw new InvalidOperationException("錄影路徑遺失");
            var finalizedPath = pendingPath[..^".inprogress".Length];
            File.Move(pendingPath, finalizedPath); // Never overwrite a previous recording.
            CurrentPath = finalizedPath;
        }
        catch (Exception ex)
        {
            RecordExternalErrorLocked(ex);
            Plugin.Log.Information($"[錄影] 封口發布失敗，保留未封口原始檔：{CurrentPath}");
            return;
        }

        Plugin.Log.Information($"[錄影] 結束：{CurrentPath}，共 {eventsBeforeStop} 筆，完整=true");
    }

    private void ResetSessionLocked()
    {
        EventCount = 0;
        counts.Clear();
        LastError = null;
        WriteErrorCount = 0;
        observedWriterErrorCount = 0;
        hookFired.Clear();
        knownObjects.Clear();
        knownObjectStates.Clear();
        knownStatuses.Clear();
        knownActions.Clear();
        pendingActionMetadata.Clear();
        ResetStateCaptureLocked();
        lastPartySignature = "";
        lastWeather = 255;
        castingNow.Clear();
        lastWaymarkSig = "";
        targetNow.Clear();
        controlCat35Count = 0;
        vfxTracker.Reset();
        captureSeq = 0;
        activeCauseSeq = default;
        vfxTrackingCappedLogged = false;
        sinceSnapshot = 0f;
    }

    private void ResetCaptureStateLocked()
    {
        vfxTracker.Reset();
        knownActions.Clear();
        pendingActionMetadata.Clear();
        ResetStateCaptureLocked();
        captureSeq = 0;
        activeCauseSeq = default;
        sinceSnapshot = 0f;
    }

    private void RecordExternalErrorLocked(Exception ex)
    {
        WriteErrorCount++;
        LastError = $"{ex.GetType().Name}: {ex.Message}";
        Plugin.Log.Information($"[錄影] I/O 錯誤：{LastError}");
    }

    private void SyncWriterDiagnosticsLocked(RecordingWriter current)
    {
        var errors = current.ErrorCount;
        if (errors > observedWriterErrorCount)
        {
            WriteErrorCount += errors - observedWriterErrorCount;
            observedWriterErrorCount = errors;
        }
        if (current.LastError != null) LastError = current.LastError;
    }

    private void FailWriterLocked(RecordingWriter failed)
    {
        SyncWriterDiagnosticsLocked(failed);
        if (ReferenceEquals(writer, failed)) writer = null;
        failed.Close();
        SyncWriterDiagnosticsLocked(failed);
        Plugin.Log.Information($"[錄影] 寫入失敗，已停止錄影（{CurrentPath}）：{LastError}");
        ResetCaptureStateLocked();
    }

    // ── 每幀 ──────────────────────────────────────────────────────────────

    public void Tick(float deltaSeconds)
    {
        lock (recordingGate)
        {
            if (writer?.IsHealthy != true) return;
            try
            {
                if (!float.IsFinite(deltaSeconds) || deltaSeconds <= 0f) return;
                sinceSnapshot += deltaSeconds;
                if (sinceSnapshot < SnapshotIntervalSeconds) return;
                sinceSnapshot %= SnapshotIntervalSeconds;
                PollWeather();
                PollWaymarks();
                PollBgmState();
                PollLayoutState();
                PollTargets();
                PollCombo();
                TrackParty();
                PollCasts();
                Snapshot();
                FlushActionMetadataLocked();
                FlushRecording();
            }
            catch (Exception ex)
            {
                Write("capture-gap", $"\"channel\":\"snapshot\",\"reason\":\"{Escape(ex.Message)}\"");
                Plugin.Log.Warning($"[錄影] 快照失敗，已標記資料缺口：{ex.Message}");
            }
        }
    }

    private bool FlushRecording()
    {
        lock (recordingGate)
        {
            var current = writer;
            if (current?.IsHealthy != true) return false;
            if (current.TryFlush()) return true;
            SyncWriterDiagnosticsLocked(current);
            FailWriterLocked(current);
            return false;
        }
    }

    public void Dispose()
    {
        Stop();
        Plugin.ChatGui.ChatMessage -= OnChatMessage;
        castHook?.Dispose();
        controlHook?.Dispose();
        actorVfxDtorHook?.Dispose();
        staticVfxUpdateHook?.Dispose();
        staticVfxCleanupHook?.Dispose();
        spawnHook?.Dispose();
        effectHook?.Dispose();
        dirDataHook?.Dispose();
        actorVfxHook?.Dispose();
        staticVfxHook?.Dispose();
        tetherHook?.Dispose();
    }
}
