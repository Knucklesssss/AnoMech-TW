using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Party;
using static AnoMech.Scenarios.Ucob.P1.UcobP1Arena;

namespace AnoMech.Scenarios.Ucob.P1;

// 44% to 0%: neurolinks lie on markers 1 and 2 and the boss is held on marker 3. Read off the user's
// guide (P1 images 25-33, arena radius 21). Moved from the drawing: D1 and D2 stand on the boss's flanks,
// out of the orbs' way and of the fireball stack; D3 stays 8y clear of marker 1; the healers keep out
// of the plummet; the MT stands where the pull from marker 2 leaves the boss on marker 3.
public static class UcobP1ThirdLayout
{
    // Fence degrees: the bait runs west-north-west to just east of north.
    public const float BaitFrom = 120.4f;
    public const float BaitTo = 195.3f;

    public static readonly Vector2 FarSpot = new(12.8f, -13.5f);
    // North of the boss, where the guide stacks for the fireball.
    public static readonly Vector2 Stack = new(0.5f, 3.9f);

    private static readonly Vector2[] Homes =
    [
        new(-3.35f, 15.35f),
        new(3.8f, 14.5f),
        new(11.5f, 8f),
        FarSpot,
        new(6.5f, 7.5f),
        new(-6.5f, 7.5f),
        new(-9.5f, 7f),
        new(-11.5f, 8f),
    ];

    private static readonly Vector2[] Dodges =
    [
        CircleBoss(Homes[0], Marker3, 0.6f),
        CircleBoss(Homes[1], Marker3, 0.6f),
        new(11.5f, 11f),
        new(10.2f, -15f),
        new(6.5f, 10.5f),
        new(-6.5f, 10.5f),
        new(-9.5f, 10f),
        new(-11.5f, 11f),
    ];

    private static readonly Vector2[] FarHellRun = [new(17.5f, -9f), new(18.5f, -3f), new(16.5f, 3f), new(11f, 6f)];
    private static readonly Vector2[] EastHellRun = [new(16f, 3f), new(14.8f, -2.5f), new(10.2f, -5f), new(5f, -4.5f)];

    public static Vector2 Home(UcobP1State state, PartyRole role)
        => role == state.FarBaiter ? FarSpot : Homes[(int)PlaceOf(role, state.FarBaiter)];

    // The western of the two marked players takes marker 1, the eastern marker 2.
    public static Vector2? Neurolink(UcobP1State state, IReadOnlyList<PartyRole> marked, PartyRole role)
        => !marked.Contains(role) ? null
            : marked.All(other => Home(state, role).X <= Home(state, other).X) ? Marker1 : Marker2;

    // The fire's target loops out on its own side of the arena and ends at the stack; 0-3 are the spots
    // for shots two to five.
    public static Vector2 HellRun(UcobP1State state, int leg)
    {
        if (state.HellTarget == state.FarBaiter) return FarHellRun[leg];
        var side = MathF.Sign(Home(state, state.HellTarget).X);
        return EastHellRun[leg] with { X = EastHellRun[leg].X * side };
    }

    // Staying out of the fireball: the far baiter already is; anyone else goes south, across from the fire.
    public static Vector2 SitOutSpot(UcobP1State state, PartyRole role)
        => role == state.FarBaiter ? FarSpot : new Vector2(Home(state, state.HellTarget).X > 0f ? -9f : 9f, 14f);

    public static Vector2 FireballSpot(UcobP1State state, PartyRole role)
        => SitsOut(state, role) ? SitOutSpot(state, role) : Stack;

    // The fire's target comes back through the stack whatever its role.
    public static bool SitsOut(UcobP1State state, PartyRole role)
        => role != state.HellTarget && role == UcobP1Rules.FireballSitOut(state.FarBaiter, state.FireballTarget);

    public static Vector2 AfterTwister(UcobP1State state, PartyRole role)
        => Neurolink(state, state.SecondOrbs, role)
            ?? (role == state.FarBaiter ? Dodges[(int)PartyRole.ShieldHealer] : Dodges[(int)PlaceOf(role, state.FarBaiter)]);
}
