using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Party;
using AnoMech.Core.SimObjects;
using AnoMech.Scenarios.Ucob;
using AnoMech.Scenarios.Ucob.P2;
using static AnoMech.Scenarios.Ucob.UcobConstants;
using static UcobSim;

internal static class UcobP2Checks
{
    public static void Run()
    {
        CheckNaelsMoves();
        CheckCallOuts();
        CheckTimes();
        CheckAgainstTheLogs();
        CheckDiveLine();
        CheckLateStart();
        CheckSecondBait();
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

    // Where they fall in minto's P2 video: the first diver's on mark B, the second's due south and just short of mark C.
    // Only the first diver's other one is not off the video, where they have left by then; in the group's logs the two
    // fall together, as the dive is still following them.
    private static void CheckMintosNovas(Played dives)
    {
        Vector2[] video = [new(17.6f, -8.2f), new(17.6f, -8.2f), new(0f, 13.9f), new(-4.8f, 16.5f)];
        var novas = dives.World.EventObjects.Where(o => o.EObjId == EObjId.Hypernova).Select(o => Flat(o.Position)).ToList();
        Check(novas.Count == 4 && novas.Zip(video).All(pair => Vector2.Distance(pair.First, pair.Second) < 1.5f),
            $"Minto P2 dives: the hypernovas fall at {string.Join(" ", novas.Select(at => at.ToString("F1")))}, not where they do in the video.");
        var markB = GuideWaymarks.Single(mark => mark.Slot == WaymarkSlot.B).Offset;
        Check(Vector2.Distance(Flat(markB), novas[0]) < 0.5f, $"Minto P2 dives: the first diver stands off mark B, which is at {Flat(markB):F1}.");
    }

    private static SimCharacter FirstDiver(SimWorld world)
        => Roles.Select(role => world.Party.Get(role)!).MinBy(member => Vector2.Distance(Flat(member.Position), UcobP2Layout.MarkerB))!;

    // As in the group's own logs: until 0.3s before the dragons start their cast, the line follows its target.
    private static void CheckDiveLine()
    {
        var spot = new Vector2(14f, -2f);
        var run = Play(new UcobP2Scenario("", UcobP2Scenario.Dives), 19f, 60f, (int)UcobStrat.Minto, null,
            (144f - UcobP2Scenario.Dives, world => FirstDiver(world).MoveTo(UcobStage.Flat3(spot))));
        var dives = run.World.Casts.Where(IsDive).ToList();
        Check(dives.Count == 2 && dives.All(c => MathF.Abs(c.Rotation - UcobStage.Facing(Flat(c.SourcePosition), spot)) < 0.01f),
            $"P2: the first dive goes from {string.Join(" and ", dives.Select(c => $"{Flat(c.SourcePosition):F1} at {c.Rotation:F2}"))}, not to where its target last stood, {spot}.");
    }

    // Leaving 0.35s after the line is fixed is still soon enough to be out of the first hypernova before it burns.
    private static void CheckLateStart()
    {
        SimCharacter? diver = null;
        Play(new UcobP2Scenario("", UcobP2Scenario.Dives), 30f, 60f, (int)UcobStrat.Minto, "Minto P2 dives, first diver late",
            (145.72f - UcobP2Scenario.Dives, world => (diver = FirstDiver(world)).MoveTo(diver.Position)),
            (145.95f - UcobP2Scenario.Dives, _ => diver!.MoveTo(Vector3.Zero)));
    }

    // The second diver has to wait there until the line of their own dive is fixed, while the first dive lands. Their own
    // must then miss the party in the middle.
    private static void CheckSecondBait()
    {
        for (var i = 0; i < 200; i++)
        {
            var state = new UcobP2State(new UcobOverrides(), UcobP2Scenario.Dives);
            var bait = UcobP2Layout.SecondBait(state);
            foreach (var (spot, _) in state.Dragons.Take(2))
                Check(!InDive(bait, spot, UcobP2Layout.MarkerB, UcobP2Rules.LaneHalfWidth), $"Minto P2 dives: the second bait stands in the first dive with a dragon at spot {spot}.");
            Check(!InDive(Vector2.Zero, state.Dragons[2].Spot, bait, UcobP2Rules.LaneHalfWidth + 1f),
                $"Minto P2 dives: the second dive from spot {state.Dragons[2].Spot} hits the party in the middle.");
        }

        static bool InDive(Vector2 at, int spot, Vector2 onto, float halfWidth)
        {
            var from = UcobP2Rules.DragonSpot(spot);
            return UcobRules.LaneCovers(at, from, Vector2.Normalize(onto - from), UcobP2Rules.LaneLength, halfWidth);
        }
    }

    private static bool IsDive(RecordedCast cast) => cast.ActionId is >= ActionId.Cauterize and < ActionId.Cauterize + 5;

    // Three more things the group's own logs settle: how long the tank's debuff lasts, that each dragon is gone 6.9s after its
    // cast, and that a white circle may come for anyone.
    private static void CheckTimes()
    {
        (float, Action<SimWorld>) Debuff(float at, bool there) => (at - UcobP2Scenario.Dives, world =>
            Check(world.Party.Get(PartyRole.MainTank)!.HasStatus(StatusId.PiercingResistanceDown) == there, $"P2: the piercing debuff of 133.4 is {(there ? "gone already" : "still there")} at {at}."));
        (float, Action<SimWorld>) Dragons(float at, int left) => (at - UcobP2Scenario.Dives, world =>
        {
            var here = world.Enemies.Count(e => UcobP2Dragons.BaseIds.Contains(e.BNpcBaseId) && !e.Despawned);
            Check(here == left, $"P2: {here} dragons are left at {at}, not {left}.");
        });
        Play(new UcobP2Scenario("", UcobP2Scenario.Dives), 60f, 60f, (int)UcobStrat.Minto, "Minto P2 dives, times",
            Debuff(178f, true), Debuff(178.8f, false), Dragons(152.6f, 5), Dragons(153f, 3), Dragons(156.6f, 3), Dragons(157f, 2), Dragons(160.4f, 2), Dragons(160.8f, 0));

        var baits = Enumerable.Range(0, 50).SelectMany(_ => new UcobP2State(new UcobOverrides()).WhiteBaits).Distinct().Order();
        Check(baits.SequenceEqual(Roles), $"P2: the white circles only ever come for {string.Join(", ", baits)}.");
    }

    private static void CheckAgainstTheLogs() => CheckTimeline(new UcobP2Scenario("", 0f), 0f, 225f, "P2",
        ([ActionId.HeavensfallHit], [7.45f]),
        ([ActionId.ThermalBurst], [11.43f, 15.58f]),
        ([ActionId.BahamutsClaw], [21.12f, 21.93f, 22.73f, 23.54f, 24.34f, 57.65f, 58.45f, 59.26f, 60.06f, 60.86f,
            93.96f, 94.77f, 95.57f, 96.38f, 97.18f, 160.5f, 161.31f, 162.14f, 162.94f, 163.74f]),
        ([ActionId.BahamutsFavor], [27.2f]),
        ([ActionId.ChainLightning], [37.22f, 62.35f, 81.5f, 108.63f]),
        ([ActionId.ChainLightningHit], [43.3f, 68.44f, 87.57f, 114.73f]),
        // Her streams and dive before the fight, then every line's two moves.
        ([ActionId.MeteorStream, ActionId.DalamudDive, ActionId.LunarDynamo, ActionId.IronChariot, ActionId.ThermionicBeam, ActionId.RavenDive],
            [13.03f, 16.2f, 19.02f, 43.43f, 46.51f, 71.74f, 74.82f, 105.18f, 108.25f, 153.24f, 155.4f, 177.63f, 180.71f, 188.94f, 192.01f]),
        ([ActionId.Iceball], [40.21f, 42.27f, 44.33f, 46.38f, 55.51f, 57.56f, 59.62f, 61.67f, 81.8f, 83.86f, 85.91f, 87.97f,
            103.11f, 105.16f, 107.21f, 109.27f, 117.4f, 118.52f, 119.63f, 120.75f, 121.87f, 122.98f, 124.1f, 125.21f]),
        ([ActionId.DragonFireball], [49.25f, 64.41f, 90.57f, 111.72f]),
        ([ActionId.Deathstorm], [47.23f, 76.37f, 112.5f]),
        ([ActionId.WingsOfSalvation], [47.23f, 51.38f, 75.57f, 79.73f, 83.88f, 112.06f, 116.21f, 120.36f]),
        ([ActionId.Ravensbeak], [129.38f, 196.16f]),
        ([LockonId.Cauterize], [138.53f, 142.54f, 146.56f]),
        ([ActionId.Hypernova], [143.74f, 145.31f, 147.01f, 148.57f]),
        ([ActionId.Cauterize, ActionId.Cauterize + 1, ActionId.Cauterize + 2, ActionId.Cauterize + 3, ActionId.Cauterize + 4], [145.86f, 149.88f, 153.72f]),
        // When the phase ends is up to the party; from there on it keeps time.
        ([ActionId.SeventhUmbralEra, ActionId.CalamitousFlame, ActionId.CalamitousBlaze], [208.8f, 211.8f, 212.87f, 213.94f, 216.8f]));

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
