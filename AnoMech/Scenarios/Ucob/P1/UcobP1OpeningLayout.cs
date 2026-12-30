using System.Numerics;
using AnoMech.Core.Game.Party;

namespace AnoMech.Scenarios.Ucob.P1;

// Read off each guide (minto: P1 image 6; tuuf: twintania_1_1 and 1_2; arena radius 21). Tanks and melee
// keep their place around the boss at marker 1; the rest keep the image's place in the arena.
public static class UcobP1OpeningLayout
{
    public const float StackAt = 12.6f;
    public const float ReturnAt = 19.6f;
    private const float DodgeDistance = 3f;

    public static readonly Vector2 Boss = UcobP1Arena.Marker1;
    // Behind the boss, just past its hitbox on the side of the arena centre.
    private static readonly Vector2 Stack = new(-2.2f, -1.2f);
    private static readonly Vector2 TuufStack = new(-9.1f, 1.2f);
    private static readonly Vector2 TuufFarSpot = new(-17f, 6.3f);

    private static readonly Vector2[] Homes =
    [
        new(-11.8f, -8.9f),
        new(-4.7f, -8.6f),
        new(-12.1f, 3.2f),
        new(5.4f, 10.1f),
        new(-16.7f, 0.6f),
        // East of the image's spot, so its twister does not land on the fireball stack.
        new(1.2f, -1f),
        new(-5.1f, 9.8f),
        new(10.8f, 3.2f),
    ];

    private static readonly Vector2[] TuufHomes =
    [
        new(-5.7f, -8.2f),
        new(-12.5f, -8.2f),
        new(-13.6f, 5.2f),
        new(-6.1f, 9.1f),
        new(-12.5f, -1.4f),
        new(-5.7f, -1.4f),
        new(-13.1f, 11.1f),
        new(-0.5f, 4.7f),
    ];

    public static Vector2 Home(UcobP1State state, PartyRole role)
        => (state.Strat == UcobStrat.Tuuf ? TuufHomes : Homes)[(int)role];

    public static Vector2 AfterTwister(UcobP1State state, PartyRole role)
    {
        var (home, stack) = (Home(state, role), state.Strat == UcobStrat.Tuuf ? TuufStack : Stack);
        if (role.IsTank()) return UcobP1Arena.CircleBoss(home, Boss, role == PartyRole.MainTank ? -0.6f : 0.6f);
        if (role != UcobP1Rules.FireballSitOut(state.FarBaiter, state.FireballTarget, state.Strat)) return stack;
        return state.Strat == UcobStrat.Tuuf && role == PartyRole.PhysRangedDps ? TuufFarSpot
            : home + Vector2.Normalize(home - stack) * DodgeDistance;
    }
}
