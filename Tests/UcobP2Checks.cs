using System.Numerics;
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
                PlayFrom(UcobP2Scenario.Dives, 80f, "dives");
                PlayFrom(UcobP2Scenario.SeventhUmbral, 25f, "seventh umbral");

                void PlayFrom(float from, float seconds, string part)
                    => Play(new UcobP2Scenario("", from), seconds, fps, (int)strat, $"{strat} P2 {part} {i}");
            }
        Console.WriteLine("UCOB P2 checks passed.");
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
