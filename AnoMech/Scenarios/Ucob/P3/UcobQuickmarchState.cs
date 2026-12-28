using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Party;
using AnoMech.Helpers;

namespace AnoMech.Scenarios.Ucob.P3;

// Quickmarch: the three come up side by side and dive across together. Spots are read off the guides (minto's
// P3a images 3 to 24), with the bosses in the north.
public sealed class UcobQuickmarchState : UcobTrioState
{
    private const float SideRadius = 21f;
    private const float SpreadRadius = 12f;

    private static readonly Vector2[] SideSpots =
    [
        new(-0.86f, -0.16f), new(-0.86f, 0.17f), new(-0.77f, -0.52f), new(-0.75f, 0.51f),
        new(0.77f, -0.52f), new(0.86f, -0.16f), new(0.86f, 0.17f), new(0.75f, 0.51f),
    ];

    // Degrees clockwise from south, on the way in from the side.
    private static readonly float[] SpreadDegrees = [107.5f, 72.5f, 142.5f, 37.5f, -142.5f, -107.5f, -72.5f, -37.5f];

    // tuuf's: half the party west, half east, each a tank, a healer, a melee and a ranged from the north down. The
    // ends stand further out than the guide draws them, clear of the outer dives.
    private static readonly Vector2[] TuufSideSpots =
    [
        new(-16.2f, -10.9f), new(16.2f, -10.9f), new(-18.5f, -2.3f), new(18.5f, -2.3f),
        new(-18.5f, 1.1f), new(18.5f, 1.1f), new(-16.2f, 10.9f), new(16.2f, 10.9f),
    ];
    private static readonly Vector2[] TuufSpreadSpots =
    [
        new(-9.9f, -15.8f), new(9.9f, -15.8f), new(-16.5f, -8f), new(16.5f, -8f),
        new(-17f, 6.5f), new(17f, 6.5f), new(-9.5f, 15.8f), new(9.5f, 15.8f),
    ];
    private static readonly Vector2 TuufStack = new(0f, 8.6f);

    public bool NaelIsWest { get; }
    public IReadOnlyList<PartyRole> SpreadTargets { get; }
    public IReadOnlyList<PartyRole> PuddleTargets { get; }
    // A healer and a DPS.
    public IReadOnlyList<PartyRole> WingTargets { get; }

    public static IReadOnlyList<PartyRole> StackTargets => Dps;
    public static IReadOnlyList<PartyRole> ShakerTargets => Healers;

    public UcobQuickmarchState(UcobOverrides overrides, UcobStrat strat = UcobStrat.Minto) : base(strat, AnyCompassPoint())
    {
        NaelIsWest = SimRandom.Current.Next(2) == 0;
        SpreadTargets = [.. overrides.Draw(Healers, 2), .. overrides.Draw(Dps, 2)];
        PuddleTargets = overrides.Draw(Everyone, 4);
        WingTargets = [overrides.Draw(Healers, 1)[0], overrides.Draw(Dps, 1)[0]];
    }

    public Vector2 BossSpot(UcobBoss boss) => OnField(boss switch
    {
        UcobBoss.Bahamut => new Vector2(0f, -UcobTrio.Edge),
        UcobBoss.Nael => new Vector2(NaelIsWest ? -11f : 11f, -19f),
        _ => new Vector2(NaelIsWest ? 11f : -11f, -19f),
    });

    public Vector2 South(Vector2 from) => from + OnField(Vector2.UnitY);

    public Vector2 SideSpot(PartyRole role) => OnField(Tuuf ? TuufSideSpots[(int)role] : SideSpots[(int)role] * SideRadius);

    // Out of the twisters: straight in for minto, along the fence for tuuf.
    public Vector2 SpreadSpot(PartyRole role)
        => OnField(Tuuf ? TuufSpreadSpots[(int)role] : UcobRules.Polar(SpreadRadius, SpreadDegrees[(int)role]));

    // Clear of the puddles: minto has everyone healed up in the middle, tuuf's DPS share theirs at once.
    public Vector2? OutOfThePuddles(PartyRole role) => !Tuuf ? InTheMiddle(role) : role switch
    {
        PartyRole.MainTank => OnField(new Vector2(-3.5f, -1f)),
        PartyRole.OffTank => OnField(new Vector2(3.5f, -1f)),
        PartyRole.RegenHealer => OnField(new Vector2(-11f, -2.9f)),
        PartyRole.ShieldHealer => OnField(new Vector2(11f, -2.9f)),
        _ => ShakerSpot(role),
    };

    private Vector2 InTheMiddle(PartyRole role) => role switch
    {
        PartyRole.MainTank => OnField(new Vector2(-1.2f, -3.2f)),
        PartyRole.OffTank => OnField(new Vector2(-1.2f, 3.2f)),
        PartyRole.RegenHealer => OnField(new Vector2(1f, -2.6f)),
        PartyRole.ShieldHealer => OnField(new Vector2(-3f, 0f)),
        PartyRole.CasterDps => OnField(new Vector2(1f, 2.6f)),
        _ => UcobMoves.Group(OnField(new Vector2(3.4f, 0f)), role),
    };

    // The marked healers go out to three sides, the DPS share theirs on the fourth: the east for minto, the south for tuuf.
    public Vector2? ShakerSpot(PartyRole role) => role switch
    {
        PartyRole.RegenHealer => OnField(Tuuf ? new Vector2(-15.4f, 0f) : new Vector2(1.9f, -18.3f)),
        PartyRole.ShieldHealer => OnField(Tuuf ? new Vector2(14.9f, 0.3f) : new Vector2(-19.5f, 0f)),
        PartyRole.CasterDps => OnField(Tuuf ? new Vector2(0f, -8.2f) : new Vector2(2.1f, 19.5f)),
        PartyRole.MeleeDpsA or PartyRole.MeleeDpsB or PartyRole.PhysRangedDps => WithTheDps(role),
        _ => null,
    };

    public Vector2 WingSpot(PartyRole tank) => OnField(tank == PartyRole.MainTank
        ? new Vector2(-7.3f, 0f)
        : Tuuf ? new Vector2(6.3f, -0.9f) : new Vector2(0f, 6.3f));

    public Vector2 WithTheDps(PartyRole role) => UcobMoves.Group(OnField(Tuuf ? TuufStack : new Vector2(11f, 0f)), role);

    // Out of the lava and the wings. minto's west healer runs over the north, round the main tank and the lines.
    public Vector2? AfterTheShakers(PartyRole role) => role switch
    {
        PartyRole.MainTank or PartyRole.OffTank => WingSpot(role),
        PartyRole.ShieldHealer => OnField(Tuuf ? new Vector2(10.1f, 7.2f) : new Vector2(0f, -8f)),
        PartyRole.RegenHealer when Tuuf => OnField(new Vector2(-11.9f, 7f)),
        PartyRole.CasterDps when Tuuf => OnField(new Vector2(7.5f, -8.6f)),
        _ => WithTheDps(role),
    };

    // Where a tank steps into a line: the off tank takes the more southern one for minto, the more eastern for tuuf,
    // or whichever the other tank has left.
    public Vector2? WingLine(PartyRole tank, Vector2?[] at)
    {
        var offTanks = WingTargets.Contains(Tuuf ? PartyRole.ShieldHealer : PartyRole.CasterDps) ? 0 : 1;
        var wing = tank == PartyRole.OffTank ? offTanks : 1 - offTanks;
        var loose = new[] { WingHolders[wing], WingHolders[1 - wing] }.FirstOrDefault(holder => holder is { } role && !role.IsTank());
        return loose is { } carrier && at[(int)carrier] is { } end ? UcobRules.Toward(Vector2.Zero, end, 4f) : null;
    }
}
