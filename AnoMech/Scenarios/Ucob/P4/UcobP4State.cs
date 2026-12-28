using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Party;
using AnoMech.Helpers;
using AnoMech.Scenarios.Ucob.P1;

namespace AnoMech.Scenarios.Ucob.P4;

// Draw order is fixed so every machine in a multiplayer run rolls the same fight.
public sealed class UcobP4State
{
    private static readonly PartyRole[] Everyone = Enum.GetValues<PartyRole>();

    // Twintania is P1's, and all three DPS take an orb.
    public UcobP1State Twintania { get; }
    public bool Tuuf => Twintania.Strat == UcobStrat.Tuuf;
    // One for each round. The second opens with whichever of chariot and dynamo the first did not.
    public IReadOnlyList<UcobQuote> Quotes { get; }
    // Whom her single-target moves go for, move by move.
    public IReadOnlyList<IReadOnlyList<PartyRole>> Targets { get; }

    public PartyRole TwintaniasTank => Twintania.CurrentTank;
    public PartyRole NaelsTank => TwintaniasTank == PartyRole.MainTank ? PartyRole.OffTank : PartyRole.MainTank;

    // Kept by the fight for the bots.
    public Vector2 Nael { get; set; }

    // Twintania starts on minto's off tank and on tuuf's main tank.
    public UcobP4State(UcobP1StateOverrides twintania, UcobOverrides overrides, bool tanksSwapped, UcobStrat strat = UcobStrat.Minto)
    {
        Twintania = new UcobP1State(twintania, orbs: 3, tanksSwapped == (strat == UcobStrat.Minto) ? PartyRole.MainTank : PartyRole.OffTank, strat);
        var first = UcobQuote.Triples[SimRandom.Current.Next(UcobQuote.Triples.Length)];
        Quotes = [first, UcobQuote.Triples.Where(quote => quote.Moves[0] != first.Moves[0]).Shuffle().First()];
        Targets = Enumerable.Range(0, 6).Select(_ => overrides.Draw(Everyone, 1).Union(Everyone.Shuffle()).ToArray()).ToArray();
    }
}
