using AnoMech.Core.Game.Party;

namespace AnoMech.Scenarios.Ucob.P1;

public sealed class UcobP1StateOverrides
{
    // Null leaves it to the strategy: H2 for minto, D3 for tuuf.
    public PartyRole? FarBaiter { get; set; }
    public PartyRole? FireballTarget { get; set; }
    // Takes an orb in both rounds; where two are marked, the other is still drawn.
    public PartyRole? OrbTarget { get; set; }
    public PartyRole? HellTarget { get; set; }
}
