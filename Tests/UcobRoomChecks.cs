using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Party;
using AnoMech.Core.SimObjects;
using AnoMech.Scenarios;
using AnoMech.Scenarios.Ucob;
using AnoMech.Scenarios.Ucob.P1;
using AnoMech.Scenarios.Ucob.P2;
using AnoMech.Scenarios.Ucob.P3;
using AnoMech.Scenarios.Ucob.P4;
using AnoMech.Scenarios.Ucob.P5;
using static UcobSim;

// A multiplayer room, played out. The host runs the fight with bots around the players; then each other player's machine
// runs it again from what the host sends: seed, settings, everyone's positions and the limit breaks. All of them must see
// the same fight. In the game MultiplayerSession does this, but it is native-bound, so the order of its RunHostTick and
// RunClientTick is repeated here.
internal static class UcobRoomChecks
{
    private const float Step = 1f / 60f;
    // Ticks from a press on a player's own machine until the host hears of it.
    private const int Lag = 20;

    private sealed record Part(string Name, Func<IScenario> Make, float Seconds);

    private static readonly Part SeventhUmbral = new("P2 seventh umbral", () => new UcobP2Scenario("", UcobP2Scenario.SeventhUmbral), 25f);

    private static readonly Part[] Parts =
    [
        new("P1 opening", () => new UcobP1OpeningScenario(), 30f),
        new("P1 74%", () => new UcobP1SecondScenario(), 52f),
        new("P1 44%", () => new UcobP1ThirdScenario(), 58f),
        new("P2", () => new UcobP2Scenario("", 0f), 225f),
        new("P2 second round", () => new UcobP2Scenario("", UcobP2Scenario.SecondRound), 100f),
        new("P2 third quote", () => new UcobP2Scenario("", UcobP2Scenario.ThirdQuote), 40f),
        new("P2 dives", () => new UcobP2Scenario("", UcobP2Scenario.Dives), 80f),
        SeventhUmbral,
        new("P3 quickmarch", () => new UcobQuickmarchScenario(), 42f),
        new("P3 blackfire", () => new UcobBlackfireScenario(), 47f),
        new("P3 fellruin", () => new UcobFellruinScenario(), 53f),
        new("P3 heavensfall", () => new UcobHeavensfallScenario(), 58f),
        new("P3 tenstrike", () => new UcobTenstrikeScenario(), 58f),
        new("P3 octet", () => new UcobOctetScenario(), 54f),
        new("P4", () => new UcobP4Scenario("", 0f), 135f),
        new("P4 second round", () => new UcobP4Scenario("", UcobP4Scenario.SecondRound), 72f),
        new("P5", () => new UcobP5Scenario("", UcobP5Scenario.Opening), 211f),
        new("P5 second flares", () => new UcobP5Scenario("", UcobP5Scenario.SecondFlares), 146f),
        new("P5 third flares", () => new UcobP5Scenario("", UcobP5Scenario.ThirdFlares), 96f),
        new("P5 fourth flares", () => new UcobP5Scenario("", UcobP5Scenario.FourthFlares), 45f),
    ];

    // The host first. Between them: no tank, either tank and both tanks in a player's hands, the host's own among them.
    private static readonly PartyRole[][] Rooms =
    [
        [PartyRole.MeleeDpsA, PartyRole.MainTank, PartyRole.ShieldHealer],
        [PartyRole.RegenHealer, PartyRole.OffTank],
        [PartyRole.OffTank, PartyRole.MainTank, PartyRole.CasterDps],
        [PartyRole.PhysRangedDps, PartyRole.MeleeDpsB],
    ];

    private sealed record Frame(Vector3[] Poses, bool[] Dead, PartyRole? Press, string? State);

    public static void Run()
    {
        foreach (var strat in Strats)
        {
            CheckPressTiming(strat);
            foreach (var part in Parts)
                foreach (var room in Rooms)
                {
                    // Where two spots are nearly level, a player and a bot may both pick the same one. Not twice in a row.
                    if (Play(part, strat, room).Death != null && Play(part, strat, room).Death is { } death) throw new Exception(death);
                    // Whatever goes wrong has to go wrong alike.
                    Play(part, strat, room, stops: true);
                }
        }
        Console.WriteLine("UCOB room checks passed.");
    }

    // The press takes effect on the tank's own machine before the host hears of it, so the two disagree about when it
    // starts and when it runs out. The host's word goes.
    private static void CheckPressTiming(UcobStrat strat)
    {
        const float blaze = 216.8f - UcobP2Scenario.SeventhUmbral;
        const float between = Lag * Step / 2;
        PartyRole[] room = [PartyRole.RegenHealer, PartyRole.MainTank, PartyRole.MeleeDpsA];
        Check(Play(SeventhUmbral, strat, room, pressAt: blaze - 8f - between).Death == null, "A limit break that still holds on the host saves everyone.");
        var late = Play(SeventhUmbral, strat, room, pressAt: blaze - between);
        Check(late.Death != null && late.Reason == "靈災之焰落下時沒有坦克極限技", $"One the host hears of too late saves nobody, and the room is told why: {late.Reason}");
    }

    // `stops`: one of the players stands still from some moment on. `pressAt`: when a player on a tank presses, in seconds
    // on their own machine; when a bot would, unless given.
    private static (string? Death, string? Reason) Play(Part part, UcobStrat strat, PartyRole[] room, bool stops = false, float? pressAt = null)
    {
        var seed = ulong.TryParse(Environment.GetEnvironmentVariable("UCOB_SEED"), out var given) ? given : (ulong)Random.Shared.Next();
        var roll = new Random((int)seed);
        var humans = room.Aggregate(0, (mask, role) => mask | 1 << (int)role);
        Settle(roll);

        // The players do what bots would in their place, seeing everyone else where the host has them.
        var (players, bots) = (part.Make(), new SimParty { PlayerRole = PartyRole.MeleeDpsA });
        var rehearsal = Start(players, strat, seed, bots);
        var (idler, stopsAt) = (room[roll.Next(room.Length)], stops ? roll.Next((int)(part.Seconds / Step)) : -1);
        var name = $"{strat} {part.Name}, {string.Join(" + ", room)}{(stops ? $", {idler} stops at {stopsAt * Step:F1}" : "")} (seed {seed})";

        MultiplayerContext.Begin(MultiplayerRole.Host, humans, null);
        var fight = part.Make();
        var host = Start(fight, strat, seed, new SimParty(room[0]));
        var settings = MultiplayerContext.OverridePayload;
        string? reason = null;
        var frames = new List<Frame>();
        List<(int Tick, PartyRole Tank)> presses = pressAt is { } at ? [((int)(at / Step), PartyRole.MainTank)] : [];
        // As in the game, five seconds after a death it is over.
        for (var dead = 0; host.Elapsed < part.Seconds && dead < 5 / Step; dead += frames[^1].Dead.Contains(true) ? 1 : 0)
        {
            var t = frames.Count;
            MultiplayerContext.End();
            if (t == stopsAt) bots.Get(idler)!.NetworkPose = bots.Get(idler)!.Position;
            Tick(rehearsal, players, seed, t);
            if (pressAt == null && rehearsal.LimitBreakPresses.Count > presses.Count) presses.Add((t, rehearsal.LimitBreakPresses[^1].Role));

            MultiplayerContext.Begin(MultiplayerRole.Host, humans, settings);
            MultiplayerContext.RunFailed = cause => reason ??= cause;
            PartyRole? press = null;
            foreach (var (tick, tank) in presses)
                // Left alone by the bots, it is for a player to press.
                if ((room.Contains(tank) ? tank : room.Where(r => r.IsTank()).Cast<PartyRole?>().FirstOrDefault()) is { } owner
                    && t == tick + (owner == room[0] ? 1 : Lag) && host.LimitBreaks is { IsAvailable: true } bar
                    // Too late once the tank is dead: the host refuses it, and the tank's own machine takes it back.
                    && host.Party.Get(owner).IsAlive())
                    bar.TryStart((press = owner).Value);
            foreach (var role in room) host.Party.Get(role)!.NetworkPose = bots.Get(role)!.Position;
            Tick(host, fight, seed, t);
            foreach (var role in Roles.Except(room)) bots.Get(role)!.NetworkPose = host.Party.Get(role)!.Position;
            frames.Add(new Frame(Poses(host), Roles.Select(r => !host.Party.Get(r).IsAlive()).ToArray(), press, t % 6 == 0 ? Describe(host) : null));
        }
        MultiplayerContext.End();
        var fall = frames.FindIndex(f => f.Dead.Contains(true));
        var death = fall < 0 ? null
            : $"{name}: at {fall * Step:F2} {string.Join("; ", Roles.Where(r => frames[fall].Dead[(int)r]).Select(r => $"{r} {host.Party.Get(r)!.DeathCause}"))}.";

        foreach (var seat in room.Skip(1))
        {
            // What this player has chosen in their own window must not matter.
            Settle(roll);
            MultiplayerContext.Begin(MultiplayerRole.Client, humans, settings);
            var replay = part.Make();
            var guest = Start(replay, strat, seed, new SimParty(seat));
            var hostsWord = false;
            for (var t = 0; t < frames.Count && !hostsWord; t++)
            {
                var frame = frames[t];
                if (t + Lag < frames.Count && frames[t + Lag].Press == seat) guest.LimitBreaks?.TryStart(seat);
                if (frame.Press is { } other && other != seat) guest.LimitBreaks?.TryStart(other);
                foreach (var role in Roles) guest.Party.Get(role)!.NetworkPose = frame.Poses[(int)role];
                Tick(guest, replay, seed, t);
                foreach (var role in Roles)
                {
                    var member = guest.Party.Get(role)!;
                    if (member.IsAlive() != frame.Dead[(int)role]) continue;
                    // Only what a limit break decides is left to the host, whose frame then says who died of it.
                    hostsWord = member.IsAlive() && guest.LimitBreaks != null;
                    Check(hostsWord, $"{name}: at {t * Step:F2} {role} is {(member.IsAlive() ? "alive" : $"dead ({member.DeathCause})")} for {seat} but not for the host.");
                }
                if (!hostsWord && frame.State is { } state) Same(state, Describe(guest), $"{name}: at {t * Step:F2} {seat} sees");
            }
            MultiplayerContext.End();
            Check(hostsWord || guest.LimitBreakPresses.Select(p => p.Role).SequenceEqual(host.LimitBreakPresses.Select(p => p.Role)),
                $"{name}: {seat} and the host must see the same tank press.");
        }
        return (death, reason);
    }

    private static void Settle(Random roll)
    {
        var p1 = UcobP1SettingsWindow.Shared.Overrides;
        (p1.FarBaiter, p1.FireballTarget, p1.OrbTarget, p1.HellTarget) =
            ((PartyRole)roll.Next(2, 8), (PartyRole)roll.Next(2, 8), (PartyRole)roll.Next(4, 7), (PartyRole)roll.Next(1, 8));
        UcobSettingsWindow.Shared.Overrides.Preferred = (PartyRole)roll.Next(8);
    }

    private static SimWorld Start(IScenario scenario, UcobStrat strat, ulong seed, SimParty party)
    {
        var world = new SimWorld { ArenaRadius = ArenaRadius, Party = party };
        foreach (var member in world.Party.ActiveMembers()) member.SimulateMovement = true;
        SimRandom.Reseed(seed, -1);
        scenario.Run(world, (int)strat);
        return world;
    }

    private static void Tick(SimWorld world, IScenario scenario, ulong seed, int tick)
    {
        SimRandom.Reseed(seed, tick);
        world.Tick(Step);
        scenario.Tick(Step, world.Elapsed);
    }

    private static Vector3[] Poses(SimWorld world) => Roles.Select(r => world.Party.Get(r)!.Position).ToArray();

    // Everything a player could see, one thing a line.
    private static string Describe(SimWorld world) => string.Join("\n",
        Roles.Select(r => (Role: r, Member: world.Party.Get(r)!))
            .Select(m => $"{m.Role} at {m.Member.Position} with {string.Join(",", m.Member.Statuses.Order().Select(s => $"{s}x{m.Member.FindStatus(s)!.Stacks}"))}, marked {string.Join(",", m.Member.Lockons)}")
            .Concat(world.Enemies.Where(e => !e.Despawned).Select(e => $"{e.BNpcBaseId:X} at {e.Position} {(e.Visible ? "visible" : "")} {(e.Targetable ? "targetable" : "")}"))
            .Concat(world.EventObjects.Where(o => !o.Despawned).Select(o => $"{o.EObjId:X} at {o.Position}"))
            .Concat(world.Tethers.Where(t => t.IsActive).Select(t => $"tether {t.TetherId} on {(t.A ?? t.B)?.GameObjectId}"))
            .Concat(world.Casts.TakeLast(20).Select(c => $"{c.Caster.BNpcBaseId:X} casts {c.ActionId} at {c.Time} from {c.SourcePosition} onto {c.TargetId}"))
            .Append($"{world.Casts.Count} casts"));

    private static void Same(string host, string guest, string what)
    {
        if (host == guest) return;
        var differ = host.Split('\n').Zip(guest.Split('\n')).FirstOrDefault(pair => pair.First != pair.Second);
        throw new Exception($"{what} \"{differ.Second}\", the host \"{differ.First}\".");
    }
}
