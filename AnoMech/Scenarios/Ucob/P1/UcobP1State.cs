using System.Collections.Generic;
using System.Linq;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Party;
using AnoMech.Helpers;

namespace AnoMech.Scenarios.Ucob.P1;

public sealed class UcobP1State
{
    private static readonly PartyRole[] NonTanks =
        [PartyRole.RegenHealer, PartyRole.ShieldHealer, PartyRole.MeleeDpsA, PartyRole.MeleeDpsB, PartyRole.PhysRangedDps, PartyRole.CasterDps];

    // CasterDps is H3 in this fight, so it never takes an orb.
    private static readonly PartyRole[] Dps = [PartyRole.MeleeDpsA, PartyRole.MeleeDpsB, PartyRole.PhysRangedDps];

    public UcobStrat Strat { get; }
    public PartyRole FarBaiter { get; }
    public PartyRole FireballTarget { get; }
    public IReadOnlyList<int> TwisterOrder { get; }
    public IReadOnlyList<PartyRole> FirstOrbs { get; }
    public IReadOnlyList<PartyRole> SecondOrbs { get; }
    // Whoever the unbaited Liquid Hell follows, orb or fireball or not.
    public PartyRole HellTarget { get; }
    // One draw of the party for each of the ten baited shots a part can hold.
    public IReadOnlyList<IReadOnlyList<int>> FarHellOrders { get; }

    // Whoever holds the boss; swapped when Death Sentence lands.
    public PartyRole CurrentTank { get; set; }

    // Draw order is fixed so every machine in a multiplayer run rolls the same fight.
    public UcobP1State(UcobP1StateOverrides overrides, int orbs = 0, PartyRole tank = PartyRole.MainTank, UcobStrat strat = UcobStrat.Minto)
    {
        CurrentTank = tank;
        Strat = strat;
        FarBaiter = overrides.FarBaiter is { } b && !b.IsTank() ? b : UsualBaiter;
        var fireball = NonTanks[SimRandom.Current.Next(NonTanks.Length)];
        FireballTarget = overrides.FireballTarget is { } f && !f.IsTank() ? f : fireball;
        TwisterOrder = Enumerable.Range(0, 8).Shuffle().ToArray();
        FirstOrbs = DrawOrbs(overrides, orbs);
        SecondOrbs = DrawOrbs(overrides, orbs);
        var hell = NonTanks.Append(PartyRole.OffTank).Shuffle().First();
        HellTarget = overrides.HellTarget is { } h && h != PartyRole.MainTank ? h : hell;
        FarHellOrders = Enumerable.Range(0, 10).Select(_ => Enumerable.Range(0, 8).Shuffle().ToArray()).ToArray();
    }

    private PartyRole UsualBaiter => Strat == UcobStrat.Tuuf ? PartyRole.PhysRangedDps : PartyRole.ShieldHealer;

    // Whose place in the party this player takes: the usual baiter fills in for whoever baits instead.
    public PartyRole PlaceOf(PartyRole role) => role == UsualBaiter ? FarBaiter : role;

    private static PartyRole[] DrawOrbs(UcobP1StateOverrides overrides, int count)
        => Dps.Shuffle()
            .OrderByDescending(role => role == overrides.OrbTarget)
            .Take(count).ToArray();
}
