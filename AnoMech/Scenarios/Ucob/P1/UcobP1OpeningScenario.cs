using System.Collections.Generic;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.SimObjects;
using Layout = AnoMech.Scenarios.Ucob.P1.UcobP1OpeningLayout;

namespace AnoMech.Scenarios.Ucob.P1;

public sealed class UcobP1OpeningScenario : IScenario
{
    public string Name => "開場（100%～74%）";
    public IPhase Phase => UcobZone.P1;
    public IReadOnlyList<IScenarioAi> AiStrats => UcobStrats.Menu(name => new UcobP1OpeningAi(name));
    public void DrawSettings() => UcobP1SettingsWindow.Shared.Draw(fireball: true);

    private UcobP1Fight? fight;

    public void Run(SimWorld world, int? selectedAi)
    {
        var state = new UcobP1State(MultiplayerOverrides.Resolve(UcobP1SettingsWindow.Shared.Overrides), strat: UcobStrats.Chosen(selectedAi));
        var p1 = fight = new UcobP1Fight(world, state);
        ScenarioAiRunner.Run(AiStrats, selectedAi, state, world);

        world.Events.Add(0f, () => p1.Begin(Layout.Boss, role => Layout.Home(state, role)));
        world.Events.Add(6.5f, p1.Plummet);
        world.Events.Add(10.5f, p1.MarkFireball);
        world.Events.Add(10.6f, p1.CastTwister);
        world.Events.Add(12.6f, p1.MarkTwisterSpots);
        world.Events.Add(12.9f, p1.SpawnTwisters);
        world.Events.Add(15.8f, p1.ResolveFireball);
        world.Events.Add(18.9f, p1.ClearTwisters);
        world.Events.Add(19.9f, p1.CastDeathSentence);
        world.Events.Add(23.9f, p1.ResolveDeathSentence);
        world.Events.Add(27f, p1.Plummet);
    }

    public void Tick(float delta, float elapsed) => fight?.Tick(delta);
}
