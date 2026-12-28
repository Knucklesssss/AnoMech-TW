using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Map;
using AnoMech.Core.Net;
using AnoMech.Core.SimObjects;
using AnoMech.Helpers;
using AnoMech.Scenarios;
using AnoMech.Scenarios.Top;
using AnoMech.Scenarios.Ucob;
using LiteNetLib;
using SimGame = AnoMech.Core.Game.Game;
using NativeGameObject = FFXIVClientStructs.FFXIV.Client.Game.Object.GameObject;

namespace AnoMech.Core.Multiplayer;

// Host-authoritative multiplayer run. The host simulates the scenario at a fixed 60 Hz and sends
// every tick's party poses, markers and AI-granted invulnerability. Clients replay the same ticks
// with the same random seed about NetworkPlaybackDelay behind, so every mechanic resolves against
// the host's positions and lands on the same result; a state check, once a second and whenever
// someone dies, reports any divergence and applies the host's deaths.
internal sealed unsafe partial class MultiplayerSession : IDisposable
{
    public const float Step = PlaybackClock.Step;
    private const int MaxHostTicksPerFrame = 5;
    // Every tick goes out on the frame it runs; a batch only groups the ticks of one slow frame.
    private const float SendIntervalSeconds = Step;
    // Three 60 Hz reports behind, so one late report still interpolates instead of extrapolating.
    private const double RemoteInterpolationMs = 50;
    private const double RemoteExtrapolationMs = 100;
    private const int SyncIntervalTicks = 60;
    private const int FrameBatchBytes = 1000;

    public sealed class LobbyEntry
    {
        public byte Id { get; init; }
        public string Name { get; set; } = "";
        public byte Role { get; set; } = Wire.NoRole;
        public bool Ready { get; set; }
        public string Blocker { get; set; } = "";
        public bool CanStart => Blocker.Length == 0;
        public byte[]? Appearance { get; set; }
    }

    private sealed class RemoteHuman(byte role, NetworkPuppet puppet)
    {
        public byte Role { get; } = role;
        public NetworkPuppet Puppet { get; } = puppet;
        public PoseBuffer Buffer { get; } = new();
        public bool Connected { get; set; } = true;
        public ushort Timeline { get; set; } = Wire.InferTimeline;
    }

    private sealed class HostRun(uint runId, ulong seed, byte hostRole, IScenario scenario, int strat, int waymark)
    {
        public IScenario Scenario { get; } = scenario;
        public int Strat { get; } = strat;
        public int Waymark { get; } = waymark;
        public uint RunId { get; } = runId;
        public ulong Seed { get; } = seed;
        public byte HostRole { get; } = hostRole;
        public ushort[] LastTimelines { get; } = Enumerable.Repeat(Wire.InferTimeline, Wire.Slots).ToArray();
        public uint[] MarkerAcks { get; } = new uint[Wire.Slots];
        public bool MarkersDirty { get; set; }
        public long Tick { get; set; }
        public double Accumulator { get; set; }
        public float SendTimer { get; set; }
        public Dictionary<byte, RemoteHuman> Remote { get; } = new();
        public NetPose[] LastSent { get; } = new NetPose[Wire.Slots];
        public byte[] LastMarkers { get; set; } = Enumerable.Repeat((byte)254, Wire.MarkerSlots).ToArray();
        public List<(byte Role, float Seconds)> PendingInvulns { get; } = [];
        public LimitBreakArbiter Bar { get; } = new();
        public List<(byte Role, uint ActionId, Vector3 CasterPosition, Vector3? Aim)> PendingLimitBreaks { get; } = [];
        public bool LimitBreakDirty { get; set; }
        public string? PendingFailReason { get; set; }
        public byte ReleasedHumans { get; set; }
        public int LastDead { get; set; }
        public List<TickFrame> Pending { get; } = [];
    }

    private sealed class ClientRun(uint runId, ulong seed, byte role, float delaySeconds)
    {
        public uint RunId { get; } = runId;
        public ulong Seed { get; } = seed;
        public byte Role { get; } = role;
        public PlaybackClock Clock { get; } = new(delaySeconds);
        public Dictionary<uint, TickFrame> Frames { get; } = new();
        public NetPose[] Logic { get; } = new NetPose[Wire.Slots];
        public NetPose[] VisualPrevious { get; } = new NetPose[Wire.Slots];
        public NetPose[] VisualCurrent { get; } = new NetPose[Wire.Slots];
        public NetworkPuppet?[] Puppets { get; } = new NetworkPuppet?[Wire.Slots];
        public float SendTimer { get; set; }
        public byte[] LastMarkers { get; set; } = Enumerable.Repeat(Wire.NoRole, Wire.MarkerSlots).ToArray();
        public uint MarkerRequest { get; set; }
        public uint LimitBreakRequest { get; set; }
        public uint PendingLimitBreakRequest { get; set; }
        public ushort[] Timelines { get; } = Enumerable.Repeat(Wire.InferTimeline, Wire.Slots).ToArray();
        public float PreviousTimeScale { get; init; }
        public bool PreviousGodMode { get; init; }
    }

    private readonly SimGame game;
    private readonly Dictionary<byte, LobbyEntry> hostLobby = new();
    private NetHost? attachedHost;
    private ClientState lastClientState = ClientState.Idle;
    private ReadyDto? lastSentReady;
    private HostRun? hostRun;
    private ClientRun? clientRun;
    private uint runCounter;

    public MultiplayerSession(SimGame game)
    {
        this.game = game;
        Net = new ConnectionTestSession(LocalName, message => Plugin.Log.Info(message));
        Net.Client.MessageReceived += OnClientMessage;
    }

    public ConnectionTestSession Net { get; }

    public bool IsHosting => Net.Host is not null;
    public bool HostHasPlayers => Net.Host is { Players.Count: > 0 };
    public bool HostControlsRun => IsHosting && (HostHasPlayers || hostRun is not null);
    public bool IsClientConnected => Net.Client.State == ClientState.Connected;
    public bool RunActive => hostRun is not null || clientRun is not null;
    public bool ClientRunActive => clientRun is not null;
    public LobbyStateDto? ClientLobby { get; private set; }
    public bool ClientReady { get; set; }
    public byte ClientRequestedRole { get; private set; } = Wire.NoRole;
    public int MismatchCount { get; private set; }

    public IReadOnlyList<LobbyEntry> HostLobby => hostLobby.Values.OrderBy(e => e.Id).ToList();

    public string RunStatus => hostRun is { } host
        ? $"多人場景進行中：第 {host.Tick} 幀（每秒 60 幀）"
        : clientRun is { } client
            ? client.Clock.Started
                ? $"多人場景進行中：第 {client.Clock.NextTick} 幀，緩衝 {client.Clock.BufferedTicks} 幀（目標 {client.Clock.DelayTicks}），同步差異 {MismatchCount} 次"
                : $"正在緩衝房主的畫面（{Math.Max(0, client.Clock.BufferedTicks)}/{client.Clock.DelayTicks} 幀）…"
            : "";

    // Returns true when the multiplayer run drove Game.Tick this frame.
    public bool Update(float deltaSeconds)
    {
        Net.Poll();
        SyncHostAttachment();
        SyncClientConnection();

        if (hostRun is not null)
        {
            HostRunUpdate(hostRun, deltaSeconds);
            return true;
        }
        if (clientRun is not null)
        {
            ClientRunUpdate(clientRun, deltaSeconds);
            return true;
        }
        return false;
    }

    public void Dispose()
    {
        if (hostRun is not null) EndHostRun(broadcast: true);
        if (clientRun is not null) EndClientRun(null, reset: false);
        Net.Dispose();
    }

    private static bool IsSynced(IScenario scenario) => scenario.Phase.Zone is TopZone or UcobZone;

    private static string HolderName(byte role) =>
        role == LimitBreakArbiter.Nobody ? "nobody" : ((PartyRole)role).ToString();

    private SyncStateDto CaptureSync()
    {
        var party = game.World.Party;
        var dead = new bool[Wire.Slots];
        var statuses = new (ushort, ushort)[Wire.Slots][];
        for (var slot = 0; slot < Wire.Slots; slot++)
        {
            var member = party.Get(slot);
            dead[slot] = member is ISimPartyMember { Dead: true };
            statuses[slot] = member?.ActiveStatuses
                                   .Select(s => (s.StatusId, s.Stacks))
                                   .OrderBy(s => s.StatusId).ThenBy(s => s.Stacks)
                                   .Take(Wire.MaxStatusesPerMember)
                                   .ToArray() ?? [];
        }
        return new SyncStateDto(game.ScenarioElapsed, dead, statuses);
    }

    private static byte[] ReadMarkers(SimParty party)
    {
        var markers = new byte[Wire.MarkerSlots];
        for (var sign = 0; sign < Wire.MarkerSlots; sign++)
        {
            markers[sign] = Wire.NoRole;
            var marked = Markings.Get((Sign)sign).ObjectId;
            if (marked == 0) continue;
            for (byte slot = 0; slot < Wire.Slots; slot++)
                if (party.Get(slot) is { } member && member.GameObjectId.ObjectId == marked)
                    markers[sign] = slot;
        }
        return markers;
    }

    private static void ApplyMarkers(SimParty party, byte[] markers, uint signs = MarkersDto.AllSigns)
    {
        for (var sign = 0; sign < Wire.MarkerSlots; sign++)
        {
            if ((signs & (1u << sign)) == 0) continue;
            if (markers[sign] != Wire.NoRole && party.Get(markers[sign]) is { } member)
                Markings.Set((Sign)sign, member.GameObjectId);
            else
                Markings.Clear((Sign)sign);
        }
    }

    private static void WriteName(SimCharacter member, string name)
    {
        var chara = member.BattleCharaPtr;
        if (chara != null && name.Length > 0) GameObjectHelper.WriteName((NativeGameObject*)chara, name);
    }

    private static string Format((ushort Id, ushort Stacks)[] statuses)
        => string.Join(",", statuses.Select(s => s.Stacks > 1 ? $"{s.Id}x{s.Stacks}" : s.Id.ToString()));

    private static string LocalName()
        => Plugin.Config.MultiplayerName.Trim() is { Length: > 0 } custom
            ? custom
            : Plugin.ObjectTable.LocalPlayer?.Name.TextValue ?? "玩家";

    private static byte[]? OwnAppearance() => Plugin.Config.MultiplayerShareAppearance ? PlayerAppearance.Capture() : null;

    private void SendAppearance()
        => Net.Client.Send(MessageType.Appearance, w => AppearanceDto.Write(w, OwnAppearance()), DeliveryMethod.ReliableOrdered);

    private static string StartBlocker()
        => !ZoneSession.CanStartHere() ? "不在旅館或住宅室內"
            : ZoneSession.BusyDescription();

    // The base animation (walk, run, jump, emote) the real character is playing, relayed so others see it.
    private static ushort LocalTimeline()
    {
        if (Plugin.ObjectTable.LocalPlayer is not { } local) return Wire.InferTimeline;
        var chara = (FFXIVClientStructs.FFXIV.Client.Game.Character.Character*)local.Address;
        return chara->Timeline.TimelineSequencer.Parent == null ? Wire.InferTimeline : chara->Timeline.TimelineSequencer.GetSlotTimeline(0);
    }

    private static uint LocalJob() => Plugin.ObjectTable.LocalPlayer?.ClassJob.RowId ?? 0;

    private static void Chat(string message) => Plugin.ChatGui.Print($"[AnoMech 多人] {message}");
}
