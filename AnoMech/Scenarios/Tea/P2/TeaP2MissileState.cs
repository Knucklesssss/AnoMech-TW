using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Party;
using AnoMech.Helpers;

namespace AnoMech.Scenarios.Tea.P2;

public sealed class TeaP2MissileState
{
    private static readonly PartyRole[] Dps = [PartyRole.MeleeDpsA, PartyRole.MeleeDpsB, PartyRole.PhysRangedDps, PartyRole.CasterDps];
    private static readonly PartyRole[] Supports = [PartyRole.MainTank, PartyRole.OffTank, PartyRole.RegenHealer, PartyRole.ShieldHealer];
    private static readonly PartyRole[] Healers = [PartyRole.RegenHealer, PartyRole.ShieldHealer];
    private static readonly PartyRole[] WaterTakers = [PartyRole.MeleeDpsA, PartyRole.PhysRangedDps, PartyRole.CasterDps];
    private static readonly PartyRole[] Tanks = [PartyRole.MainTank, PartyRole.OffTank];

    public static readonly (PartyRole First, PartyRole Second)[] EnumerationPairs =
    [
        (PartyRole.MeleeDpsA, PartyRole.MeleeDpsB), (PartyRole.MeleeDpsA, PartyRole.PhysRangedDps), (PartyRole.MeleeDpsA, PartyRole.CasterDps),
        (PartyRole.MeleeDpsB, PartyRole.PhysRangedDps), (PartyRole.MeleeDpsB, PartyRole.CasterDps), (PartyRole.PhysRangedDps, PartyRole.CasterDps),
    ];

    public bool HoldersAreDps { get; }
    public IReadOnlyDictionary<PartyRole, NisiColor> StartNisi { get; }
    public PartyRole WaterDps { get; }
    public PartyRole LightningHealer { get; }
    public PartyRole WaterResistHealer => LightningHealer == PartyRole.RegenHealer ? PartyRole.ShieldHealer : PartyRole.RegenHealer;
    public PartyRole LightningResistDps { get; }
    public (PartyRole First, PartyRole Second) Enumeration { get; }
    public bool Swapped => TeaP2MissileRules.EnumerationSwaps(Enumeration.First, Enumeration.Second);
    public PartyRole IceTank { get; }
    public IReadOnlyDictionary<PartyRole, NisiColor> Judgments { get; }

    // Where the minefield actually landed; the scenario fills it in when the baits are placed.
    public (Vector2 A, Vector2 B)? Mines { get; set; }

    // Draw order is fixed so every machine in a multiplayer run rolls the same layout.
    public TeaP2MissileState(TeaP2MissileStateOverrides overrides)
    {
        var rng = SimRandom.Current;
        var holdersAreDps = rng.Next(2) == 0;
        HoldersAreDps = overrides.HoldersAreDps ?? holdersAreDps;
        var colors = Enum.GetValues<NisiColor>().Shuffle().ToArray();
        StartNisi = (HoldersAreDps ? Dps : Supports).Select((role, i) => (role, colors[i])).ToDictionary(p => p.role, p => p.Item2);
        var water = WaterTakers[rng.Next(WaterTakers.Length)];
        WaterDps = overrides.WaterDps is { } w && WaterTakers.Contains(w) ? w : water;
        var lightning = Healers[rng.Next(Healers.Length)];
        LightningHealer = overrides.LightningHealer is { } l && Healers.Contains(l) ? l : lightning;
        var others = Dps.Where(d => d != WaterDps).ToArray();
        LightningResistDps = others[rng.Next(others.Length)];
        var pair = rng.Next(EnumerationPairs.Length);
        Enumeration = EnumerationPairs[overrides.EnumerationPair is { } p and >= 0 and < 6 ? p : pair];
        var ice = Tanks[rng.Next(Tanks.Length)];
        IceTank = overrides.IceTank is { } t && Tanks.Contains(t) ? t : ice;
        var judgments = Enum.GetValues<NisiColor>().SelectMany(c => new[] { c, c }).Shuffle().ToArray();
        Judgments = Enum.GetValues<PartyRole>().Select((role, i) => (role, judgments[i])).ToDictionary(p => p.role, p => p.Item2);
    }
}
