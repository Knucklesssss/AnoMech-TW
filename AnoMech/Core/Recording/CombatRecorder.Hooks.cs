using System;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Text;
using AnoMech.Pointers;
using FFXIVClientStructs.FFXIV.Client.Game.Character;
using FFXIVClientStructs.FFXIV.Client.Game.Object;
using Dalamud.Game.ClientState.Objects.Types;
using Dalamud.Hooking;

namespace AnoMech.Core.Recording;

internal sealed unsafe partial class CombatRecorder
{
    private unsafe void DirDataDetour(
        FFXIVClientStructs.FFXIV.Client.Game.Event.EventFramework* thisPtr,
        FFXIVClientStructs.FFXIV.Client.Game.Event.EventId eventId,
        byte sequence, byte unknown, byte* buffer, ulong length)
    {
        try
        {
            CaptureDirectorData(eventId.Id, sequence, unknown, buffer, length);
        }
        catch (Exception ex)
        {
            Write("capture-gap", $"\"channel\":\"dirdata\",\"reason\":\"{Escape(ex.Message)}\"");
            Plugin.Log.Information($"[錄影] dirdata 出錯（已忽略）：{ex.Message}");
        }
        finally
        {
            dirDataHook!.Original(thisPtr, eventId, sequence, unknown, buffer, length);
        }
    }

    private void CaptureDirectorData(uint eventId, byte sequence, byte unknown, byte* buffer, ulong length)
    {
        lock (recordingGate)
        {
            if (writer?.IsHealthy != true) return;
            var n = buffer == null ? 0 : (int)Math.Min(length, (ulong)MaximumDirectorDataBytes);
            var complete = (ulong)n == length;
            var hex = Convert.ToHexStringLower(new ReadOnlySpan<byte>(buffer, n));
            WriteHook("dirdata", "dirdata",
                $"\"eid\":{eventId},\"seq\":{sequence},\"u\":{unknown},\"len\":{length},"
              + $"\"capturedLength\":{n},\"complete\":{(complete ? "true" : "false")},"
              + $"\"truncated\":{(!complete ? "true" : "false")},\"hex\":\"{hex}\"");
            if (!complete)
                Write("capture-gap", $"\"channel\":\"dirdata\",\"reason\":\"{(buffer == null ? "null-buffer" : "payload-limit")}\","
                    + $"\"length\":{length},\"capturedLength\":{n},\"limit\":{MaximumDirectorDataBytes}");
        }
    }

    // 任何一個掛不上都只是少錄一類事件，不該讓整支插件失敗——所以個別 try/catch。
    private static Hook<T>? TryHook<T>(T target, T detour, string label) where T : Delegate
    {
        Hook<T>? hook = null;
        try
        {
            var addr = Marshal.GetFunctionPointerForDelegate(target);
            hook = Plugin.GameInterop.HookFromAddress<T>(addr, detour);
            hook.Enable();
            return hook;
        }
        catch (Exception ex)
        {
            hook?.Dispose();
            Plugin.Log.Warning($"[CombatRecorder] {label} 掛載失敗，該類事件不會被錄到：{ex.Message}");
            return null;
        }
    }

    // ── 開始 / 結束 ───────────────────────────────────────────────────────

    private void CastDetour(uint entityId, ActorCastPacket* packet)
    {
        var previousCauseSeq = activeCauseSeq;
        try
        {
            if (writer != null && packet != null)
            {
                try
                {
                    // omenDelay＝**地上的範圍提示什麼時候才出現**（封包欄位，單位 0.1s）。
                    // 判定時刻另有 effect 事件；兩者合起來才完整回答「什麼時候出現、什麼時候判定」。
                    WriteCause("cast", "cast",
                        $"\"src\":{entityId},\"action\":{packet->ActionId_2},"
                      + $"\"actionType\":{packet->ActionType},\"actionId16\":{packet->ActionId},\"ballista\":{packet->BallistaEntityId},"
                      + $"\"castTime\":{F(packet->CastTime)},\"omenDelay\":{F(packet->OmenDelay / 10f)},"
                      + $"\"interruptible\":{(packet->Interruptible ? 1 : 0)},"
                      + $"\"target\":{packet->TargetEntityId},"
                      + $"\"rot\":{packet->RotationInt},\"px\":{packet->PositionX},"
                      + $"\"py\":{packet->PositionY},\"pz\":{packet->PositionZ}",
                        packet->ActionType == (byte)FFXIVClientStructs.FFXIV.Client.Game.ActionType.Action ? packet->ActionId_2 : 0);
                }
                catch { /* 錄影失敗不得阻斷封包處理 */ }
            }
            castHook!.Original(entityId, packet);
        }
        finally
        {
            activeCauseSeq = previousCauseSeq;
        }
    }

    private void ControlDetour(uint entityId, uint category, uint p1, uint p2, uint p3, uint p4,
                               uint p5, uint p6, uint p7, uint p8, GameObjectId targetId, bool p10)
    {
        try
        {
            if (writer != null)
            {
                var sequence = WriteHook("control", "control",
                    $"\"src\":{entityId},\"cat\":{category},\"p\":[{p1},{p2},{p3},{p4},{p5},{p6},{p7},{p8}],"
                  + $"\"target\":{(ulong)targetId},\"p10\":{(p10 ? "true" : "false")}");
                if (sequence > 0 && category == 35)
                {
                    lock (recordingGate) controlCat35Count++;
                }
            }
        }
        catch { }
        controlHook!.Original(entityId, category, p1, p2, p3, p4, p5, p6, p7, p8, targetId, p10);
    }

    private void SpawnDetour(uint unused, SpawnObjectPacket* packet)
    {
        try
        {
            if (writer != null && packet != null)
                // owner＝召喚主（0＝非寵物——把玩家寵物從機制演員裡分出去就靠它）；
                // vis／targetable／layoutId／eventId／gimmickId＝重播還原物件狀態用，
                // 封包裡本來就有、不多錄是浪費（2026-08-21 盤點補齊）。
                WriteHook("spawn", "spawnobj",
                    $"\"baseId\":{packet->BaseId},\"entity\":{packet->EntityId},"
                  + $"\"index\":{packet->ObjectIndex},\"fateId\":{packet->FateId},"
                  + $"\"kind\":{packet->ObjectKind},\"state\":{packet->TimelineState},"
                  + $"\"eventState\":{packet->EventState},\"radius\":{F(packet->Radius)},"
                  + $"\"owner\":{packet->OwnerId},\"vis\":{packet->Visibility},"
                  + $"\"targetable\":{packet->TargetableStatus},\"layoutId\":{packet->LayoutId},"
                  + $"\"eventId\":{packet->EventId.Id},\"gimmickId\":{packet->GimmickId},"
                  + $"\"x\":{F(packet->PositionX)},\"y\":{F(packet->PositionY)},"
                  + $"\"z\":{F(packet->PositionZ)},\"rot\":{packet->Rotation}");
        }
        catch { }
        spawnHook!.Original(unused, packet);
    }

    private void EffectDetour(uint casterEntityId, Character* caster, Vector3* targetPos,
                              ActionEffectHandler.Header* header, ActionEffectHandler.TargetEffects* effects,
                              GameObjectId* targetIds)
    {
        var previousCauseSeq = activeCauseSeq;
        try
        {
            if (writer != null && header != null)
            {
                try
                {
                    // Header.NumTargets is the native live count. Do not impose a party-size
                    // cap here: both native arrays contain exactly that many entries.
                    var targetCount = (int)header->NumTargets;
                    var ids = new StringBuilder();
                    if (targetIds != null)
                    {
                        for (var i = 0; i < targetCount; i++)
                        {
                            if (i > 0) ids.Append(',');
                            ids.Append(((ulong)targetIds[i]).ToString(CultureInfo.InvariantCulture));
                        }
                    }

                    // Keep each non-empty raw effect entry aligned to its native target index.
                    // The converter can map these entries without reinterpreting the payload.
                    var eff = new StringBuilder();
                    if (effects != null)
                    {
                        for (var i = 0; i < targetCount; i++)
                        {
                            var te = effects[i];
                            for (var j = 0; j < 8; j++)
                            {
                                var a = te.Effects[j];
                                if (a.Type == 0) continue;
                                if (eff.Length > 0) eff.Append(',');
                                eff.Append($"[{i},{(byte)a.Type},{a.Value},{a.Param0},{a.Param1},{a.Param2},{a.Param3},{a.Param4}]");
                            }
                        }
                    }

                    var hasPosition = targetPos != null;
                    WriteCause("effect", "effect",
                        $"\"src\":{casterEntityId},\"action\":{header->ActionId},"
                      + $"\"targets\":{header->NumTargets},\"rot\":{header->RotationInt},"
                      + $"\"animationTarget\":{(ulong)header->AnimationTargetId},"
                      + $"\"animationLock\":{R(header->AnimationLock)},\"spellId\":{header->SpellId},"
                      + $"\"animationVariation\":{header->AnimationVariation},"
                      + $"\"actionType\":{(byte)header->ActionType},\"flags\":{header->Flags},"
                      + $"\"ballista\":{header->BallistaEntityId},"
                      + $"\"sourceSequence\":{header->SourceSequence},"
                      + $"\"globalSequence\":{header->GlobalSequence},"
                      + $"\"x\":{F(targetPos != null ? targetPos->X : 0f)},"
                      + $"\"y\":{R(targetPos != null ? targetPos->Y : 0f)},"
                      + $"\"z\":{F(targetPos != null ? targetPos->Z : 0f)},"
                      + $"\"hasPosition\":{(hasPosition ? "true" : "false")},"
                      + $"\"tid\":[{ids}],\"eff\":[{eff}],"
                      + $"\"tidComplete\":{(targetIds != null || targetCount == 0 ? "true" : "false")},"
                      + $"\"effComplete\":{(effects != null || targetCount == 0 ? "true" : "false")}",
                        header->ActionType == FFXIVClientStructs.FFXIV.Client.Game.ActionType.Action ? header->ActionId : 0);
                }
                catch { }
            }
            effectHook!.Original(casterEntityId, caster, targetPos, header, effects, targetIds);
        }
        finally
        {
            activeCauseSeq = previousCauseSeq;
        }
    }

    /// <summary>由 MapEffects 的既有 hook 轉送過來（那支本來就在攔，不重複掛）。</summary>
    public void LogMapEffect(uint index, ushort state, ushort flags)
    {
        if (writer == null) return;
        try { Write("mapeffect", $"\"index\":{index},\"state\":{state},\"flags\":{flags}"); }
        catch { }
    }

    // ── 輸出 ──────────────────────────────────────────────────────────────
}
