using AnoMech.Core.Game.Party;

namespace AnoMech.Scenarios.Tea.P2;

public sealed class TeaP2StateOverrides
{
    public bool? NisiOnDps { get; set; }
    public PartyRole? WaterHealer { get; set; }
    public PartyRole? LightningDps { get; set; }
    public int? ChakramSpot { get; set; }
}
