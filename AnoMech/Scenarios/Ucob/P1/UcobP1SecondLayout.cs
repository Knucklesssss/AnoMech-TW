using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Party;
using static AnoMech.Scenarios.Ucob.P1.UcobP1Arena;

namespace AnoMech.Scenarios.Ucob.P1;

// 74% to 44%: the neurolink lies on marker 1 and the boss is held on marker 2. Read off each guide (minto: P1
// images 17-21; tuuf: twintania_2_1 to 2_8; arena radius 21). The tanks stand further round than drawn, so that
// the plummet misses D1 and the boss, which stops short of the tank it chases, comes to rest on the marker.
public static class UcobP1SecondLayout
{
    // Fence degrees: the first bait runs marker C to the west, the second on to the north-west.
    public const float FirstFrom = 19.7f;
    public const float FirstTo = 99f;
    public const float SecondTo = 170f;
    private const float FarDodge = 10f;

    private static readonly Vector2[] Homes =
    [
        new(11.6f, -9.6f),
        new(15.2f, -4.4f),
        new(-0.6f, 1.8f),
        default,
        new(3.8f, -9.2f),
        new(5.6f, -0.6f),
        new(3.3f, 3.8f),
        new(7.9f, 4.2f),
    ];

    private static readonly Vector2[] Dodges =
    [
        CircleBoss(Homes[0], Marker2, 0.6f),
        CircleBoss(Homes[1], Marker2, 0.6f),
        new(-0.6f, 4.8f),
        default,
        new(0.8f, -9.2f),
        new(2.7f, 0.2f),
        new(3.3f, 6.8f),
        new(7.9f, 7.2f),
    ];

    // tuuf's tank with the boss stands east of it and the other one north.
    private static readonly Vector2[] TuufHomes =
    [
        new(9.7f, -9f),
        Homes[1],
        new(-0.5f, 2f),
        new(7.4f, 4.5f),
        new(6.2f, -10.1f),
        new(7.1f, -0.7f),
        // Once D3 has taken an orb, H2 baits and D3 stands in for H2.
        new(7.4f, 4.5f),
        new(3.4f, 4f),
    ];

    private static readonly Vector2[] TuufDodges =
    [
        CircleBoss(TuufHomes[1], Marker2, 0.6f),
        CircleBoss(TuufHomes[0], Marker2, 0.6f),
        new(-7.2f, 11f),
        new(8.2f, 9.5f),
        new(4.6f, -5.2f),
        new(4.9f, -4.6f),
        new(8.2f, 9.5f),
        new(3.4f, 8f),
    ];

    public static PartyRole FirstBaiter(UcobP1State state) => state.FarBaiter;

    // A baiter who draws the first orb cannot bait the second time; H2 steps in.
    public static PartyRole SecondBaiter(UcobP1State state)
        => state.FirstOrbs.Contains(state.FarBaiter) ? PartyRole.ShieldHealer : state.FarBaiter;

    public static Vector2 Home(UcobP1State state, PartyRole role)
        => (state.Strat == UcobStrat.Tuuf ? TuufHomes : Homes)[(int)state.PlaceOf(role)];

    // tuuf's tanks trade places at the swap, and H1 makes room for the second orb.
    public static Vector2? AfterSwap(UcobP1State state, PartyRole role)
        => state.Strat == UcobStrat.Minto || role == SecondBaiter(state) ? null : state.PlaceOf(role) switch
        {
            PartyRole.MainTank => TuufHomes[1],
            PartyRole.OffTank => TuufHomes[0],
            PartyRole.RegenHealer => new Vector2(-5.4f, 7.3f),
            _ => null,
        };

    // Beside the neurolink, so that the twister drops clear of it.
    public static Vector2 SecondOrbWait(UcobP1State state)
        => state.Strat == UcobStrat.Tuuf ? Marker1 + new Vector2(1.1f, 5f) : WaitForTwister(Marker1, Marker2);

    public static Vector2 AfterTwister(UcobP1State state, PartyRole role)
    {
        if (state.SecondOrbs.Contains(role)) return Marker1;
        return role == SecondBaiter(state) ? Edge(SecondTo + FarDodge)
            : (state.Strat == UcobStrat.Tuuf ? TuufDodges : Dodges)[(int)state.PlaceOf(role)];
    }
}
