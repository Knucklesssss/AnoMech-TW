using System;
using System.Collections.Generic;
using System.Linq;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Party;
using AnoMech.Helpers;

namespace AnoMech.Scenarios.Tea.P2;

public sealed class TeaP2State
{
    private static readonly PartyRole[] Dps = [PartyRole.MeleeDpsA, PartyRole.MeleeDpsB, PartyRole.PhysRangedDps, PartyRole.CasterDps];
    private static readonly PartyRole[] Supports = [PartyRole.MainTank, PartyRole.OffTank, PartyRole.RegenHealer, PartyRole.ShieldHealer];
    private static readonly PartyRole[] Healers = [PartyRole.RegenHealer, PartyRole.ShieldHealer];

    public bool NisiOnDps { get; }
    public IReadOnlyDictionary<PartyRole, NisiColor> InitialNisi { get; }
    public PartyRole WaterHealer { get; }
    public PartyRole LightningDps { get; }
    public int ChakramSpot { get; }
    public PartyRole ChakramTarget { get; }

    // Draw order is fixed so every machine in a multiplayer run rolls the same layout.
    public TeaP2State(TeaP2StateOverrides overrides)
    {
        var rng = SimRandom.Current;
        var nisiOnDps = rng.Next(2) == 0;
        NisiOnDps = overrides.NisiOnDps ?? nisiOnDps;
        var colors = Enum.GetValues<NisiColor>().Shuffle().ToArray();
        var holders = NisiOnDps ? Dps : Supports;
        InitialNisi = holders.Select((role, i) => (role, colors[i])).ToDictionary(p => p.role, p => p.Item2);
        var water = Healers[rng.Next(Healers.Length)];
        WaterHealer = overrides.WaterHealer is { } w && Healers.Contains(w) ? w : water;
        var lightning = Dps[rng.Next(Dps.Length)];
        LightningDps = overrides.LightningDps is { } l && Dps.Contains(l) ? l : lightning;
        var spot = rng.Next(8);
        ChakramSpot = overrides.ChakramSpot is { } s and >= 0 and <= 7 ? s : spot;
        ChakramTarget = (PartyRole)rng.Next(8);
    }
}
