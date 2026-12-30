using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Party;
using AnoMech.Core.SimObjects;
using AnoMech.Scenarios.Ucob;
using AnoMech.Scenarios.Ucob.P2;
using static UcobSim;

internal static class UcobP2Checks
{
    public static void Run()
    {
        CheckNaelsMoves();
        CheckCallOuts();
        CheckLateStart();
        CheckWayBackFromMarkerC();
        foreach (var from in new[] { 0f, UcobP2Scenario.SecondRound, UcobP2Scenario.ThirdQuote, UcobP2Scenario.Dives, UcobP2Scenario.SeventhUmbral })
            Check(Play(new UcobP2Scenario("", from), 225f - from, 20f, null).Deaths.Length > 0, $"P2 from {from}: an idle party must not live.");

        // Each run rolls its own call-outs; UCOB_REPEATS soaks more of them.
        var repeats = int.TryParse(Environment.GetEnvironmentVariable("UCOB_REPEATS"), out var n) ? n : 1;
        foreach (var strat in Strats)
            for (var i = 0; i < 40 * repeats; i++)
            {
                UcobSettingsWindow.Shared.Overrides.Preferred = i % 9 == 8 ? null : (PartyRole)(i % 9);
                var fps = i % 2 == 0 ? 20f : 60f;
                PlayFrom(0f, 225f, "run");
                PlayFrom(UcobP2Scenario.SecondRound, 100f, "second round");
                PlayFrom(UcobP2Scenario.ThirdQuote, 40f, "third quote");
                var dives = PlayFrom(UcobP2Scenario.Dives, 80f, "dives");
                if (strat == UcobStrat.Minto) CheckMintosNovas(dives);
                PlayFrom(UcobP2Scenario.SeventhUmbral, 25f, "seventh umbral");

                Played PlayFrom(float from, float seconds, string part)
                    => Play(new UcobP2Scenario("", from), seconds, fps, (int)strat, $"{strat} P2 {part} {i}");
            }
        Console.WriteLine("UCOB P2 checks passed.");
    }

    // Where they fall in minto's P2 video: the first diver's on mark B and on the way back, the second's due south
    // and just short of mark C.
    private static void CheckMintosNovas(Played dives)
    {
        Vector2[] video = [new(17.6f, -8.2f), new(14.2f, -6.6f), new(0f, 13.9f), new(-4.8f, 16.5f)];
        var novas = dives.World.EventObjects.Where(o => o.EObjId == UcobConstants.EObjId.Hypernova).Select(o => Flat(o.Position)).ToList();
        Check(novas.Count == 4 && novas.Zip(video).All(pair => Vector2.Distance(pair.First, pair.Second) < 1f),
            $"Minto P2 dives: the hypernovas fall at {string.Join(" ", novas.Select(at => at.ToString("F1")))}, not where they do in the video.");
        var markB = UcobConstants.GuideWaymarks.Single(mark => mark.Slot == WaymarkSlot.B).Offset;
        Check(Vector2.Distance(Flat(markB), novas[0]) < 0.5f, $"Minto P2 dives: the first diver stands off mark B, which is at {Flat(markB):F1}.");
    }

    // In minto's P2 video the first diver starts back 0.35s after the marker goes out. Two seconds after the first
    // hypernova hit they are still 3.9y from its middle, unhurt.
    private static void CheckLateStart()
    {
        SimCharacter? diver = null;
        Play(new UcobP2Scenario("", UcobP2Scenario.Dives), 30f, 60f, (int)UcobStrat.Minto, "Minto P2 dives, first diver late",
            (143.92f - UcobP2Scenario.Dives, world =>
            {
                diver = Roles.Select(role => world.Party.Get(role)!).MinBy(member => Vector2.Distance(Flat(member.Position), new Vector2(17.6f, -8.2f)))!;
                diver.MoveTo(diver.Position);
            }),
            (144.15f - UcobP2Scenario.Dives, _ => diver!.MoveTo(Vector3.Zero)));
    }

    // The first dive lands 1.2s after the second diver may leave mark C. Even 0.35s late they must be out of its lanes.
    private static void CheckWayBackFromMarkerC()
    {
        for (var i = 0; i < 200; i++)
        {
            var state = new UcobP2State(new UcobOverrides(), UcobP2Scenario.Dives);
            var way = UcobP2Layout.BackFromMarkerC(state) - UcobP2Layout.MarkerC;
            var at = UcobP2Layout.MarkerC + Vector2.Normalize(way) * 6f * 0.85f;
            foreach (var (spot, _) in state.Dragons.Take(2))
            {
                var from = UcobP2Rules.DragonSpot(spot);
                Check(UcobRules.InLane(Positions((0, at)), from, Vector2.Normalize(UcobP2Layout.MarkerB - from), UcobP2Rules.LaneLength, UcobP2Rules.LaneHalfWidth).Count == 0,
                    $"Minto P2 dives: the way back from mark C runs through the first dive with a dragon at spot {spot}.");
            }
        }
    }

    // Over the whole phase lightning and Doom each come for everyone once, and a dive never for whoever holds Nael.
    private static void CheckCallOuts()
    {
        foreach (var from in new[] { 0f, UcobP2Scenario.SecondRound, UcobP2Scenario.ThirdQuote })
            for (var i = 0; i < 180; i++)
            {
                var picked = i % 9 == 8 ? (PartyRole?)null : (PartyRole)(i % 9);
                var state = new UcobP2State(new UcobOverrides { Preferred = picked }, from);
                Check(state.Lightning.All(pair => pair.Count == 2) && state.Lightning.SelectMany(pair => pair).Order().SequenceEqual(Roles),
                    "P2: lightning takes every player once.");
                Check(state.Dooms.Select(round => round.Count).SequenceEqual([2, 3, 3]) && state.Dooms.SelectMany(round => round).Order().SequenceEqual(Roles),
                    "P2: Doom takes every player once.");
                Check(state.Divers.Distinct().Count() == 3 && !state.Divers.Contains(PartyRole.OffTank), "P2: the dives pass over the tank who holds Nael by then.");
                if (picked is not { } role) continue;
                Check(state.Lightning.Skip(from == 0f ? 0 : from == UcobP2Scenario.SecondRound ? 1 : 3).Any(pair => pair.Contains(role)),
                    $"P2 from {from}: a picked player has their lightning still to come.");
                Check(state.Dooms.Skip(from == 0f ? 0 : from == UcobP2Scenario.SecondRound ? 1 : 2).Any(round => round.Contains(role)),
                    $"P2 from {from}: a picked player has their Doom still to come.");
            }
    }

    private static void CheckNaelsMoves()
    {
        // Nael in the middle; MT under her, ST just past the dynamo's hole, H1 outside the chariot, H2 beyond everything.
        var at = Positions((0, new Vector2(0, 5.9f)), (1, new Vector2(0, 6.1f)), (2, new Vector2(8.6f, 0)), (3, new Vector2(22.1f, 0)));
        List<int> Hit(UcobNaelMove move, int target = 0) => UcobNael.Victims(move, at, Vector2.Zero, target);
        Check(Hit(UcobNaelMove.LunarDynamo).SequenceEqual([1, 2]), "The dynamo spares her feet and whoever is out of its reach.");
        Check(Hit(UcobNaelMove.IronChariot).SequenceEqual([0, 1]), "The chariot hits everyone near her.");
        Check(Hit(UcobNaelMove.RavenDive).SequenceEqual([1]), "The raven dive spares only the one it lands on.");
        Check(Hit(UcobNaelMove.MeteorStream).Order().SequenceEqual([0, 1]), "Two meteors that overlap kill both.");
        Check(Hit(UcobNaelMove.ThermionicBeam).Order().SequenceEqual([0, 1]), "Too few in the beam die.");
        at = Positions((0, Vector2.Zero), (1, Vector2.One), (2, Vector2.One), (3, Vector2.One), (4, Vector2.One), (5, Vector2.One));
        Check(Hit(UcobNaelMove.ThermionicBeam).Count == 0, "Six share the beam.");
    }
}
