using System.Collections.Generic;
using System.Linq;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Party;
using AnoMech.Helpers;

namespace AnoMech.Scenarios.Ucob.P1;

public sealed class UcobP1State
{
    public const PartyRole DefaultFarBaiter = PartyRole.ShieldHealer;

    private static readonly PartyRole[] NonTanks =
        [PartyRole.RegenHealer, PartyRole.ShieldHealer, PartyRole.MeleeDpsA, PartyRole.MeleeDpsB, PartyRole.PhysRangedDps, PartyRole.CasterDps];

    // CasterDps is H3 in this fight, so it never takes an orb.
    private static readonly PartyRole[] Dps = [PartyRole.MeleeDpsA, PartyRole.MeleeDpsB, PartyRole.PhysRangedDps];

    public PartyRole FarBaiter { get; }
    public PartyRole FireballTarget { get; }
    public IReadOnlyList<int> TwisterOrder { get; }
    public IReadOnlyList<PartyRole> FirstOrbs { get; }
    public IReadOnlyList<PartyRole> SecondOrbs { get; }
    // Whoever the unbaited Liquid Hell follows; BossMod also takes it to skip the orb targets.
    public PartyRole HellTarget { get; }

    // Whoever holds the boss; swapped when Death Sentence lands.
    public PartyRole CurrentTank { get; set; }

    // Draw order is fixed so every machine in a multiplayer run rolls the same fight.
    public UcobP1State(UcobP1StateOverrides overrides, int orbs = 0, PartyRole tank = PartyRole.MainTank)
    {
        CurrentTank = tank;
        FarBaiter = overrides.FarBaiter is { } b && !b.IsTank() ? b : DefaultFarBaiter;
        var fireball = NonTanks[SimRandom.Current.Next(NonTanks.Length)];
        FireballTarget = overrides.FireballTarget is { } f && !f.IsTank() ? f : fireball;
        TwisterOrder = Enumerable.Range(0, 8).Shuffle().ToArray();
        FirstOrbs = DrawOrbs(overrides, orbs);
        SecondOrbs = DrawOrbs(overrides, orbs);
        var hell = NonTanks.Append(PartyRole.OffTank).Shuffle().Except(FirstOrbs).ToArray();
        HellTarget = overrides.HellTarget is { } h && hell.Contains(h) ? h : hell[0];
    }

    private static PartyRole[] DrawOrbs(UcobP1StateOverrides overrides, int count)
        => Dps.Shuffle()
            .OrderByDescending(role => role == overrides.OrbTarget)
            .ThenBy(role => role == overrides.HellTarget)
            .Take(count).ToArray();
}
