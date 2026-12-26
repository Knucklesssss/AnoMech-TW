using AnoMech.Core.Game.Party;

namespace AnoMech.Scenarios.Ucob.P1;

public sealed class UcobP1StateOverrides
{
    public PartyRole? FarBaiter { get; set; } = UcobP1State.DefaultFarBaiter;
    public PartyRole? FireballTarget { get; set; }
    // Takes an orb in both rounds; where two are marked, the other is still drawn.
    public PartyRole? OrbTarget { get; set; }
    public PartyRole? HellTarget { get; set; }
}
