using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Party;
using AnoMech.Helpers;

namespace AnoMech.Scenarios.Ucob.P3;

// A trio is laid out as the guide draws it, with its north up, then turned to where the bosses came up.
// Draw order is fixed so every machine in a multiplayer run rolls the same fight.
public abstract class UcobTrioState(UcobStrat strat, float north)
{
    protected static readonly PartyRole[] Tanks = [PartyRole.MainTank, PartyRole.OffTank];
    protected static readonly PartyRole[] Healers = [PartyRole.RegenHealer, PartyRole.ShieldHealer, PartyRole.CasterDps];
    protected static readonly PartyRole[] Dps = [PartyRole.MeleeDpsA, PartyRole.MeleeDpsB, PartyRole.PhysRangedDps];
    protected static readonly PartyRole[] Everyone = System.Enum.GetValues<PartyRole>();

    public UcobStrat Strat { get; } = strat;
    // Degrees clockwise from the map's north.
    public float North { get; } = north;
    public IReadOnlyList<int> TwisterOrder { get; } = Enumerable.Range(0, 8).Shuffle().ToArray();

    // Kept by the fight for the bots.
    public PartyRole?[] WingHolders { get; } = new PartyRole?[2];
    public Vector2 Nael { get; set; }

    public Vector2 OnField(Vector2 drawn) => UcobRules.Turn(drawn, North);

    protected bool Tuuf => Strat == UcobStrat.Tuuf;

    protected static float AnyCompassPoint() => SimRandom.Current.Next(8) * 45f;
}
