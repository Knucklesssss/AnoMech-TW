using AnoMech.Core.Game.Party;

namespace AnoMech.Scenarios.Tea.P2;

public sealed class TeaP2MissileStateOverrides
{
    public bool? HoldersAreDps { get; set; }
    public PartyRole? WaterDps { get; set; }
    public PartyRole? LightningHealer { get; set; }
    // 0..5 = D1D2, D1D3, D1D4, D2D3, D2D4, D3D4.
    public int? EnumerationPair { get; set; }
    public PartyRole? IceTank { get; set; }
}
