using System.Numerics;
using AnoMech.Core.Game.Party;

namespace AnoMech.Scenarios.Ucob.P1;

// Read off the user's guide (P1 image 6, arena radius 21), whose boss stands due north. Tanks and melee
// keep their place around the boss at marker 1; the rest keep the image's place in the arena.
public static class UcobP1OpeningLayout
{
    public const float StackAt = 12.6f;
    public const float ReturnAt = 19f;
    private const float DodgeDistance = 3f;

    public static readonly Vector2 Boss = UcobP1Arena.Marker1;
    // Behind the boss, just past its hitbox on the side of the arena centre.
    private static readonly Vector2 Stack = new(-2.2f, -1.2f);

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

    public static Vector2 Home(PartyRole role) => Homes[(int)role];

    public static Vector2 AfterTwister(UcobP1State state, PartyRole role)
    {
        if (role.IsTank()) return UcobP1Arena.CircleBoss(Home(role), Boss, role == PartyRole.MainTank ? -0.6f : 0.6f);
        return role == UcobP1Rules.FireballSitOut(state.FarBaiter, state.FireballTarget) ? StepAway(role) : Stack;
    }

    private static Vector2 StepAway(PartyRole role)
        => Home(role) + Vector2.Normalize(Home(role) - Stack) * DodgeDistance;
}
