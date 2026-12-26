using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Party;
using static AnoMech.Scenarios.Ucob.P1.UcobP1Arena;

namespace AnoMech.Scenarios.Ucob.P1;

// 74% to 44%: the neurolink lies on marker 1 and the boss is held on marker 2. Read off the user's guide
// (P1 images 17-21, arena radius 21). The tanks stand further round than drawn, so that the plummet
// misses D1 and the boss, which stops short of the tank it chases, comes to rest on the marker.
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

    public static PartyRole FirstBaiter(UcobP1State state) => state.FarBaiter;

    // A baiter who draws the first orb cannot bait the second time; H2 steps in.
    public static PartyRole SecondBaiter(UcobP1State state)
        => state.FirstOrbs.Contains(state.FarBaiter) ? PartyRole.ShieldHealer : state.FarBaiter;

    public static Vector2 Home(PartyRole role, PartyRole baiter) => Homes[(int)PlaceOf(role, baiter)];

    public static Vector2 AfterTwister(UcobP1State state, PartyRole role)
    {
        if (state.SecondOrbs.Contains(role)) return Marker1;
        return role == SecondBaiter(state) ? Edge(SecondTo + FarDodge) : Dodges[(int)PlaceOf(role, state.FarBaiter)];
    }
}
