using System.Collections.Generic;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.SimObjects;
using Arena = AnoMech.Scenarios.Ucob.P1.UcobP1Arena;
using Before = AnoMech.Scenarios.Ucob.P1.UcobP1SecondLayout;

namespace AnoMech.Scenarios.Ucob.P1;

public sealed class UcobP1ThirdScenario : IScenario
{
    public string Name => "第二個拘束器後（44%～0%）";
    public IPhase Phase => UcobZone.P1;
    public IReadOnlyList<IScenarioAi> AiStrats => UcobStrats.Menu(name => new UcobP1ThirdAi(name));
    public void DrawSettings() => UcobP1SettingsWindow.Shared.Draw(fireball: true, orbs: true, hell: true);

    private UcobP1Fight? fight;

    public void Run(SimWorld world, int? selectedAi)
    {
        var state = new UcobP1State(MultiplayerOverrides.Resolve(UcobP1SettingsWindow.Shared.Overrides), orbs: 2,
            strat: UcobStrats.Chosen(selectedAi));
        var p1 = fight = new UcobP1Fight(world, state);
        ScenarioAiRunner.Run(AiStrats, selectedAi, state, world);

        // The second neurolink has just dropped on marker 2, and the MT pulls the boss off it.
        world.Events.Add(0f, () => p1.Begin(Arena.Marker2,
            role => role == state.FarBaiter ? Arena.Edge(Before.SecondTo) : Before.Home(state, role),
            Arena.Marker1, Arena.Marker2));

        world.Events.Add(8.4f, p1.ShootFar);
        world.Events.Add(9.6f, p1.ShootFar);
        world.Events.Add(10.8f, p1.ShootFar);
        world.Events.Add(12f, p1.ShootFar);
        world.Events.Add(13.2f, p1.ShootFar);

        world.Events.Add(14.2f, () => p1.CastGenerate(state.FirstOrbs));

        // Not bait: these follow one player, wherever anyone stands.
        world.Events.Add(20.2f, p1.MarkFireball);
        world.Events.Add(20.4f, p1.ShootHellTarget);
        world.Events.Add(21.6f, p1.ShootHellTarget);
        world.Events.Add(22.8f, p1.ShootHellTarget);
        world.Events.Add(24f, p1.ShootHellTarget);
        world.Events.Add(25.2f, p1.ShootHellTarget);
        world.Events.Add(27.4f, p1.ResolveFireball);

        world.Events.Add(32.4f, p1.CastDeathSentence);
        world.Events.Add(36.4f, p1.ResolveDeathSentence);
        world.Events.Add(39.4f, p1.Plummet);

        // The orbs are already flying when the twisters drop.
        world.Events.Add(43.4f, () => p1.CastGenerate(state.SecondOrbs));
        world.Events.Add(47.4f, p1.CastTwister);
        world.Events.Add(49.4f, p1.MarkTwisterSpots);
        world.Events.Add(49.7f, p1.SpawnTwisters);
        world.Events.Add(54.4f, p1.Plummet);
        world.Events.Add(55.7f, p1.ClearTwisters);
    }

    public void Tick(float delta, float elapsed) => fight?.Tick(delta);
}
