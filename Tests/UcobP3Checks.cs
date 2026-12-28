using System.Numerics;
using AnoMech.Core.Game.Party;
using AnoMech.Scenarios;
using AnoMech.Scenarios.Ucob;
using AnoMech.Scenarios.Ucob.P3;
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

    public static void Run()
    {
        CheckRules();
        CheckCallOuts();
        // Each run rolls its own call-outs; UCOB_REPEATS soaks more of them, UCOB_TRIO picks one trio.
        var repeats = int.TryParse(Environment.GetEnvironmentVariable("UCOB_REPEATS"), out var n) ? n : 1;
        var only = Environment.GetEnvironmentVariable("UCOB_TRIO");
        foreach (var (name, make, end) in Trios.Where(trio => only is null or "" || trio.Name == only))
        {
            // Nobody who stands still gets through a trio.
            for (var i = 0; i < 5; i++) Check(Play(make(), end, 20f, null).Deaths.Length > 0, $"P3 {name}: an idle party must not live.");
            foreach (var strat in Strats)
                for (var i = 0; i < 100 * repeats; i++)
                {
                    UcobSettingsWindow.Shared.Overrides.Preferred = i % 9 == 8 ? null : (PartyRole)(i % 9);
                    Play(make(), end, i % 2 == 0 ? 20f : 60f, (int)strat, $"{strat} P3 {name} {i}");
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
