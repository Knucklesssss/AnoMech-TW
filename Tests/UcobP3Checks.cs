using System.Numerics;
using AnoMech.Core.Game.Party;
using AnoMech.Scenarios;
using AnoMech.Scenarios.Ucob;
using AnoMech.Scenarios.Ucob.P3;
using static AnoMech.Scenarios.Ucob.UcobConstants;
using static UcobSim;

internal static class UcobP3Checks
{
    // Each trio's scenario and how long it runs.
    private static readonly (string Name, Func<IScenario> Make, float End)[] Trios =
    [
        ("quickmarch", () => new UcobQuickmarchScenario(), 42f),
        ("blackfire", () => new UcobBlackfireScenario(), 47f),
        ("fellruin", () => new UcobFellruinScenario(), 53f),
        ("heavensfall", () => new UcobHeavensfallScenario(), 58f),
        ("tenstrike", () => new UcobTenstrikeScenario(), 58f),
        ("octet", () => new UcobOctetScenario(), 54f),
    ];

    // The logs stop within Tenstrike and never saw the Octet.
    private static readonly Dictionary<string, (uint[] Ids, float[] Log)[]> Logs = new()
    {
        ["quickmarch"] =
        [
            ([ActionId.QuickmarchTrio], [-4f]), ([ActionId.MegaflareDive, ActionId.LunarDive, ActionId.TwistingDive], [4.36f]),
            ([LockonId.MegaflareStack], [11.28f]), ([ActionId.MegaflarePuddle], [11.37f]), ([ActionId.MegaflareSpread], [12.36f]),
            ([LockonId.EarthShaker], [13.64f]), ([ActionId.MegaflareStack], [16.39f]), ([ActionId.EarthShaker], [18.74f]),
            ([ActionId.TempestWing], [20.8f]), ([ActionId.TempestWingHit], [21.95f]), ([ActionId.FlareBreath], [24.9f]), ([ActionId.Flatten], [29.01f]),
        ],
        ["blackfire"] =
        [
            ([LockonId.MegaflareDive], [4.27f]), ([ActionId.LiquidHell], [4.36f, 5.52f, 6.68f, 7.84f, 9.01f]), ([ActionId.MegaflareDive], [4.4f]),
            ([ActionId.ThermionicBeam], [7.38f]), ([ActionId.MegaflareTower], [10.39f]), ([LockonId.MegaflareStack], [11.29f]),
            ([ActionId.Hypernova], [14.53f, 16.12f, 17.68f, 19.26f]), ([ActionId.MegaflareStack], [16.39f]), ([ActionId.Gigaflare], [18.72f]),
            ([ActionId.FlareBreath], [33.86f, 35.96f, 38.06f]),
        ],
        ["fellruin"] =
        [
            ([ActionId.LunarDynamo, ActionId.RavenDive, ActionId.MeteorStream], [9.48f, 12.53f, 19.71f]), ([ActionId.AethericProfusion], [11.38f]),
            ([ActionId.TempestWing], [15.44f]), ([ActionId.TempestWingHit], [16.61f]), ([ActionId.Gigaflare], [18.57f]),
            ([ActionId.FlareBreath], [29.9f, 44.21f]), ([ActionId.Flatten], [35.04f]),
        ],
        ["heavensfall"] =
        [
            ([LockonId.MegaflareDive, LockonId.TwistingDive], [4.27f]), ([ActionId.MegaflareDive, ActionId.TwistingDive], [4.41f]),
            ([ActionId.MegaflareTower], [10.39f]), ([ActionId.Heavensfall], [10.88f]), ([ActionId.MegaflarePuddle], [11.38f]), ([ActionId.HeavensfallHit], [15.98f]),
            ([ActionId.ThermalBurst], [20f, 22.02f, 22.56f, 23.09f, 23.63f, 24.17f, 24.7f, 25.24f]), ([ActionId.Hypernova], [21.57f, 23.14f, 24.7f]),
            ([LockonId.Fireball], [25.69f]), ([ActionId.Gigaflare], [29.76f]), ([ActionId.Fireball], [30.83f]), ([ActionId.FlareBreath], [44.92f, 47.02f, 49.12f]),
        ],
        ["tenstrike"] = [([LockonId.Generate], [4.26f, 8.42f]), ([ActionId.Generate], [4.35f, 8.51f]), ([ActionId.MeteorStream], [8.28f, 9.31f, 10.29f, 11.32f])],
    };

    public static void Run()
    {
        CheckRules();
        CheckCallOuts();
        CheckTowers();
        CheckTheWayPastTheStack();
        CheckQuickmarch();
        // Each run rolls its own call-outs; UCOB_REPEATS soaks more of them, UCOB_TRIO picks one trio.
        var repeats = int.TryParse(Environment.GetEnvironmentVariable("UCOB_REPEATS"), out var n) ? n : 1;
        var only = Environment.GetEnvironmentVariable("UCOB_TRIO");
        foreach (var (name, make, end) in Trios.Where(trio => only is null or "" || trio.Name == only))
        {
            // Nobody who stands still gets through a trio.
            for (var i = 0; i < 5; i++) Check(Play(make(), end, 20f, null).Deaths.Length > 0, $"P3 {name}: an idle party must not live.");
            if (Logs.TryGetValue(name, out var log)) CheckTimeline(make(), UcobTrioScenario<UcobQuickmarchState>.From, end, $"P3 {name}", log);
            foreach (var strat in Strats)
            {
                if (name is "quickmarch" or "heavensfall" or "octet")
                    CheckTwisterTimes(make(), end, strat, $"P3 {name}", ActionId.TwistingDive, shows: 4.9f);
                for (var i = 0; i < 100 * repeats; i++)
                {
                    UcobSettingsWindow.Shared.Overrides.Preferred = i % 9 == 8 ? null : (PartyRole)(i % 9);
                    Play(make(), end, i % 2 == 0 ? 20f : 60f, (int)strat, $"{strat} P3 {name} {i}");
                }
            }
        }
        Console.WriteLine("UCOB P3 checks passed.");
    }

    private static void CheckCallOuts()
    {
        for (var i = 0; i < 180; i++)
        {
            var overrides = new UcobOverrides { Preferred = i % 9 == 8 ? null : (PartyRole)(i % 9) };
            Check(new UcobFellruinState(overrides).WingTargets is [var one, var other] && one != other && !one.IsTank() && !other.IsTank(),
                "P3 fellruin: the wings come for two who are not tanks.");
            var stream = new UcobTenstrikeState(overrides).StreamOrder;
            Check(stream.Order().SequenceEqual(Roles) && stream.Take(3).All(r => r is PartyRole.MeleeDpsA or PartyRole.MeleeDpsB or PartyRole.PhysRangedDps)
                && stream.TakeLast(2).All(r => r.IsTank()), "P3 tenstrike: the meteors fall on the DPS, then the healers, then the tanks.");
        }
    }

    // As in the group's own logs, every pull alike.
    private static void CheckTowers()
    {
        for (var i = 0; i < 20; i++)
        {
            var blackfire = new UcobBlackfireState(new UcobOverrides());
            var towers = blackfire.Towers.Select(at => UcobRules.Turn(at, -blackfire.North)).ToList();
            Check(towers.All(at => Vector2.Distance(Vector2.Abs(at), new Vector2(9.9f, 9.9f)) < 0.1f)
                && towers.Select(at => (at.X > 0f, at.Y > 0f)).Distinct().Count() == 4, "P3 blackfire: the towers stand 14y out, 45 degrees off Nael and the three sides.");
            Check(new UcobHeavensfallState(new UcobOverrides()).Towers.All(at => MathF.Abs(at.Length() - 22f) < 0.1f),
                "P3 heavensfall: the towers stand on the fence.");
        }
    }

    // tuuf's H2, once H3 is marked: the first hypernova may come for them 0.7s into the leg that passes the stack. Nobody on
    // it may stand in the circle, wherever the bots' random offsets put the two.
    private static void CheckTheWayPastTheStack()
    {
        for (var i = 0; i < 50; i++)
        {
            var state = new UcobBlackfireState(new UcobOverrides(), UcobStrat.Tuuf);
            if (state.CrossOver(PartyRole.ShieldHealer, 0) is not { } from) continue;
            var nova = from + Vector2.Normalize(state.CrossOver(PartyRole.ShieldHealer, 1)!.Value - from) * 6f * 0.7f;
            var near = state.StackTargets.Min(role => Vector2.Distance(state.WaitSpot(role), nova));
            Check(near > UcobPuddleKind.Hypernova.Radius + 0.7f, $"Tuuf P3 blackfire: a hypernova on H2 on their way falls {near:F2}y from somebody on the stack.");
        }
    }

    // As in the group's own logs, every pull alike: Bahamut between the two, 10y to either side of him.
    private static void CheckQuickmarch()
    {
        for (var i = 0; i < 20; i++)
        {
            var state = new UcobQuickmarchState(new UcobOverrides());
            foreach (var (boss, x) in new[] { (UcobBoss.Bahamut, 0f), (UcobBoss.Nael, 10f), (UcobBoss.Twintania, -10f) })
            {
                var at = UcobRules.Turn(state.BossSpot(boss), -state.North);
                Check(Vector2.Distance(at, new Vector2(x, -22f)) < 0.1f, $"P3 quickmarch: with Bahamut in the north {boss} comes up at {at:F1}, not at {x}, -22.");
            }
        }
    }

    private static void CheckRules()
    {
        // MT north of the boss, H1 east, H2 west, D1 beside H1.
        var at = Positions((0, new Vector2(0, -10)), (2, new Vector2(10, 0)), (3, new Vector2(-10, 0)), (4, new Vector2(10, 1)));
        Check(UcobP3Rules.ShakerVictims(at, [2, 3], Vector2.Zero).SequenceEqual([4]), "An earth shaker kills whoever is dragged into one.");
        Check(UcobP3Rules.ShakerVictims(at, [0, 3], Vector2.Zero).Count == 0, "Shakers in their own quarters kill nobody.");
        Check(UcobP3Rules.ShakerVictims(at, [2, 4], Vector2.Zero).Order().SequenceEqual([2, 4]), "Two shakers that overlap kill both.");
        Check(UcobP3Rules.BreathVictims(at, 0, Vector2.Zero).Count == 0, "Nobody else stands before Bahamut.");
        Check(UcobP3Rules.BreathVictims(at, 2, Vector2.Zero).SequenceEqual([2, 4]), "The breath kills anyone but a tank.");
        Check(UcobP3Rules.WingVictims(at, [0, 3]).SequenceEqual([3]), "A wing left on a healer kills them.");
        at[1] = new Vector2(1, -10);
        Check(UcobP3Rules.WingVictims(at, [0]).SequenceEqual([1]), "A wing throws whoever stands by its tank.");
        Check(UcobP3Rules.StackVictims(at, new Vector2(10, 0), 5f, 3).Order().SequenceEqual([2, 4]), "Too few sharers die.");
        Check(UcobP3Rules.StackVictims(at, new Vector2(10, 0), 5f, 2).Count == 0, "Enough sharers live.");
    }
}
