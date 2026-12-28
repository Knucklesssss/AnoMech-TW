using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Party;
using AnoMech.Helpers;

namespace AnoMech.Scenarios.Ucob.P2;

public enum UcobDragon { Firehorn, Iceclaw, Thunderwing, TailOfDarkness, FangOfLight }

// Everything P2 rolls. The dragons strike four times; the third and fourth rounds are the long ones.
public sealed class UcobP2State
{
    private static readonly PartyRole[] Everyone = Enum.GetValues<PartyRole>();

    // Who stands left (west) of the other when two are marked with lightning. H3 follows the healers or, as D4, comes last.
    private static readonly PartyRole[] WestToEast =
        [PartyRole.MainTank, PartyRole.OffTank, PartyRole.RegenHealer, PartyRole.ShieldHealer, PartyRole.CasterDps,
         PartyRole.MeleeDpsA, PartyRole.MeleeDpsB, PartyRole.PhysRangedDps];
    private static readonly PartyRole[] TuufWestToEast = [.. WestToEast.Except([PartyRole.CasterDps]), PartyRole.CasterDps];

    public UcobStrat Strat { get; }
    public IReadOnlyList<PartyRole> StreamOrder { get; }
    // Three passes over the party, one iceball each.
    public IReadOnlyList<PartyRole> IceOrder { get; }
    public IReadOnlyList<PartyRole> FireTargets { get; }
    public IReadOnlyList<IReadOnlyList<PartyRole>> Lightning { get; }
    // By round (first, third, fourth), shortest Doom first.
    public IReadOnlyList<IReadOnlyList<PartyRole>> Dooms { get; }
    // Two circles in the first round, three in the third and three in the fourth.
    public IReadOnlyList<PartyRole> WhiteBaits { get; }
    public IReadOnlyList<UcobQuote> Quotes { get; }
    public IReadOnlyList<IReadOnlyList<PartyRole>> QuoteTargets { get; }
    // Compass spot (0 north, clockwise) and dragon, in the order they dive.
    public IReadOnlyList<(int Spot, UcobDragon Dragon)> Dragons { get; }
    public IReadOnlyList<PartyRole> Divers { get; }

    public PartyRole CurrentTank { get; set; }
    // Where Nael stands and where each white circle was dropped, kept by the fight for the bots.
    public Vector2 Nael { get; set; }
    public Vector2[] Whites { get; } = new Vector2[8];

    // Draw order is fixed so every machine in a multiplayer run rolls the same fight.
    public UcobP2State(UcobOverrides overrides, float from = 0f, UcobStrat strat = UcobStrat.Minto)
    {
        Strat = strat;
        var westToEast = strat == UcobStrat.Tuuf ? TuufWestToEast : WestToEast;
        // tuuf's off tank takes the lunar dive and the claws after it.
        CurrentTank = from is > UcobP2Rules.FirstTankSwap and < UcobP2Rules.SecondTankSwap ||
            strat == UcobStrat.Tuuf && from < UcobP2Rules.MainTankTakesNael ? PartyRole.OffTank : PartyRole.MainTank;
        StreamOrder = Everyone.Shuffle().ToArray();
        IceOrder = [.. Everyone.Shuffle(), .. Everyone.Shuffle(), .. Everyone.Shuffle()];
        var fires = Enumerable.Range(0, 4).Select(_ => overrides.Draw(Everyone, 1)[0]).ToArray();
        // The third fire is shared by everyone but the second's target, so it never follows them.
        if (fires[2] == fires[1]) fires[2] = Everyone.Shuffle().First(role => role != fires[1]);
        FireTargets = fires;
        Lightning = OnceEach(overrides, from, (38.2f, 2), (63.1f, 2), (81.8f, 2), (108.9f, 2))
            .Select(pair => pair.OrderBy(role => Array.IndexOf(westToEast, role)).ToArray()).ToArray();
        Dooms = OnceEach(overrides, from, (47.9f, 2), (76.9f, 3), (112.7f, 3));
        // UNVERIFIED: that the circles pass over Nael's tank.
        WhiteBaits = Enumerable.Range(0, 8).Select(_ => Everyone.Except([PartyRole.MainTank]).Shuffle().First()).ToArray();
        UcobQuote[][] random = [UcobQuote.DynamoFirst, UcobQuote.BeamFirst, UcobQuote.DiveFirst];
        var fifth = SimRandom.Current.Next(3);
        var sixth = (fifth + 1 + SimRandom.Current.Next(2)) % 3;
        Quotes = random.Append(UcobQuote.StarsFirst).Append(random[fifth]).Append(random[sixth])
            .Select(pair => pair[SimRandom.Current.Next(pair.Length)]).ToArray();
        QuoteTargets = Quotes.Select(_ => Everyone.Shuffle().ToArray()).ToArray();
        Dragons = Enumerable.Range(0, 8).Shuffle().Take(5).Order().Zip(Enum.GetValues<UcobDragon>().Shuffle()).ToArray();
        Divers = overrides.Draw(Everyone.Except([PartyRole.OffTank]), 3);
        // UNVERIFIED: that the beam passes over the last diver, who may still be out by the wall.
        QuoteTargets = QuoteTargets.Select((order, quote) => quote == 3 ? order.OrderBy(role => role == Divers[2]).ToArray() : order).ToArray();
    }

    // Lightning and Doom each come for all eight players once over the phase. Joining part-way through, a
    // player picked in the settings gets a turn that is still to come.
    private static PartyRole[][] OnceEach(UcobOverrides overrides, float from, params (float At, int Count)[] rounds)
    {
        var order = Everyone.Shuffle().ToArray();
        var gone = rounds.Where(round => round.At < from).Sum(round => round.Count);
        var swap = gone < order.Length ? SimRandom.Current.Next(gone, order.Length) : 0;
        if (overrides.Preferred is { } picked && Array.IndexOf(order, picked) is var at && at < gone)
            (order[at], order[swap]) = (order[swap], order[at]);
        var dealt = 0;
        return rounds.Select(round => order[dealt..(dealt += round.Count)]).ToArray();
    }
}
