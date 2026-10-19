using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Party;
using static AnoMech.Scenarios.Tea.P2.TeaP2Rules;

namespace AnoMech.Scenarios.Tea.P2;

// sep改 positions are the medians of the user's 224 logged P2 pulls (spec tables), role order
// MT, OT, H1, H2, D1, D2, D3, D4. Only nudges needed to pass the layout checks are allowed.
public static class TeaP2Layout
{
    public const float RingTime = 0.5f;
    public const float BaitLeave = 26.35f;
    public const float RingReturn = 31.75f;
    public const float FirstPass = 39.0f;
    public const float StackLeave = 41.0f;
    public const float StackDetourEnd = 42.1f;
    public const float OffTankMeet = 44.5f;
    public const float OffTankRelease = 46.5f;

    // Behind the chaser, which faces the south wall during spin crusher. The two wait apart until
    // the spin crusher cast, as logged, so the copied nisi is not refreshed early.
    public static readonly Vector2 OffTankMeleeMeet = new(1f, 8.5f);
    public static readonly Vector2 OffTankWait = new(3f, 9f);
    public static readonly Vector2 MeleeBWait = new(-1f, 8f);

    // Grid-searched detours: the straight runs to the stack cross a non-partner within 1.5 y.
    public static readonly Vector2 MeleeDetourWhenRangedHasLightning = new(-4f, -4f);
    public static readonly Vector2 ShieldHealerDetourWhenItHasWater = new(-3f, 2f);

    private static readonly Vector2[] RingSpots = [new(0, -3), new(0, 3), new(-3, 0), new(3, 0), new(2, -2), new(-2, 3), new(-3, -3), new(3, 3)];

    private static readonly Dictionary<ChakramAxis, Vector2[]> BaitSpots = new()
    {
        [ChakramAxis.EastWest] = [new(0, -18), new(0, 18), new(-13, 13), new(14, -11), new(4, -16), new(-4, 16), new(-9, -15), new(11, 15)],
        [ChakramAxis.NorthSouth] = [new(10, -14), new(10, 15), new(-18, 0), new(18, -1), new(13, -10), new(-9.5f, 14), new(-14, -12), new(17, 9)],
        [ChakramAxis.NortheastSouthwest] = [new(-4, -17), new(5, 17), new(-18, -2), new(18, 0), new(1, -17), new(-1, 18), new(-12, -14), new(15, 11)],
        [ChakramAxis.NorthwestSoutheast] = [new(5, -17), new(0, 18), new(-17, 6), new(18, -3), new(9, -14), new(-6, 16), new(-2, -18), new(18, 5)],
    };

    private static readonly Dictionary<(PartyRole Water, PartyRole Lightning), Vector2[]> StackSpots = new()
    {
        [(PartyRole.RegenHealer, PartyRole.MeleeDpsA)] = [new(-10, -11), new(-5, 10), new(-14, 0), new(1, 0), new(2, -2), new(1, 10), new(-15, 3), new(-12, 4)],
        [(PartyRole.RegenHealer, PartyRole.MeleeDpsB)] = [new(-10, -11), new(-4, 11), new(-14, 0), new(1, 2), new(-11, -3), new(1, 5), new(-15, 4), new(-12, 4)],
        [(PartyRole.RegenHealer, PartyRole.PhysRangedDps)] = [new(-11, -11), new(-4, 10), new(-14, 0), new(2, 0), new(-11, -3), new(4, 10), new(0, -1), new(-14, 4)],
        [(PartyRole.RegenHealer, PartyRole.CasterDps)] = [new(-11, -12), new(-4, 10), new(-14, 0), new(1, 0), new(-11, -3), new(4, 11), new(-14, 4), new(3, -1)],
        // D1 nudged from (1,-1): the idle healer stands 1 y away holding another colour.
        [(PartyRole.ShieldHealer, PartyRole.MeleeDpsA)] = [new(-11, -10), new(-4, 10), new(1, 0), new(-13, 0), new(1, -2.2f), new(3, 10), new(-15, 4), new(-11, 5)],
        [(PartyRole.ShieldHealer, PartyRole.MeleeDpsB)] = [new(-10, -11), new(-4, 10), new(-1, 0), new(-14, 1), new(-11, -3), new(0, 3), new(-15, 3), new(-12, 5)],
        [(PartyRole.ShieldHealer, PartyRole.PhysRangedDps)] = [new(-10, -11), new(-4, 11), new(-2, 0), new(-13, 0), new(-11, -3), new(1, 10), new(1, -1), new(-13, 5)],
        [(PartyRole.ShieldHealer, PartyRole.CasterDps)] = [new(-10, -11), new(-4, 10), new(0, 0), new(-14, 1), new(-11, -2), new(3, 10), new(-15, 4), new(2, -2)],
    };

    // Grid-searched per stack layout: without these the runs out of the pass cross a
    // non-partner inside the contact radius plus both doppels' jitter.
    private static readonly Dictionary<(PartyRole Water, PartyRole Lightning), Dictionary<PartyRole, float>> DepartureDelays = new()
    {
        [(PartyRole.RegenHealer, PartyRole.PhysRangedDps)] = new() { [PartyRole.PhysRangedDps] = 0.8f },
        [(PartyRole.ShieldHealer, PartyRole.MeleeDpsA)] = new() { [PartyRole.MeleeDpsA] = 0.8f },
        [(PartyRole.ShieldHealer, PartyRole.MeleeDpsB)] = new() { [PartyRole.RegenHealer] = 0.8f, [PartyRole.MeleeDpsA] = 0.8f },
        [(PartyRole.ShieldHealer, PartyRole.PhysRangedDps)] = new() { [PartyRole.RegenHealer] = 0.8f, [PartyRole.PhysRangedDps] = 0.8f },
        [(PartyRole.ShieldHealer, PartyRole.CasterDps)] = new() { [PartyRole.RegenHealer] = 0.5f, [PartyRole.MeleeDpsA] = 1.0f, [PartyRole.CasterDps] = 1.0f },
    };

    public static IReadOnlyList<float> MoveTimes { get; } =
        new[] { RingTime, BaitLeave, RingReturn, FirstPass, StackLeave, StackDetourEnd, OffTankMeet, OffTankRelease }
            .Concat(DepartureDelays.Values.SelectMany(d => d.Values).Select(delay => StackLeave + delay))
            .Distinct()
            .Order()
            .ToArray();

    public static Vector2 Ring(PartyRole role) => RingSpots[(int)role];

    public static Vector2 Bait(ChakramAxis axis, PartyRole role) => BaitSpots[axis][(int)role];

    public static Vector2 Stack(PartyRole waterHealer, PartyRole lightningDps, PartyRole role) => StackSpots[(waterHealer, lightningDps)][(int)role];

    public static Vector2 Destination(TeaP2State state, PartyRole role, float t)
    {
        if (t < BaitLeave) return Ring(role);
        if (t < RingReturn) return Bait(AxisOf(state.ChakramSpot), role);
        if (t < FirstPass) return Ring(role);
        if (t < StackLeave)
            return role is PartyRole.OffTank or PartyRole.MeleeDpsB ? Ring(role) : (Ring(role) + Ring(PartnerOf(role))) / 2f;
        if (role is PartyRole.OffTank or PartyRole.MeleeDpsB && t < OffTankRelease)
            return t >= OffTankMeet ? OffTankMeleeMeet : role == PartyRole.OffTank ? OffTankWait : MeleeBWait;
        var delay = DepartureDelays.TryGetValue((state.WaterHealer, state.LightningDps), out var delays) ? delays.GetValueOrDefault(role) : 0f;
        if (t < StackLeave + delay) return (Ring(role) + Ring(PartnerOf(role))) / 2f;
        if (t < StackDetourEnd + delay && role == PartyRole.MeleeDpsA && state.LightningDps == PartyRole.PhysRangedDps)
            return MeleeDetourWhenRangedHasLightning;
        if (t < StackDetourEnd + delay && role == PartyRole.ShieldHealer && state.WaterHealer == PartyRole.ShieldHealer)
            return ShieldHealerDetourWhenItHasWater;
        return Stack(state.WaterHealer, state.LightningDps, role);
    }

    // Re-issuing an unchanged destination would re-roll the jitter and shuffle the doppel.
    public static Vector2? MoveAt(TeaP2State state, PartyRole role, float t, float? previousTime)
    {
        var destination = Destination(state, role, t);
        return previousTime is { } before && Destination(state, role, before) == destination ? null : destination;
    }
}
