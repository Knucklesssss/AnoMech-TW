using AnoMech.Core.Game.Party;
using AnoMech.Scenarios.Ucob;
using AnoMech.Scenarios.Ucob.P1;
using AnoMech.Scenarios.Ucob.P4;
using static UcobSim;

internal static class UcobP4Checks
{
    public static void Run()
    {
        // Each run rolls its own lines; every non-tank takes a turn at baiting. UCOB_REPEATS soaks more of them.
        var repeats = int.TryParse(Environment.GetEnvironmentVariable("UCOB_REPEATS"), out var n) ? n : 1;
        var baiter = UcobP1SettingsWindow.Shared.Overrides.FarBaiter;
        for (var i = 0; i < 5; i++)
            Check(Play(new UcobP4Scenario("", 0f), 60f, 20f, null).Deaths.Length > 0, "P4: an idle party must not live.");
        foreach (var strat in Strats)
        {
            CheckTwisterTimes(new UcobP4Scenario("", 0f), 135f, strat, "P4", UcobConstants.ActionId.Twister, shows: 1.9f);
            for (var i = 0; i < 90 * repeats; i++)
            {
                UcobP1SettingsWindow.Shared.Overrides.FarBaiter = (PartyRole)(2 + i % 6);
                UcobSettingsWindow.Shared.Overrides.Preferred = i % 9 == 8 ? null : (PartyRole)(i % 9);
                var fps = i % 2 == 0 ? 20f : 60f;
                Play(new UcobP4Scenario("", 0f), 135f, fps, (int)strat, $"{strat} P4 {i} baited by {(PartyRole)(2 + i % 6)}");
                Play(new UcobP4Scenario("", UcobP4Scenario.SecondRound), 72f, fps, (int)strat, $"{strat} P4 second round {i}");
            }
        }
        UcobP1SettingsWindow.Shared.Overrides.FarBaiter = baiter;
        Console.WriteLine("UCOB P4 checks passed.");
    }
}
