using System;
using System.Collections.Generic;
using System.Linq;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Net;
using AnoMech.Core.SimObjects;
using AnoMech.Helpers;
using AnoMech.Scenarios;
using LiteNetLib;
using LiteNetLib.Utils;
using SimGame = AnoMech.Core.Game.Game;

namespace AnoMech.Core.Multiplayer;

internal sealed unsafe partial class MultiplayerSession
{
    public void HostSetRole(byte playerId, byte role)
    {
        if (!hostLobby.TryGetValue(playerId, out var entry) || !Wire.ValidRole(role, true)) return;
        if (role != Wire.NoRole && hostLobby.Values.FirstOrDefault(e => e != entry && e.Role == role) is { } holder)
            holder.Role = entry.Role;
        entry.Role = role;
        BroadcastLobby();
    }

    public bool CanHostStart(IScenario scenario, out string reason)
    {
        reason = "";
        if (!scenario.SupportsMultiplayer) { reason = "此練習尚未支援多人極限技同步，請使用單人練習。"; return false; }
        if (Net.Host is null) { reason = "尚未建立房間。"; return false; }
        if (!IsSynced(scenario)) { reason = "多人同步目前只支援絕歐米茄（P2～P6）與絕巴哈姆特（P1～P5）。"; return false; }
        if (StartBlocker() is { Length: > 0 } blocker) { reason = $"房主{blocker}。"; return false; }
        if (!game.World.Map.CanLoad(scenario.Phase.Zone.TerritoryId)) { reason = "房主目前在其他絕本的場地，請先按「離開」。"; return false; }
        if (hostLobby.Count <= 1) { reason = "尚無玩家加入。"; return false; }
        foreach (var entry in hostLobby.Values)
        {
            if (entry.Role == Wire.NoRole) { reason = $"{entry.Name} 尚未分配職能。"; return false; }
            if (entry.Id == NetProtocol.HostPlayerId) continue;
            if (!entry.Ready) { reason = $"{entry.Name} 尚未準備。"; return false; }
            if (!entry.CanStart) { reason = $"{entry.Name}{entry.Blocker}。"; return false; }
        }
        return true;
    }

    public void HostStartRun(IScenario scenario, int strat, int waymark)
    {
        if (!CanHostStart(scenario, out var reason))
        {
            NetLog.Write($"host: start refused — {reason}");
            Chat($"無法開始多人場景：{reason}");
            return;
        }
        if (hostRun is not null) EndHostRun(broadcast: true);

        var scenarioIndex = game.Scenarios.ToList().IndexOf(scenario);
        var self = hostLobby[NetProtocol.HostPlayerId];
        var seed = (ulong)Random.Shared.NextInt64();
        // The host used to leave its own slot out while the client derived the mask from SlotOwners
        // and put it in. Nothing branched on the difference, but anything that does would diverge,
        // so both sides now describe the same set: every slot a person is sitting in.
        var humanMask = hostLobby.Values.Aggregate(0, (mask, e) => mask | (1 << e.Role));

        var appearances = new byte[]?[Wire.Slots];
        foreach (var entry in hostLobby.Values)
            appearances[entry.Role] = entry.Id == NetProtocol.HostPlayerId ? OwnAppearance() : entry.Appearance;

        MultiplayerContext.Begin(MultiplayerRole.Host, humanMask, null);
        SimRandom.Reseed(seed, -1);
        PlayerAppearance.ForSlots = appearances;
        var started = game.StartScenarioNow(scenario, (PartyRole)self.Role, strat, waymark);
        PlayerAppearance.ForSlots = new byte[]?[Wire.Slots];
        if (!started)
        {
            MultiplayerContext.End();
            NetLog.Write("host: scenario refused to start locally");
            Chat("房主這邊無法開始場景（請確認在旅館或住宅室內，且沒有切換到其他副本）。");
            return;
        }

        var run = new HostRun(++runCounter, seed, self.Role, scenario, strat, waymark);
        MultiplayerContext.InvulnGranted = (role, seconds) => run.PendingInvulns.Add(((byte)role, seconds));
        MultiplayerContext.LimitBreakUsed = (role, actionId, caster, aim) =>
        {
            // The local runtime already granted this press, so the arbiter follows it rather than voting.
            run.Bar.Release();
            run.Bar.TryClaim((byte)role, run.Bar.Acks[role] + 1);
            NetLog.Write($"host: LB own press {role} action={actionId} caster={caster:F2} aim={aim?.ToString("F2") ?? "-"}");
            run.PendingLimitBreaks.Add(((byte)role, actionId, caster, aim));
            run.LimitBreakDirty = true;
        };
        MultiplayerContext.RunFailed = reason => run.PendingFailReason = reason;
        var party = game.World.Party;
        var owners = Enumerable.Repeat(Wire.NoPlayer, Wire.Slots).ToArray();
        foreach (var entry in hostLobby.Values)
        {
            owners[entry.Role] = entry.Id;
            if (entry.Id == NetProtocol.HostPlayerId || party.Get(entry.Role) is not { } member) continue;
            member.NetworkDriven = true;
            WriteName(member, entry.Name);
            run.Remote[entry.Id] = new RemoteHuman(entry.Role, new NetworkPuppet(member));
        }

        var poses = new NetPose[Wire.Slots];
        for (var slot = 0; slot < Wire.Slots; slot++)
            if (party.Get(slot) is { } member)
                poses[slot] = new NetPose(member.Position, member.Rotation);
        Array.Copy(poses, run.LastSent, Wire.Slots);

        var start = new StartRunDto(run.RunId, (ushort)scenarioIndex, (byte)strat, (byte)waymark, seed,
            game.EventTimeScale, game.GodMode, owners, MultiplayerContext.OverridePayload ?? [], poses, appearances);
        Net.Host!.Broadcast(MessageType.StartRun, start.Write, DeliveryMethod.ReliableOrdered);
        hostRun = run;
        NetLog.Write($"host: run {run.RunId} start \"{SimGame.FullName(scenario)}\" strat={strat} waymark={waymark} " +
                     $"seed={seed:X16} humanMask=0x{humanMask:X2} owners=[{string.Join(",", owners)}] protocol=v{NetProtocol.Version}");
        BroadcastLobby();
        Chat($"多人場景開始：{SimGame.FullName(scenario)}");
    }

    public void HostStopRun()
    {
        if (hostRun is not null) EndHostRun(broadcast: true);
    }

    // Leaving is not the same as stopping: Reset and Leave used to send the identical StopRun, and with no
    // run active HostStopRun sent nothing at all, so the room was never told to follow the host out.
    public void HostLeave()
    {
        if (hostRun is not null) EndHostRun(broadcast: false);
        NetLog.Write("host: leave — broadcasting HostLeft");
        Net.Host?.Broadcast(MessageType.StopRun, new StopRunDto(0, StopReason.HostLeft).Write, DeliveryMethod.ReliableOrdered);
    }

    private void SyncHostAttachment()
    {
        if (ReferenceEquals(Net.Host, attachedHost)) return;
        if (attachedHost is not null)
        {
            attachedHost.MessageReceived -= OnHostMessage;
            attachedHost.PlayerJoined -= OnPlayerJoined;
            attachedHost.PlayerLeft -= OnPlayerLeft;
            if (hostRun is not null) EndHostRun(broadcast: false);
            hostLobby.Clear();
        }
        attachedHost = Net.Host;
        if (attachedHost is null) return;
        attachedHost.MessageReceived += OnHostMessage;
        attachedHost.PlayerJoined += OnPlayerJoined;
        attachedHost.PlayerLeft += OnPlayerLeft;
        hostLobby[NetProtocol.HostPlayerId] = new LobbyEntry
        {
            Id = NetProtocol.HostPlayerId,
            Name = LocalName(),
            Role = (byte)PartyPresets.SkipRoleForJob(LocalJob()),
            Ready = true,
        };
    }

    private void OnPlayerJoined(NetPlayer player)
    {
        hostLobby[player.Id] = new LobbyEntry { Id = player.Id, Name = player.Name };
        AssignRole(hostLobby[player.Id], Wire.NoRole);
        BroadcastLobby();
        NetLog.Write($"host: #{player.Id} \"{player.Name}\" joined");
        Chat($"{player.Name} 加入了房間。");
    }

    private void OnPlayerLeft(NetPlayer player, string reason)
    {
        hostLobby.Remove(player.Id);
        if (hostRun?.Remote.TryGetValue(player.Id, out var remote) == true)
        {
            HandOverToAi(remote);
            NetLog.Write($"host: #{player.Id} \"{player.Name}\" dropped mid-run ({reason}) — slot {(PartyRole)remote.Role} handed to AI");
            Chat($"{player.Name} 已斷線，該角色改由 AI 接手。");
        }
        else
        {
            NetLog.Write($"host: #{player.Id} \"{player.Name}\" left ({reason})");
            Chat($"{player.Name} 離開了房間。");
        }
        BroadcastLobby();
    }

    private void OnHostMessage(NetPlayer player, PacketHeader header, NetPacketReader reader)
    {
        if (!hostLobby.TryGetValue(player.Id, out var entry)) return;
        switch (header.Type)
        {
            case MessageType.SetReady when ReadyDto.TryRead(reader, out var ready):
                entry.Ready = ready.Ready;
                entry.Blocker = ready.Blocker;
                BroadcastLobby();
                break;
            case MessageType.RequestRole when RoleRequestDto.TryRead(reader, out var request):
                AssignRole(entry, request.Role);
                BroadcastLobby();
                break;
            case MessageType.Transform when TransformDto.TryRead(reader, out var transform):
                if (hostRun is { } run && transform.RunId == run.RunId && run.Remote.TryGetValue(player.Id, out var remote))
                {
                    remote.Buffer.Add(NetProtocol.NowMs, transform.Pose);
                    remote.Timeline = transform.Timeline;
                }
                break;
            case MessageType.Markers when MarkersDto.TryRead(reader, out var marks):
                if (hostRun is { } markRun && marks.RunId == markRun.RunId && markRun.Remote.TryGetValue(player.Id, out var marker))
                {
                    ApplyMarkers(game.World.Party, marks.Markers, marks.ChangedMask);
                    markRun.MarkerAcks[marker.Role] = marks.RequestId;
                    markRun.MarkersDirty = true;
                }
                break;
            case MessageType.LimitBreakUsed when LimitBreakUsedDto.TryRead(reader, out var used):
                if (hostRun is { } lbRun && used.RunId == lbRun.RunId && lbRun.Remote.TryGetValue(player.Id, out var caster))
                {
                    lbRun.LimitBreakDirty = true;
                    if (lbRun.Bar.TryClaim(caster.Role, used.RequestId))
                    {
                        if (game.World.LimitBreaks?.TryStartRemote((PartyRole)caster.Role, used.ActionId, used.CasterPosition, used.Aim) == true)
                        {
                            lbRun.PendingLimitBreaks.Add((caster.Role, used.ActionId, used.CasterPosition, used.Aim));
                            NetLog.Write($"host: LB claim ACCEPTED {(PartyRole)caster.Role} req={used.RequestId} action={used.ActionId}");
                        }
                        else
                        {
                            lbRun.Bar.Release();
                            NetLog.Write($"host: LB claim accepted but runtime refused {(PartyRole)caster.Role} req={used.RequestId} action={used.ActionId} — bar released");
                        }
                    }
                    else
                    {
                        NetLog.Write($"host: LB claim REJECTED {(PartyRole)caster.Role} req={used.RequestId} — bar held by {HolderName(lbRun.Bar.Holder)}");
                    }
                }
                break;
            case MessageType.Appearance when AppearanceDto.TryRead(reader, out var look):
                entry.Appearance = PlayerAppearance.IsValid(look) ? look : null;
                break;
            case MessageType.RunFailed when RunFailedDto.TryRead(reader, out var failed):
                if (hostRun is { } failedRun && failed.RunId == failedRun.RunId && failedRun.Remote.TryGetValue(player.Id, out var stuck) && stuck.Connected)
                {
                    HandOverToAi(stuck);
                    NetLog.Write($"host: #{player.Id} could not start ({failed.Reason}) — slot {(PartyRole)stuck.Role} handed to AI");
                    Chat($"{entry.Name} 無法開始場景：{failed.Reason}。該角色改由 AI 接手。");
                }
                else
                {
                    NetLog.Write($"host: #{player.Id} could not start ({failed.Reason})");
                    Chat($"{entry.Name} 無法開始場景：{failed.Reason}");
                }
                break;
            case MessageType.RestartRequest when RestartRequestDto.TryRead(reader, out var restart):
                if (hostRun is not { } current || restart.RunId != current.RunId || !current.Remote.ContainsKey(player.Id)) break;
                Chat($"{entry.Name} 請求重來，重新開始場景。");
                HostStartRun(current.Scenario, current.Strat, current.Waymark);
                break;
            default:
                NetLog.Write($"host: dropped {header.Type} from #{player.Id}");
                Plugin.Log.Warning($"[Multiplayer] Dropped {header.Type} from player #{player.Id}");
                break;
        }
    }

    private void HandOverToAi(RemoteHuman remote)
    {
        remote.Connected = false;
        remote.Puppet.Member.NetworkDriven = false;
        remote.Puppet.Member.ResetActionTimeline();
        MultiplayerContext.ReleaseHuman(remote.Role);
        // Clients run the same AI-only presses (P6 limit breaks), so they must drop the slot too.
        if (hostRun is { } run) run.ReleasedHumans |= (byte)(1 << remote.Role);
    }

    private void AssignRole(LobbyEntry entry, byte requested)
    {
        bool Free(byte role) => hostLobby.Values.All(e => e == entry || e.Role != role);
        if (requested != Wire.NoRole && Free(requested))
        {
            entry.Role = requested;
            return;
        }
        if (entry.Role != Wire.NoRole) return;
        for (byte role = 0; role < Wire.Slots; role++)
        {
            if (!Free(role)) continue;
            entry.Role = role;
            return;
        }
    }

    private void BroadcastLobby()
    {
        if (Net.Host is not { } host) return;
        if (hostLobby.TryGetValue(NetProtocol.HostPlayerId, out var self))
            self.Blocker = StartBlocker();
        var state = new LobbyStateDto(
            HostLobby.Select(e => new LobbyPlayerDto(e.Id, e.Name, e.Role, e.Ready, e.Blocker)).ToList(),
            hostRun is not null);
        host.Broadcast(MessageType.LobbyState, state.Write, DeliveryMethod.ReliableOrdered);
    }

    private void HostRunUpdate(HostRun run, float deltaSeconds)
    {
        var renderTime = NetProtocol.NowMs - RemoteInterpolationMs;
        foreach (var remote in run.Remote.Values)
            if (remote.Connected && remote.Buffer.TrySample(renderTime, RemoteExtrapolationMs, out var pose))
                remote.Puppet.Apply(pose, deltaSeconds, remote.Timeline);

        run.Accumulator += deltaSeconds;
        var ran = 0;
        while (run.Accumulator >= Step && ran < MaxHostTicksPerFrame)
        {
            run.Accumulator -= Step;
            RunHostTick(run);
            ran++;
        }
        if (run.Accumulator > Step) run.Accumulator = Step;

        run.SendTimer += deltaSeconds;
        if (run.SendTimer < SendIntervalSeconds) return;
        run.SendTimer = 0f;
        FlushFrames(run);
    }

    private void RunHostTick(HostRun run)
    {
        run.PendingInvulns.Clear();
        SimRandom.Reseed(run.Seed, run.Tick);
        game.Tick(Step);

        // The runtime frees the bar on its own (a cancel, a refill, a finished cast); mirror that decision.
        if (run.Bar.Holder != LimitBreakArbiter.Nobody && game.World.LimitBreaks?.IsAvailable == true)
        {
            NetLog.Write($"host: LB bar freed by runtime (was {HolderName(run.Bar.Holder)}) at tick {run.Tick}");
            run.Bar.Release();
            run.LimitBreakDirty = true;
        }

        var party = game.World.Party;
        var frame = new TickFrame { Tick = (uint)run.Tick };
        var dead = 0;
        for (var slot = 0; slot < Wire.Slots; slot++)
        {
            if (party.Get(slot) is not { } member) continue;
            if (!member.IsAlive()) dead |= 1 << slot;
            var pose = new NetPose(member.Position, member.Rotation);
            if (pose == run.LastSent[slot]) continue;
            frame.PoseMask |= (byte)(1 << slot);
            frame.Poses[slot] = pose;
            run.LastSent[slot] = pose;
        }
        var markers = ReadMarkers(party);
        if (run.MarkersDirty || !markers.SequenceEqual(run.LastMarkers))
        {
            frame.Markers = markers;
            Array.Copy(run.MarkerAcks, frame.MarkerAcks, Wire.Slots);
            run.LastMarkers = markers;
            run.MarkersDirty = false;
        }
        for (var slot = 0; slot < Wire.Slots; slot++)
        {
            var timeline = OwnerTimeline(run, slot);
            if (timeline == run.LastTimelines[slot]) continue;
            frame.TimelineMask |= (byte)(1 << slot);
            frame.Timelines[slot] = timeline;
            run.LastTimelines[slot] = timeline;
        }
        frame.Invulns.AddRange(run.PendingInvulns);
        if (run.LimitBreakDirty || run.PendingLimitBreaks.Count > 0)
        {
            frame.LimitBreakHolder = run.Bar.Holder;
            Array.Copy(run.Bar.Acks, frame.LimitBreakAcks, Wire.Slots);
            frame.LimitBreaks.AddRange(run.PendingLimitBreaks);
            run.PendingLimitBreaks.Clear();
            run.LimitBreakDirty = false;
        }
        if (run.PendingFailReason is { } reason)
        {
            frame.FailReason = reason;
            NetLog.Write($"host: run failed at tick {run.Tick} — {reason}");
            run.PendingFailReason = null;
        }
        frame.ReleasedHumans = run.ReleasedHumans;
        run.ReleasedHumans = 0;
        if (run.Tick % SyncIntervalTicks == 0 || dead != run.LastDead) frame.Sync = CaptureSync();
        run.LastDead = dead;
        run.Pending.Add(frame);
        run.Tick++;
    }

    private static ushort OwnerTimeline(HostRun run, int slot)
    {
        if (slot == run.HostRole) return LocalTimeline();
        foreach (var remote in run.Remote.Values)
            if (remote.Role == slot && remote.Connected) return remote.Timeline;
        return Wire.InferTimeline;
    }

    private void FlushFrames(HostRun run)
    {
        if (Net.Host is not { } host || run.Pending.Count == 0) return;
        var measure = new NetDataWriter();
        var batch = new List<TickFrame>();
        var bytes = 0;
        foreach (var frame in run.Pending)
        {
            measure.Reset();
            FrameCodec.Write(measure, frame);
            if (batch.Count > 0 && (bytes + measure.Length > FrameBatchBytes || batch.Count == Wire.MaxFramesPerBatch))
            {
                SendBatch(host, run.RunId, batch);
                batch = [];
                bytes = 0;
            }
            batch.Add(frame);
            bytes += measure.Length;
        }
        SendBatch(host, run.RunId, batch);
        run.Pending.Clear();
    }

    private static void SendBatch(NetHost host, uint runId, List<TickFrame> batch)
        => host.Broadcast(MessageType.Frames, w => FrameCodec.WriteBatch(w, runId, batch), DeliveryMethod.ReliableOrdered);

    private void EndHostRun(bool broadcast)
    {
        if (hostRun is not { } run) return;
        if (broadcast)
            Net.Host?.Broadcast(MessageType.StopRun, new StopRunDto(run.RunId, StopReason.HostStopped).Write, DeliveryMethod.ReliableOrdered);
        foreach (var remote in run.Remote.Values) remote.Puppet.Member.NetworkDriven = false;
        hostRun = null;
        NetLog.Write($"host: run {run.RunId} end at tick {run.Tick} (broadcast={broadcast})");
        run.Bar.Reset();
        MultiplayerContext.End();
        BroadcastLobby();
    }
}
