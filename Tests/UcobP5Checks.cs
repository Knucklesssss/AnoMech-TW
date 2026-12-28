using System.Numerics;
using AnoMech.Core.Game.Party;
using AnoMech.Scenarios.Ucob;
using AnoMech.Scenarios.Ucob.P5;
using static AnoMech.Scenarios.Ucob.UcobConstants;
using static UcobSim;

internal static class UcobP5Checks
{
    public static void Run()
    {
        Flares();
        AkhMorn();
        Idle();

        // Each run rolls its own exaflares; the rest of the checks go on until every order of the lanes came up.
        // UCOB_REPEATS soaks more of them.
        var repeats = int.TryParse(Environment.GetEnvironmentVariable("UCOB_REPEATS"), out var n) ? n : 1;
        foreach (var strat in Strats)
        {
            var orders = new HashSet<string>();
            for (var i = 0; i < 60 * repeats || orders.Count < 90; i++)
            {
                UcobSettingsWindow.Shared.Overrides.Preferred = i % 9 == 8 ? null : (PartyRole)(i % 9);
                var fps = i % 2 == 0 ? 20f : 60f;
                var whole = Play(new UcobP5Scenario("", UcobP5Scenario.Opening), 211f, fps, (int)strat, $"{strat} P5 {i}");
                Check(whole.Count(ActionId.ExaflareFirst) == 24 && whole.Count(ActionId.ExaflareRest) == 120, "P5: four sets of six lanes, six bursts each.");
                Check(whole.Count(ActionId.AkhMorn) == 4 && whole.Count(ActionId.AkhMornHit) == 14, "P5: Akh Morn hits 3, 4, 5 and 6 times.");
                Check(whole.Count(ActionId.MornAfah) == 5 && whole.Count(ActionId.MornAfahEnrage) == 1, "P5: five stacks, then the enrage.");
                foreach (var order in Orders(whole)) orders.Add(order);
                Play(new UcobP5Scenario("", UcobP5Scenario.SecondFlares), 146f, fps, (int)strat, $"{strat} P5 second flares {i}");
                Play(new UcobP5Scenario("", UcobP5Scenario.ThirdFlares), 96f, fps, (int)strat, $"{strat} P5 third flares {i}");
                Play(new UcobP5Scenario("", UcobP5Scenario.FourthFlares), 45f, fps, (int)strat, $"{strat} P5 fourth flares {i}");
            }
            Console.WriteLine($"{strat}: {orders.Count} lane orders.");
        }
        UcobSettingsWindow.Shared.Overrides.Preferred = null;
        Console.WriteLine("UCOB P5 checks passed.");
    }

    // Which lanes went up in which pair, read back from where the arrows were cast.
    private static IEnumerable<string> Orders(Played run)
        => run.World.Casts.Where(c => c.ActionId == ActionId.ExaflareFirst).Select(c => Flat(c.SourcePosition)).Chunk(6).Select(starts =>
        {
            var travel = -Vector2.Normalize(starts.Aggregate(Vector2.Add));
            var lanes = starts.Select(at => (int)MathF.Round(at.X * travel.Y - at.Y * travel.X)).ToArray();
            return string.Join('/', lanes.Chunk(2).Select(pair => string.Join(',', pair.Order())));
        });

    private static void Flares()
    {
        // Rolling south, seen from above: they start in the north.
        var set = new UcobFlares(0f, [4f, -4f, 12f, 20f, -20f, -12f]);
        Check(Vector2.Distance(set.Burst(4f, 0) with { X = 0f }, new Vector2(0f, -20f)) < 0.01f, "The first burst is 20y back.");
        Check(Vector2.Distance(set.Burst(4f, 5) with { X = 0f }, new Vector2(0f, 20f)) < 0.01f, "The sixth burst is 20y on.");
        Check(MathF.Abs(MathF.Abs(set.Burst(4f, 3).X) - 4f) < 0.01f, "A burst stays on its lane.");
        Check(set.Pair(1).SequenceEqual([12f, 20f]), "Lanes go up two at a time.");
        Check(MathF.Abs(UcobExaflares.BurstAt(0) - 3.97f) < 0.01f && MathF.Abs(UcobExaflares.BurstAt(1) - 5.58f) < 0.01f
            && MathF.Abs(UcobExaflares.BurstAt(5) - 11.484f) < 0.01f, "The bursts keep the logged rhythm.");
    }

    private static void AkhMorn()
    {
        var tanks = Positions((0, new(0f, -6f)), (1, new(1f, -6f)), (4, new(0f, 3f)));
        Check(UcobP5Rules.AkhMornVictims(tanks, 0).Count == 0, "Two tanks share Akh Morn.");
        Check(UcobP5Rules.AkhMornVictims(Positions((0, new(0f, -6f)), (1, new(0f, 3f))), 0).SequenceEqual([0]), "One tank alone needs an invulnerability.");
        Check(UcobP5Rules.AkhMornVictims(Positions((0, new(0f, -6f)), (1, new(1f, -6f)), (4, new(0f, -3f))), 0).SequenceEqual([4]), "It is not for anyone else.");
        Check(UcobP5Rules.AkhMornVictims(Positions((1, new(1f, -6f))), 0).Count == 0, "A dead tank is not hit again.");
    }

    private static void Idle()
    {
        Check(Play(new UcobP5Scenario("", UcobP5Scenario.Opening), 20f, 20f, null).Deaths.Length > 0, "P5: tanks who stay in the group take it with them.");
        Check(Play(new UcobP5Scenario("", UcobP5Scenario.SecondFlares), 30f, 20f, null).Deaths.Contains("被百京火光炸到"), "P5: the exaflares must cross the middle.");
        UcobSettingsWindow.Shared.Overrides.Preferred = PartyRole.MainTank;
        var stray = Play(new UcobP5Scenario("", UcobP5Scenario.Opening), 9.5f, 20f, 0, null,
            (9f, world => world.Party.Get(PartyRole.PhysRangedDps)!.SetPosition(new(new Vector3(12f, 0f, 0f), 0f))));
        Check(stray.Deaths.Length == 7, "P5: Morn Afah needs everyone.");
    }
}
