using System;
using System.Collections.Generic;
using System.Linq;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Net;
using AnoMech.Core.SimObjects;
using AnoMech.Scenarios;
using AnoMech.Scenarios.Top;
using LiteNetLib;
using SimGame = AnoMech.Core.Game.Game;

namespace AnoMech.Core.Multiplayer;

internal sealed unsafe partial class MultiplayerSession
{
    public void ClientRequestRole(byte role)
    {
        ClientRequestedRole = role;
        Net.Client.Send(MessageType.RequestRole, new RoleRequestDto(role).Write, DeliveryMethod.ReliableOrdered);
    }

    public void ClientRequestRestart()
    {
        if (clientRun is { } run)
            Net.Client.Send(MessageType.RestartRequest, new RestartRequestDto(run.RunId).Write, DeliveryMethod.ReliableOrdered);
    }

    private void SyncClientConnection()
    {
        var state = Net.Client.State;
        if (state == ClientState.Connected && lastClientState != ClientState.Connected)
        {
            lastSentReady = null;
            SendAppearance();
            ClientRequestRole(ClientRequestedRole == Wire.NoRole ? (byte)PartyPresets.SkipRoleForJob(LocalJob()) : ClientRequestedRole);
        }
        if (state != ClientState.Connected)
        {
            ClientLobby = null;
            if (clientRun is not null) EndClientRun("與房主的連線中斷，多人場景已結束。", reset: true);
        }
        lastClientState = state;
        if (state != ClientState.Connected) return;

        var ready = new ReadyDto(ClientReady, StartBlocker());
        if (lastSentReady == ready) return;
        if (ready.Ready && lastSentReady?.Ready != true) SendAppearance();
        lastSentReady = ready;
        Net.Client.Send(MessageType.SetReady, ready.Write, DeliveryMethod.ReliableOrdered);
    }

    private void OnClientMessage(PacketHeader header, NetPacketReader reader)
    {
        switch (header.Type)
        {
            case MessageType.LobbyState when LobbyStateDto.TryRead(reader, out var lobby):
                ClientLobby = lobby;
                break;
            case MessageType.StartRun when StartRunDto.TryRead(reader, out var start):
                ClientStart(start);
                break;
            case MessageType.Frames when FrameCodec.TryReadBatch(reader, out var runId, out var frames):
                if (clientRun is not { } run || runId != run.RunId) break;
                foreach (var frame in frames)
                {
                    run.Frames[frame.Tick] = frame;
                    run.Clock.OnReceived(frame.Tick);
                }
                break;
            case MessageType.StopRun when StopRunDto.TryRead(reader, out var stop):
                // HostLeft carries no run of its own, so it is not matched against one.
                NetLog.Write($"client: StopRun run={stop.RunId} reason={stop.Reason}");
                if (stop.Reason == StopReason.HostLeft)
                {
                    if (clientRun is not null) EndClientRun(null, reset: false);
                    if (game.World.Map.IsInInstance)
                    {
                        Chat("房主離開了場地，你也一起離開。");
                        game.Leave();
                    }
                }
                else if (clientRun is { } active && stop.RunId == active.RunId)
                    EndClientRun("房主結束了多人場景。", reset: true);
                break;
            default:
                NetLog.Write($"client: dropped malformed or unexpected {header.Type} from host");
                Plugin.Log.Warning($"[Multiplayer] Dropped malformed or unexpected {header.Type} from host");
                break;
        }
    }

    private void ClientStart(StartRunDto start)
    {
        if (clientRun is not null) EndClientRun(null, reset: false);

        string? failure = null;
        var previousTimeScale = game.EventTimeScale;
        var previousGodMode = game.GodMode;
        var role = Array.IndexOf(start.SlotOwners, Net.Client.PlayerId);
        if (start.ScenarioIndex >= game.Scenarios.Count || game.Scenarios[start.ScenarioIndex].Phase.Zone is not TopZone)
            failure = "雙方插件的場景清單不同，請更新到同一版。";
        else if (role < 0)
            failure = "房主沒有為你分配職能。";
        else if (StartBlocker() is { Length: > 0 } blocker)
            failure = $"你{blocker}。";

        if (failure is null)
        {
            MultiplayerContext.Begin(MultiplayerRole.Client, Wire.HumanSlotMask(start.SlotOwners), start.OverridePayload);
            SimRandom.Reseed(start.Seed, -1);
            game.EventTimeScale = start.EventTimeScale;
            game.GodMode = start.GodMode;
            PlayerAppearance.ForSlots = start.Appearances;
            var started = game.StartScenarioNow(game.Scenarios[start.ScenarioIndex], (PartyRole)role, start.Strat, start.Waymark);
            PlayerAppearance.ForSlots = new byte[]?[Wire.Slots];
            if (!started)
            {
                MultiplayerContext.End();
                game.EventTimeScale = previousTimeScale;
                game.GodMode = previousGodMode;
                failure = "場景無法在你這邊啟動（請先離開其他副本回到房間）。";
            }
        }
        if (failure is not null)
        {
            NetLog.Write($"client: run {start.RunId} refused — {failure}");
            Chat($"無法加入房主的場景：{failure}");
            Net.Client.Send(MessageType.RunFailed, new RunFailedDto(start.RunId, failure).Write, DeliveryMethod.ReliableOrdered);
            return;
        }

        var run = new ClientRun(start.RunId, start.Seed, (byte)role, Math.Clamp(Plugin.Config.MultiplayerPlaybackDelay, Step, 1f))
        {
            PreviousTimeScale = previousTimeScale,
            PreviousGodMode = previousGodMode,
        };
        var party = game.World.Party;
        for (var slot = 0; slot < Wire.Slots; slot++)
        {
            if (party.Get(slot) is not { } member) continue;
            var pose = start.InitialPoses[slot];
            run.Logic[slot] = run.VisualPrevious[slot] = run.VisualCurrent[slot] = pose;
            member.SetLogicPose(pose.Position, pose.Rotation);
            if (slot == role) continue;
            member.NetworkDriven = true;
            member.SetNativePose(pose.Position, pose.Rotation);
            run.Puppets[slot] = new NetworkPuppet(member);
            if (start.SlotOwners[slot] != Wire.NoPlayer && ClientLobby?.Players.FirstOrDefault(p => p.Id == start.SlotOwners[slot]) is { Name.Length: > 0 } owner)
                WriteName(member, owner.Name);
        }
        MismatchCount = 0;
        MultiplayerContext.LimitBreakUsed = (role, actionId, caster, aim) =>
        {
            if (clientRun is not { } sending || role != sending.Role) return;
            sending.LimitBreakRequest++;
            sending.PendingLimitBreakRequest = sending.LimitBreakRequest;
            NetLog.Write($"client: LB sent req={sending.LimitBreakRequest} action={actionId} caster={caster:F2} aim={aim?.ToString("F2") ?? "-"}");
            Net.Client.Send(MessageType.LimitBreakUsed,
                new LimitBreakUsedDto(sending.RunId, sending.LimitBreakRequest, actionId, caster, aim).Write,
                DeliveryMethod.ReliableOrdered);
        };
        clientRun = run;
        NetLog.Write($"client: run {start.RunId} start \"{SimGame.FullName(game.Scenarios[start.ScenarioIndex])}\" as {(PartyRole)role} " +
                     $"seed={start.Seed:X16} humanMask=0x{Wire.HumanSlotMask(start.SlotOwners):X2} delay={run.Clock.DelayTicks} protocol=v{NetProtocol.Version}");
        Chat($"房主開始了多人場景：{SimGame.FullName(game.Scenarios[start.ScenarioIndex])}");
    }

    private void ClientRunUpdate(ClientRun run, float deltaSeconds)
    {
        var first = run.Clock.NextTick;
        var count = run.Clock.Advance(deltaSeconds);
        for (var i = 0; i < count; i++)
        {
            var tick = (uint)(first + i);
            if (!run.Frames.Remove(tick, out var frame))
            {
                NetLog.Write($"client: starved at tick {tick} — buffered {run.Clock.BufferedTicks}, run ended");
                EndClientRun($"缺少房主第 {tick} 幀的資料，多人場景已結束。", reset: true);
                return;
            }
            RunClientTick(run, frame);
        }

        var alpha = run.Clock.Alpha;
        for (var slot = 0; slot < Wire.Slots; slot++)
            run.Puppets[slot]?.Apply(PoseBuffer.Lerp(run.VisualPrevious[slot], run.VisualCurrent[slot], alpha), deltaSeconds, run.Timelines[slot]);

        // Signs the player placed by hand; the host relays them. The one-frame priming stamp is not a sign.
        var marks = ReadMarkers(game.World.Party);
        if (!Markings.Priming && !marks.SequenceEqual(run.LastMarkers))
        {
            var changed = 0u;
            for (var sign = 0; sign < Wire.MarkerSlots; sign++)
                if (marks[sign] != run.LastMarkers[sign]) changed |= 1u << sign;
            run.LastMarkers = marks;
            run.MarkerRequest++;
            Net.Client.Send(MessageType.Markers, new MarkersDto(run.RunId, run.MarkerRequest, changed, marks).Write, DeliveryMethod.ReliableOrdered);
        }

        run.SendTimer += deltaSeconds;
        if (run.SendTimer < SendIntervalSeconds || Plugin.ObjectTable.LocalPlayer is not { } local) return;
        run.SendTimer = 0f;
        var pose = new NetPose(game.World.Coordinates.ToLocal(local.Position), local.Rotation);
        Net.Client.Send(MessageType.Transform, new TransformDto(run.RunId, pose, LocalTimeline()).Write, DeliveryMethod.Sequenced);
    }

    private void RunClientTick(ClientRun run, TickFrame frame)
    {
        var party = game.World.Party;
        // A table that predates our latest sign request would undo it for a round trip ("跳標"),
        // so it is skipped; the host resends the full table once it has applied the request.
        if (frame.Markers is { } markers && frame.MarkerAcks[run.Role] >= run.MarkerRequest)
        {
            ApplyMarkers(party, markers);
            run.LastMarkers = ReadMarkers(party); // the host's signs are not echoed back
        }
        for (var slot = 0; slot < Wire.Slots; slot++)
            if ((frame.TimelineMask & (1 << slot)) != 0) run.Timelines[slot] = frame.Timelines[slot];
        foreach (var (role, seconds) in frame.Invulns) party.GiveInvuln((PartyRole)role, seconds);
        foreach (var (role, actionId, caster, aim) in frame.LimitBreaks)
        {
            // Our own press already started locally; replaying it would double the cast.
            if (role == run.Role) continue;
            var replayed = game.World.LimitBreaks?.TryStartRemote((PartyRole)role, actionId, caster, aim);
            NetLog.Write($"client: LB replay {(PartyRole)role} action={actionId} at tick {frame.Tick} — {(replayed == true ? "ok" : "REFUSED")}");
        }
        if (frame.LimitBreakAcks[run.Role] >= run.PendingLimitBreakRequest && run.PendingLimitBreakRequest != 0)
        {
            if (frame.LimitBreakHolder != run.Role)
            {
                NetLog.Write($"client: LB req={run.PendingLimitBreakRequest} LOST at tick {frame.Tick} (bar held by {HolderName(frame.LimitBreakHolder)}) — rolling back");
                game.World.LimitBreaks?.Cancel((PartyRole)run.Role);
                Chat("極限技未能使用，已取消本機的施放。");
            }
            else
            {
                NetLog.Write($"client: LB req={run.PendingLimitBreakRequest} confirmed at tick {frame.Tick}");
            }
            run.PendingLimitBreakRequest = 0;
        }
        if (frame.FailReason is { } reason)
        {
            NetLog.Write($"client: host reports failure at tick {frame.Tick} — {reason}");
            Chat(reason);
        }

        for (var slot = 0; slot < Wire.Slots; slot++)
        {
            if ((frame.PoseMask & (1 << slot)) != 0) run.Logic[slot] = frame.Poses[slot];
            run.VisualPrevious[slot] = run.VisualCurrent[slot];
            run.VisualCurrent[slot] = run.Logic[slot];
            if (party.Get(slot) is { } member) member.NetworkLogicPose = (run.Logic[slot].Position, run.Logic[slot].Rotation);
        }

        for (var slot = 0; slot < Wire.Slots; slot++)
            if ((frame.ReleasedHumans & (1 << slot)) != 0) MultiplayerContext.ReleaseHuman(slot);

        SimRandom.Reseed(run.Seed, frame.Tick);
        game.Tick(Step);
        if (frame.Sync is { } sync) CompareSync(sync, frame.Tick);
    }

    private void CompareSync(SyncStateDto host, uint tick)
    {
        var local = CaptureSync();
        var issues = new List<string>();
        if (BitConverter.SingleToInt32Bits(host.ScenarioElapsed) != BitConverter.SingleToInt32Bits(local.ScenarioElapsed))
            issues.Add($"場景時間 房主 {host.ScenarioElapsed:F4} / 本機 {local.ScenarioElapsed:F4}");
        var party = game.World.Party;
        for (var slot = 0; slot < Wire.Slots; slot++)
        {
            var label = ((PartyRole)slot).ToString();
            if (host.Dead[slot] != local.Dead[slot])
            {
                issues.Add($"{label} 死亡 房主 {host.Dead[slot]} / 本機 {local.Dead[slot]}");
                if (host.Dead[slot] && party.Get(slot) is { } member && member.IsAlive())
                    member.Die("房主判定死亡（同步修正）");
            }
            if (!host.Statuses[slot].SequenceEqual(local.Statuses[slot]))
                issues.Add($"{label} 狀態 房主 [{Format(host.Statuses[slot])}] / 本機 [{Format(local.Statuses[slot])}]");
        }
        if (issues.Count == 0) return;
        MismatchCount++;
        NetLog.Write($"client: MISMATCH #{MismatchCount} at tick {tick}: {string.Join("; ", issues)}");
        Plugin.Log.Warning($"[Multiplayer] State mismatch at tick {tick}: {string.Join("; ", issues)}");
    }

    private void EndClientRun(string? message, bool reset)
    {
        if (clientRun is { } run)
        {
            game.EventTimeScale = run.PreviousTimeScale;
            game.GodMode = run.PreviousGodMode;
        }
        clientRun = null;
        MultiplayerContext.End();
        // Synchronous: a StartRun handled in the same poll would otherwise be torn down next frame.
        if (reset) game.ResetNow();
        if (message is not null) Chat(message);
    }
}
