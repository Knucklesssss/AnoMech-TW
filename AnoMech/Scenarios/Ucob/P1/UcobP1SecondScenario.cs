using System.Collections.Generic;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.SimObjects;
using Arena = AnoMech.Scenarios.Ucob.P1.UcobP1Arena;

namespace AnoMech.Scenarios.Ucob.P1;

public sealed class UcobP1SecondScenario : IScenario
{
    public string Name => "第一個拘束器後（74%～44%）";
    public IPhase Phase => UcobZone.P1;
    public IReadOnlyList<IScenarioAi> AiStrats => UcobStrats.Menu(name => new UcobP1SecondAi(name));
    public void DrawSettings() => UcobP1SettingsWindow.Shared.Draw(orbs: true);

    private UcobP1Fight? fight;

    public void Run(SimWorld world, int? selectedAi)
    {
        var state = new UcobP1State(MultiplayerOverrides.Resolve(UcobP1SettingsWindow.Shared.Overrides), orbs: 1,
            tank: PartyRole.OffTank, strat: UcobStrats.Chosen(selectedAi));
        var p1 = fight = new UcobP1Fight(world, state);
        ScenarioAiRunner.Run(AiStrats, selectedAi, state, world);

        // The neurolink has just dropped where the opening ended, and the ST pulls the boss off it.
        world.Events.Add(0f, () => p1.Begin(Arena.Marker1, role => UcobP1OpeningLayout.Home(state, role), Arena.Marker1));

        world.Events.Add(8.5f, p1.ShootFar);
        world.Events.Add(9.7f, p1.ShootFar);
        world.Events.Add(10.9f, p1.ShootFar);
        world.Events.Add(12.1f, p1.ShootFar);
        world.Events.Add(13.3f, p1.ShootFar);

        world.Events.Add(14.3f, () => p1.CastGenerate(state.FirstOrbs));

        world.Events.Add(20.6f, p1.ShootFar);
        world.Events.Add(21.8f, p1.ShootFar);
        world.Events.Add(23f, p1.ShootFar);
        world.Events.Add(24.2f, p1.ShootFar);
        world.Events.Add(25.4f, p1.ShootFar);

        world.Events.Add(28.3f, p1.CastDeathSentence);
        world.Events.Add(32.3f, p1.ResolveDeathSentence);

        // The orb is already flying when the twisters drop.
        world.Events.Add(36.3f, () => p1.CastGenerate(state.SecondOrbs));
        world.Events.Add(40.3f, p1.CastTwister);
        world.Events.Add(42.3f, p1.MarkTwisterSpots);
        world.Events.Add(42.6f, p1.SpawnTwisters);
        world.Events.Add(48.3f, p1.Plummet);
        world.Events.Add(48.6f, p1.ClearTwisters);
    }

    public void Tick(float delta, float elapsed) => fight?.Tick(delta);
}
