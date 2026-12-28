using System.Collections.Generic;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.SimObjects;
using AnoMech.Scenarios.Ucob.P1;
using Layout = AnoMech.Scenarios.Ucob.P4.UcobP4Layout;

namespace AnoMech.Scenarios.Ucob.P4;

// Twintania and Nael together, twice round, in seconds from the moment they can be hit. A scenario joins at
// `from` and plays to the end of the phase.
public sealed class UcobP4Scenario(string name, float from) : IScenario
{
    public const float SecondRound = 63f;

    private const float FirstTankSwap = 60.4f;

    public string Name => name;
    public IPhase Phase => UcobZone.P4;
    public IReadOnlyList<IScenarioAi> AiStrats => UcobStrats.Menu(strat => new UcobP4Ai(strat, from));

    public void DrawSettings()
    {
        UcobP1SettingsWindow.Shared.Draw();
        UcobSettingsWindow.Shared.Draw();
    }

    private UcobP4State? state;
    private UcobP1Fight? twintania;
    private UcobNael? nael;

    public void Run(SimWorld world, int? selectedAi)
    {
        var p4 = state = new UcobP4State(
            MultiplayerOverrides.Resolve(UcobP1SettingsWindow.Shared.Overrides),
            MultiplayerOverrides.Resolve(UcobSettingsWindow.Shared.Overrides),
            tanksSwapped: from > FirstTankSwap, UcobStrats.Chosen(selectedAi));
        var twin = twintania = new UcobP1Fight(world, p4.Twintania);
        var darnus = nael = new UcobNael(new UcobStage(world), () => p4.NaelsTank);
        var clock = new UcobClock(world, from);
        ScenarioAiRunner.Run(AiStrats, selectedAi, p4, world);

        world.Events.Add(0f, () => Join(twin, darnus, p4));

        clock.At(8f, twin.Plummet);
        clock.At(8f, darnus.Claw);
        clock.At(8.8f, darnus.Claw);
        clock.At(9.8f, darnus.Claw);
        clock.At(10.6f, darnus.Claw);
        clock.At(11.2f, darnus.Claw);

        clock.At(11.1f, twin.ShootFar);
        clock.At(12.3f, twin.ShootFar);
        clock.At(13.5f, twin.ShootFar);
        clock.At(14.7f, twin.ShootFar);
        clock.At(15.9f, twin.ShootFar);

        clock.At(17.1f, () => twin.CastGenerate(p4.Twintania.FirstOrbs));
        clock.At(22.2f, twin.CastTwister);
        clock.At(24.2f, twin.MarkTwisterSpots);
        clock.At(24.5f, twin.SpawnTwisters);
        clock.At(30.2f, twin.ClearTwisters);

        clock.At(26.9f, () => darnus.Say(p4.Quotes[0]));
        clock.At(32f, () => darnus.Do(p4.Quotes[0].Moves[0], p4.Targets[0]));
        clock.At(35f, () => darnus.Do(p4.Quotes[0].Moves[1], p4.Targets[1]));
        clock.At(38.2f, () => darnus.Do(p4.Quotes[0].Moves[2], p4.Targets[2]));
        clock.At(38.4f, darnus.ChaseTank);
        clock.At(39.3f, twin.CastTwister);
        clock.At(41.3f, twin.MarkTwisterSpots);
        clock.At(41.6f, twin.SpawnTwisters);
        clock.At(47.3f, twin.ClearTwisters);

        clock.At(47.3f, darnus.CastMegaflare);
        clock.At(56.4f, twin.CastDeathSentence);
        clock.At(56.4f, darnus.CastRavensbeak);
        clock.At(60.4f, twin.ResolveDeathSentence);
        clock.At(60.4f, darnus.ChaseTank);

        clock.At(64.4f, twin.Plummet);
        clock.At(64.4f, darnus.Claw);
        clock.At(65.2f, darnus.Claw);
        clock.At(66.2f, darnus.Claw);
        clock.At(67f, darnus.Claw);
        clock.At(67.6f, darnus.Claw);

        clock.At(73.5f, twin.ShootFar);
        clock.At(74.7f, twin.ShootFar);
        clock.At(75.9f, twin.ShootFar);
        clock.At(77.1f, twin.ShootFar);
        clock.At(78.3f, twin.ShootFar);

        clock.At(79.5f, () => twin.CastGenerate(p4.Twintania.SecondOrbs));
        clock.At(84.7f, twin.CastTwister);
        clock.At(86.7f, twin.MarkTwisterSpots);
        clock.At(87f, twin.SpawnTwisters);
        clock.At(92.7f, twin.ClearTwisters);

        clock.At(89.5f, () => darnus.Say(p4.Quotes[1]));
        clock.At(94.6f, () => darnus.Do(p4.Quotes[1].Moves[0], p4.Targets[3]));
        clock.At(97.6f, () => darnus.Do(p4.Quotes[1].Moves[1], p4.Targets[4]));
        clock.At(100.8f, () => darnus.Do(p4.Quotes[1].Moves[2], p4.Targets[5]));
        clock.At(101f, darnus.ChaseTank);
        clock.At(101.8f, twin.CastTwister);
        clock.At(103.8f, twin.MarkTwisterSpots);
        clock.At(104.1f, twin.SpawnTwisters);
        clock.At(109.8f, twin.ClearTwisters);

        clock.At(112f, twin.CastDeathSentence);
        clock.At(112f, darnus.CastRavensbeak);
        clock.At(116f, twin.ResolveDeathSentence);
        clock.At(116f, darnus.ChaseTank);
        clock.At(123.9f, darnus.CastMegaflare);
    }

    public void Tick(float delta, float elapsed)
    {
        twintania?.Tick(delta);
        if (state != null && nael != null) state.Nael = nael.At;
    }

    private void Join(UcobP1Fight twin, UcobNael darnus, UcobP4State p4)
    {
        var opening = from <= 0f;
        twin.Begin(opening ? Layout.TwintaniaAppears : Layout.TwintaniaHeld(p4),
            role => opening ? Layout.Start(p4, role) : Layout.Hold(p4, role),
            UcobP1Arena.Marker1, UcobP1Arena.Marker2, UcobP1Arena.Marker3);
        darnus.Appear(opening ? Layout.NaelAppears : Layout.NaelHeld(p4), Vector2.Zero);
        darnus.ChaseTank();
    }
}
