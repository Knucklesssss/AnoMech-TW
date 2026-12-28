using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Party;
using static AnoMech.Scenarios.Ucob.P1.UcobP1Arena;
using static AnoMech.Scenarios.Ucob.UcobRules;

namespace AnoMech.Scenarios.Ucob.P1;

// 44% to 0%: neurolinks lie on markers 1 and 2 and the boss is held on marker 3. Read off each guide (minto:
// P1 images 25-33; tuuf: twintania_3_1 to 3_10; arena radius 21), which place everyone alike but for the baiter.
// Moved from the drawing: D1 and D2 stand on the boss's flanks, out of the orbs' way and of the fireball stack;
// D3 stays 8y clear of marker 1; the healers keep out of the plummet; the MT stands where the pull from marker 2
// leaves the boss on marker 3.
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

    // tuuf's D3 baits, so H2 and D3 trade places.
    private static readonly Vector2[] TuufHomes = [.. Homes[..3], Homes[6], .. Homes[4..6], FarSpot, Homes[7]];
    private static readonly Vector2[] TuufDodges = [.. Dodges[..3], Dodges[6], .. Dodges[4..6], Dodges[3], Dodges[7]];

    private static readonly Vector2[] FarHellRun = [new(17.5f, -9f), new(18.5f, -3f), new(16.5f, 3f), new(11f, 6f)];
    private static readonly Vector2[] EastHellRun = [new(16f, 3f), new(14.8f, -2.5f), new(10.2f, -5f), new(5f, -4.5f)];
    private static readonly Vector2[] EastOrbRun = [new(14f, 0f), new(15f, 6.5f), new(8.5f, 9.5f)];

    public static Vector2 Home(UcobP1State state, PartyRole role)
        => role == state.FarBaiter ? FarSpot : (state.Strat == UcobStrat.Tuuf ? TuufHomes : Homes)[(int)state.PlaceOf(role)];

    // The western of the two marked players takes marker 1, the eastern marker 2.
    public static Vector2? Neurolink(UcobP1State state, IReadOnlyList<PartyRole> marked, PartyRole role)
        => !marked.Contains(role) ? null
            : marked.All(other => Home(state, role).X <= Home(state, other).X) ? Marker1 : Marker2;

    // Marked for an orb and for the fire: the first shot lands beside the neurolink, and they step in after it.
    public static Vector2? FirstOrbSpot(UcobP1State state, PartyRole role)
        => Neurolink(state, state.FirstOrbs, role) is not { } link ? null
            : role == state.HellTarget ? link + Turn(Vector2.Normalize(Marker3 - link), link.X > 0f ? 90f : -90f) * 5.5f : link;

    // The fire of someone on marker 2 lies between the far spot and the stack.
    private static bool CutOff(UcobP1State state)
        => state.HellTarget != state.FarBaiter && Neurolink(state, state.FirstOrbs, state.HellTarget) == Marker2;

    // A bot who baits and is about to get the fireball knows it beforehand, and waits south-east instead.
    public static bool WaitsNearby(UcobP1State state) => state.FireballTarget == state.FarBaiter && CutOff(state);

    public static Vector2 AfterBait(UcobP1State state) => WaitsNearby(state) ? new Vector2(9f, 12f) : FarSpot;

    // The fire's target loops out on its own side of the arena and ends at the stack; 0-3 are the spots
    // for shots two to five. Someone with an orb meets it in the neurolink first.
    public static Vector2 HellRun(UcobP1State state, int leg)
    {
        if (Neurolink(state, state.FirstOrbs, state.HellTarget) is { } link)
            return leg == 0 ? Toward(link, Marker3, 1f) : OnFireSide(state, EastOrbRun[leg - 1]);
        return state.HellTarget == state.FarBaiter ? FarHellRun[leg] : OnFireSide(state, EastHellRun[leg]);
    }

    // tuuf keeps the fire's target out of the fireball unless it is theirs: past the stack on its north side, or,
    // coming round by the south, behind the boss.
    public static Vector2 AfterHellRun(UcobP1State state)
        => !SitsOut(state, state.HellTarget) ? Stack
            : OnFireSide(state, state.HellTarget == state.FarBaiter || state.FirstOrbs.Contains(state.HellTarget) ? new Vector2(8f, 17f) : new Vector2(-2f, -6.5f));

    private static Vector2 OnFireSide(UcobP1State state, Vector2 east)
        => east with { X = east.X * MathF.Sign((Neurolink(state, state.FirstOrbs, state.HellTarget) ?? Home(state, state.HellTarget)).X) };

    // Staying out of the fireball: the far baiter already is; anyone else goes south, across from the fire.
    public static Vector2 SitOutSpot(UcobP1State state, PartyRole role)
        => role == state.FarBaiter ? FarSpot : OnFireSide(state, new Vector2(-9f, 14f));

    public static Vector2 FireballSpot(UcobP1State state, PartyRole role)
        => SitsOut(state, role) ? SitOutSpot(state, role) : Stack;

    // minto keeps the far baiter out, and the fire's target comes back through the stack whatever its role. tuuf has
    // everyone share but the fire's target.
    public static bool SitsOut(UcobP1State state, PartyRole role)
        => state.Strat == UcobStrat.Tuuf
            ? role != state.FireballTarget && (role == state.HellTarget || role == state.FarBaiter && CutOff(state))
            : role != state.HellTarget && role == UcobP1Rules.FireballSitOut(state.FarBaiter, state.FireballTarget);

    // Beside the neurolink, so that the twister drops clear of it: minto on its far side, tuuf between the two.
    public static Vector2 SecondOrbWait(UcobP1State state, Vector2 link)
        => state.Strat == UcobStrat.Tuuf ? link with { X = link.X - MathF.Sign(link.X) * 5f } : WaitForTwister(link, Marker3);

    public static Vector2 AfterTwister(UcobP1State state, PartyRole role)
        => Neurolink(state, state.SecondOrbs, role)
            ?? (role == state.FarBaiter ? Dodges[(int)PartyRole.ShieldHealer]
                : (state.Strat == UcobStrat.Tuuf ? TuufDodges : Dodges)[(int)state.PlaceOf(role)]);
}
