using System;
using System.Collections.Generic;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.SimObjects;

namespace AnoMech.Scenarios.Ucob.P3;

// One trio of P3, from Bahamut calling it to his last attack before the next. The timelines count from the
// end of that cast.
public abstract class UcobTrioScenario<TState>(string name, uint action, Func<string, IScenarioAi<TState>> ai) : IScenario
    where TState : UcobTrioState
{
    public const float From = -6f;

    private UcobTrio? fight;

    public string Name => name;
    public IPhase Phase => UcobZone.P3;
    public IReadOnlyList<IScenarioAi> AiStrats => UcobStrats.Menu(ai);
    public void DrawSettings() => UcobSettingsWindow.Shared.Draw();

    protected abstract TState Roll(UcobOverrides overrides, UcobStrat strat);

    protected abstract void Timeline(UcobClock clock, UcobTrio trio, TState state, bool bots);

    public void Run(SimWorld world, int? selectedAi)
    {
        var state = Roll(MultiplayerOverrides.Resolve(UcobSettingsWindow.Shared.Overrides), UcobStrats.Chosen(selectedAi));
        var trio = fight = new UcobTrio(world, state);
        var clock = new UcobClock(world, From);
        ScenarioAiRunner.Run(AiStrats, selectedAi, state, world);

        clock.At(-6f, trio.Begin);
        clock.At(-4f, () => trio.CastTrio(action));
        clock.At(2.1f, trio.Vanish);
        Timeline(clock, trio, state, bots: selectedAi != null);
    }

    public void Tick(float delta, float elapsed) => fight?.Tick(delta);
}
