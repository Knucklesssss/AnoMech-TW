using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using FFXIVClientStructs.FFXIV.Client.Game.Character;
using FFXIVClientStructs.FFXIV.Client.Game.Object;
using Dalamud.Game.ClientState.Objects.SubKinds;
using Dalamud.Game.ClientState.Objects.Types;

namespace AnoMech.Core.Recording;

internal sealed unsafe partial class CombatRecorder
{
    // ── 天氣（2026-08-21 補）：副本天氣由 director 下發、不在 WeatherRate 表，
    //    P3 場景外觀的天氣層只有執行期抓得到——變化時記一筆 id。
    private byte lastWeather = 255;

    private unsafe void PollWeather()
    {
        var wm = FFXIVClientStructs.FFXIV.Client.Game.WeatherManager.Instance();
        if (wm == null) return;
        var w = wm->GetCurrentWeather();
        if (w == lastWeather) return;
        lastWeather = w;
        Write("weather", $"\"id\":{w}");
        Plugin.Log.Information($"[錄影] 天氣 → {w}");
    }

    private readonly HashSet<ulong> seenThisSnap = new();

    // ── 場地標點（2026-08-21 盤點補）：攻略站位以 A/B/C/D/1-4 為座標系，
    //    錄影裡的走位要對回攻略敘述（「A 塔」「1 標分攤」）就得知道標點在哪。
    //    只在變化時寫一筆（開場擺好後整場不動是常態）。
    private string lastWaymarkSig = "";

    private void PollWaymarks()
    {
        var mc = FFXIVClientStructs.FFXIV.Client.Game.UI.MarkingController.Instance();
        if (mc == null) return;
        var sb = new StringBuilder("\"w\":[");
        for (int i = 0; i < 8; i++)
        {
            ref var m = ref mc->FieldMarkers[i];
            if (i > 0) sb.Append(',');
            if (m.Active)
                sb.Append($"[{i},{F(m.Position.X)},{F(m.Position.Y)},{F(m.Position.Z)}]");
            else
                sb.Append($"[{i}]");
        }
        sb.Append(']');
        var sig = sb.ToString();
        if (sig == lastWaymarkSig) return;
        lastWaymarkSig = sig;
        Write("waymark", sig);
    }

    // ── 敵方目標（2026-08-21 盤點補）：boss／小怪「正在瞄誰」＝順劈方向、
    //    引導判定、坦克互換的直接證據——朝向快照只給臉朝哪，不給鎖定誰。
    private readonly Dictionary<ulong, ulong> targetNow = new();

    private void PollTargets()
    {
        foreach (var obj in Plugin.ObjectTable)
        {
            if (obj is not IBattleNpc npc) continue;
            var tid = npc.TargetObjectId;
            if (targetNow.GetValueOrDefault(npc.GameObjectId) == tid) continue;
            targetNow[npc.GameObjectId] = tid;
            Write("target", $"\"id\":{npc.GameObjectId},\"target\":{tid}");
        }
    }

    // ── 連段欄位觀測（2026-08-22）：模擬區連段燈修不亮，需要「真伺服器環境下
    //    ActionManager.Combo 讀值」當對照組——若真戰鬥中這裡也讀不到連段變化，
    //    ＝TC CS 該欄位位移錯，模擬端就別再往那個位置想。
    private uint lastComboAction = uint.MaxValue;

    private unsafe void PollCombo()
    {
        var am = FFXIVClientStructs.FFXIV.Client.Game.ActionManager.Instance();
        if (am == null) return;
        var a = am->Combo.Action;
        if (a == lastComboAction) return;
        lastComboAction = a;
        Write("combo", $"\"action\":{a},\"timer\":{F(am->Combo.Timer)}");
    }

    private void Snapshot()
    {
        var sb = new StringBuilder();
        sb.Append("\"o\":[");
        var first = true;
        seenThisSnap.Clear();
        foreach (var obj in Plugin.ObjectTable)
        {
            if (obj.Address == IntPtr.Zero) continue;
            seenThisSnap.Add(obj.GameObjectId);
            var p = obj.Position;
            var nameId = obj is IBattleNpc bn ? bn.NameId : 0u;
            var owner = obj is IBattleNpc bn2 ? bn2.OwnerId : 0u;
            var lvl = obj is IBattleChara bc ? bc.Level : (byte)0;
            var job = obj is IPlayerCharacter pc ? pc.ClassJob.RowId : 0u;
            var isMe = obj.GameObjectId == (Plugin.ObjectTable.LocalPlayer?.GameObjectId ?? 0);

            // Appearance and draw state are sampled every snapshot so an NPC
            // actorstate row can represent targetability/visibility transitions.
            // 外觀／武器使用 TC 提供的完整 ModelId.Value；手動拼接會漏雙染色。
            var go = (GameObject*)obj.Address;
            var scale = go != null ? go->Scale : 0f;
            var hitbox = go != null ? go->HitboxRadius : 0f;
            var visible = go != null && go->DrawObject != null && go->DrawObject->IsVisible;
            uint modelChara = 0;
            ulong wMain = 0, wOff = 0;
            byte targetable = 0;
            if (obj is IBattleChara && obj.Address != nint.Zero)
            {
                var nbc = (BattleChara*)obj.Address;
                modelChara = (uint)nbc->ModelContainer.ModelCharaId;
                wMain = nbc->DrawData.Weapon(DrawDataContainer.WeaponSlot.MainHand).ModelId.Value;
                wOff = nbc->DrawData.Weapon(DrawDataContainer.WeaponSlot.OffHand).ModelId.Value;
                // 只有 IsTargetable 位元代表「真的可以選取」。整個 TargetableStatus != 0
                // 會把「退場中／暫時不可選取但還沒 despawn」的演員錄成可選取，而重播端的
                // SetTargetable(true) 又會把那個位元加回去 ⇒ 不可選取的轉換整段消失，
                // 而畫面上只是「這隻本來就能點」，看不出是錄影失真（BLIND-ASTRA-06）。
                targetable = (byte)((nbc->Character.GameObject.TargetableStatus
                                     & ObjectTargetableFlags.IsTargetable) != 0 ? 1 : 0);
            }

            // 新物件先補一筆 meta，之後快照只帶座標，檔案才不會爆。
            if (!knownObjects.ContainsKey(obj.GameObjectId))
            {
                knownObjects[obj.GameObjectId] = obj.Name.TextValue;
                Write("obj", $"\"id\":{obj.GameObjectId},\"entityId\":{obj.EntityId},\"kind\":{(int)obj.ObjectKind},"
                           + $"\"baseId\":{obj.BaseId},\"nameId\":{nameId},\"lv\":{lvl},\"owner\":{owner},"
                           + $"\"job\":{job},\"me\":{(isMe ? "true" : "false")},"
                           + $"\"scale\":{F(scale)},\"hitbox\":{F(hitbox)},\"modelChara\":{modelChara},"
                           + $"\"wMain\":{wMain},\"wOff\":{wOff},\"targetable\":{targetable},"
                           + $"\"visible\":{(visible ? "true" : "false")},"
                           + $"\"name\":\"{Escape(obj.Name.TextValue)}\","
                           + $"\"x\":{F(p.X)},\"y\":{F(p.Y)},\"z\":{F(p.Z)},\"r\":{F(obj.Rotation)}");
            }

            // NPC targetability/visibility and appearance can change without a
            // new object row. Emit only transitions for deterministic replay.
            if (obj is IBattleNpc)
            {
                var state = new RecordedObjectState(
                    targetable != 0, visible, modelChara, scale, hitbox, wMain, wOff,
                    obj.Name.TextValue, nameId);
                if (!knownObjectStates.TryGetValue(obj.GameObjectId, out var old) || old != state)
                {
                    knownObjectStates[obj.GameObjectId] = state;
                    Write("actorstate", $"\"id\":{obj.GameObjectId},\"nameId\":{state.NameId},"
                               + $"\"targetable\":{(state.Targetable ? "true" : "false")},"
                               + $"\"visible\":{(state.Visible ? "true" : "false")},"
                               + $"\"modelChara\":{state.ModelChara},\"scale\":{F(state.Scale)},"
                               + $"\"hitbox\":{F(state.Hitbox)},\"wMain\":{state.WMain},"
                               + $"\"wOff\":{state.WOff},\"name\":\"{Escape(state.Name)}\"");
                }
            }
            if (!first) sb.Append(',');
            first = false;
            sb.Append($"[{obj.GameObjectId},{F(p.X)},{F(p.Y)},{F(p.Z)},{F(obj.Rotation)}]");

            if (obj is IBattleChara chara)
            {
                CaptureActorAnimation(obj.GameObjectId, obj.EntityId, (Character*)obj.Address);
                TrackStatuses(chara);
            }
        }
        sb.Append(']');
        Write("snap", sb.ToString());

        // 消失偵測（2026-08-21 補，維護者：「小怪…都必須要抓」）：上一格還在、這一格
        // 不在 ObjectTable ＝despawn。記下來重播才知道小怪「何時該收」；同時把 meta
        // 與所有以 GameObjectId 為 key 的增量快取清掉——同 gid 若再出現（重生）必須
        // 重發 obj、target、castpoll、animation、status+，否則新生命週期會沿用舊狀態。
        // 精度 ±100ms 夠用。
        knownObjects.Keys.Where(id => !seenThisSnap.Contains(id)).ToList().ForEach(id =>
        {
            Write("despawn", $"\"id\":{id}");
            knownObjects.Remove(id);
            knownObjectStates.Remove(id);
            knownAnimations.Remove(id);
            knownStatuses.Remove(id);
            targetNow.Remove(id);
            castingNow.Remove(id);
        });
    }

    private string lastPartySignature = "";

    // 小隊名冊：座標要還原成「哪個角色槽位站哪」，就得知道小隊順序與各人職業。
    // 只在名冊變動時寫一筆（換人／換職業／進出小隊），不必每格重複。
    private void TrackParty()
    {
        var sb = new StringBuilder("\"m\":[");
        for (int i = 0; i < Plugin.PartyList.Length; i++)
        {
            var m = Plugin.PartyList[i];
            if (m == null) continue;
            if (i > 0) sb.Append(',');
            sb.Append($"[{i},{m.EntityId},{m.ClassJob.RowId},\"{Escape(m.Name.TextValue)}\"]");
        }
        sb.Append(']');
        var sig = sb.ToString();
        if (sig == lastPartySignature) return;
        lastPartySignature = sig;
        Write("party", sig);
    }

    private readonly Dictionary<ulong, uint> castingNow = new();

    // 不依賴 hook 的施法偵測：直接讀 ObjectTable 的詠唱狀態。
    // 為什麼要有第二條路：三個 hook 的 signature 雖然離線驗過是正確函式，
    // 但**在台服從未實際執行過**。萬一其中一個在 runtime 掛不上或行為不同，
    // 靠 hook 的那類事件就會整場空白——而那是進副本打完才會發現的。
    // 輪詢的精度是 ±100ms（比封包差），但它「一定拿得到」。
    private void PollCasts()
    {
        foreach (var obj in Plugin.ObjectTable)
        {
            if (obj is not IBattleChara c) continue;
            var was = castingNow.GetValueOrDefault(c.GameObjectId);
            var now = c.IsCasting ? c.CastActionId : 0u;
            if (now == was) continue;
            castingNow[c.GameObjectId] = now;
            if (now == 0) continue;
            QueueActionMetadataLocked(now);
            var p = c.Position;
            Write("castpoll", $"\"id\":{c.GameObjectId},\"action\":{now},"
                            + $"\"total\":{F(c.TotalCastTime)},\"cur\":{F(c.CurrentCastTime)},"
                            + $"\"target\":{c.CastTargetObjectId},"
                            + $"\"x\":{F(p.X)},\"y\":{F(p.Y)},\"z\":{F(p.Z)},\"r\":{F(c.Rotation)}");
        }
    }

    private const float StatusRenewalEpsilon = 0.25f;

    private static bool StatusDurationRenewed(float oldDuration, float currentDuration)
    {
        if (oldDuration == currentDuration) return false;
        // Zero is the boundary between an active countdown and expiration /
        // a permanent-style slot.  Only entering a non-zero duration is a
        // renewal; reaching zero is not.
        if (oldDuration == 0f || currentDuration == 0f)
            return oldDuration == 0f && currentDuration != 0f;
        // Proc timers are negative and count toward zero.  A refresh therefore
        // increases the magnitude, while ordinary countdown progress reduces it.
        // A sign change is itself meaningful and must not be erased by Abs.
        if ((oldDuration < 0f) != (currentDuration < 0f))
            return true;
        return MathF.Abs(currentDuration) > MathF.Abs(oldDuration) + StatusRenewalEpsilon;
    }

    private void TrackStatuses(IBattleChara chara)
    {
        if (!knownStatuses.TryGetValue(chara.GameObjectId, out var previous))
            knownStatuses[chara.GameObjectId] = previous = new Dictionary<(uint StatusId, uint SourceId), RecordedStatus>();

        sampledStatuses.Clear();
        foreach (var st in chara.StatusList)
        {
            if (st.StatusId != 0)
                sampledStatuses[(st.StatusId, st.SourceId)] = new RecordedStatus(st.SourceId, st.Param, st.RemainingTime);
        }

        // Remove the old source before adding a new one at the same timestamp.
        removedStatuses.Clear();
        foreach (var key in previous.Keys)
            if (!sampledStatuses.ContainsKey(key)) removedStatuses.Add(key);
        foreach (var key in removedStatuses)
        {
            Write("status-", $"\"id\":{chara.GameObjectId},\"status\":{key.StatusId},\"src\":{key.SourceId}");
            previous.Remove(key);
        }

        foreach (var (key, current) in sampledStatuses)
        {
            if (!previous.TryGetValue(key, out var old))
            {
                previous[key] = current;
                Write("status+", StatusBody(chara.GameObjectId, key.StatusId, current));
                continue;
            }

            var renewed = StatusDurationRenewed(old.RemainingTime, current.RemainingTime);
            previous[key] = current;
            if (old.Param != current.Param || renewed)
                Write("status~", StatusBody(chara.GameObjectId, key.StatusId, current));
        }
    }

    private static string StatusBody(ulong objectId, uint statusId, RecordedStatus status)
        => $"\"id\":{objectId},\"status\":{statusId},\"dur\":{F(status.RemainingTime)},"
         + $"\"stacks\":{status.Param},\"param\":{status.Param},\"src\":{status.SourceId}";

    // ── Hook detours（一律先錄再放行；出錯不得影響遊戲）────────────────────
}
