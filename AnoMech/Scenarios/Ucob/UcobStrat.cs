using System;
using System.Collections.Generic;
using AnoMech.Core.Game.Ai;

namespace AnoMech.Scenarios.Ucob;

// In menu order. Minto is the user's six text guides; Tuuf is the Elemental guide, with H3 standing in for its D4.
public enum UcobStrat { Minto, Tuuf }

public static class UcobStrats
{
    public static IReadOnlyList<IScenarioAi> Menu(Func<string, IScenarioAi> ai) => [ai("minto"), ai("tuuf")];

    // Alone there is no strategy to follow; the party then starts where minto's does.
    public static UcobStrat Chosen(int? selectedAi) => selectedAi == (int)UcobStrat.Tuuf ? UcobStrat.Tuuf : UcobStrat.Minto;
}
