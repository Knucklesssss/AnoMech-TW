using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Party;

namespace AnoMech.Scenarios.Tea.P2;

// sep改 positions are the medians of the 163 clean logged missile commands (spec tables), role order
// MT, OT, H1, H2, D1, D2, D3, D4. Only nudges needed to pass the layout checks are allowed.
public static class TeaP2MissileLayout
{
    public const float BaitLeave = 3.0f;
    // Everyone else shifts only after D3 has run past on its way to the earth missile bait.
    public const float PreLeave = 4.5f;
    public const float MineBaitLeave = 6.45f;
    public const float GroupLeave = 8.45f;
    public const float IceLeave = 8.5f;
    public const float SwapHoldEnd = 11.8f;
    public const float MineLeave = 13.5f;
    public const float HealerPass = 14.4f;
    public const float HealerPassEnd = 15.6f;
    public const float MeleePass = 16.4f;
    public const float MeleePassEnd = 17.6f;
    public const float OffTankReturn = 17.6f;
    public const float OffTankPass = 18.6f;
    public const float StackLeave = 19.8f;
    public const float SwappedStackLeave = 20.8f;
    public const float MeleeStackLeave = 21.8f;
    public const float FlareLeave = 29.0f;
    public const float LateFlareLeave = 30.0f;
    public const float FlareDetourEnd = 33.0f;

    public static readonly Vector2 MineSpot = new(7f, 15.5f);
    // Logged swaps: D3 waits east while D4 runs north through the south group, joins it once D4 has
    // passed, and follows D4 to the water a second later. D1 reaches the water last (logged ~25 s) and,
    // holding it, leaves it after the ranged; otherwise D3 is the one that waits. The hold is nudged from
    // the logged (7.5,6) so the run there stays clear of D3's own earth missile.
    public static readonly Vector2 SwapHold = new(6f, 8f);
    // The ranged run west around the healers (logged: x≈0.8 at z −5 and +4.3) instead of through them.
    public static readonly Vector2 RangedDetourNorth = new(1f, -5.5f);
    public static readonly Vector2 RangedDetourSouth = new(1f, 5f);
    public static readonly Vector2 MeleePassSpot = new(-1f, -10f);
    public static readonly Vector2 OffTankPassSpot = new(1.5f, 8.5f);

    private static readonly Vector2[] StartSpots = [new(-12, -11), new(-4, 10), new(-1, -2), new(0, 2), new(-3, -6), new(4, 10), new(-1, 5), new(-5, 15)];
    private static readonly Vector2[] PreSpots = [new(-13, -10), new(-4, 10), new(0, -2), new(0, 2), new(-2, -7), new(1, 7), default, default];
    private static readonly Vector2[] GroupSpots = [default, default, new(0, -3), new(0, 3), new(-1, -6), new(0, 6), new(2, -5), new(2, 3)];
    private static readonly Vector2[] SwappedGroupSpots = [default, default, new(0, -3), new(0, 3), new(-1, -6), new(0, 6), new(3, 5), new(2, -4)];
    // MT nudged from (11,−6): D3 runs west past it to the north detour.
    private static readonly Vector2[] FlareSpots = [new(11, -6.5f), new(-1, 8), new(0, -2), new(0, 2), new(2, -10), new(-4, 10), new(-5, -4), new(-6, 3)];

    private static readonly Dictionary<(PartyRole Water, PartyRole Lightning), Vector2[]> StackSpots = new()
    {
        [(PartyRole.MeleeDpsA, PartyRole.RegenHealer)] = [new(8, -12), new(-4, 11), new(0, -2), new(1, 1), new(17, 0), new(5, 13), new(17, -3), new(15, 3)],
        [(PartyRole.MeleeDpsA, PartyRole.ShieldHealer)] = [new(8, -12), new(-4, 11), new(0, -3), new(1, 0), new(17, 0), new(4, 13), new(17, -3), new(15, 3)],
        // D4 nudged from (15,3) off the path a swapped D3 takes to the water at B.
        [(PartyRole.PhysRangedDps, PartyRole.RegenHealer)] = [new(9, -12), new(-4, 10), new(0, -2), new(1, 1), new(13, -2), new(1, 12), new(18, 0), new(14, 4)],
        [(PartyRole.PhysRangedDps, PartyRole.ShieldHealer)] = [new(8, -12), new(-4, 11), new(0, -2), new(1, 0), new(13, -2), new(3, 13), new(18, 0), new(14, 4)],
        [(PartyRole.CasterDps, PartyRole.RegenHealer)] = [new(10, -10), new(-4, 11), new(0, -2), new(1, 1), new(13, -2), new(4, 13), new(16, -3), new(18, 0)],
        [(PartyRole.CasterDps, PartyRole.ShieldHealer)] = [new(10, -11), new(-4, 11), new(0, -2), new(1, 0), new(13, -2), new(3, 13), new(17, -3), new(18, 0)],
    };

    public static IReadOnlyList<float> MoveTimes { get; } =
        new[] { 0f, BaitLeave, PreLeave, MineBaitLeave, GroupLeave, IceLeave, MineLeave, HealerPass, HealerPassEnd, MeleePass, MeleePassEnd, OffTankReturn, OffTankPass, StackLeave, SwappedStackLeave, MeleeStackLeave, FlareLeave, LateFlareLeave, FlareDetourEnd, SwapHoldEnd }
            .Distinct().Order().ToArray();

    public static Vector2 Start(PartyRole role) => StartSpots[(int)role];

    public static Vector2 Pre(PartyRole role) => PreSpots[(int)role];

    public static Vector2 EarthBait(PartyRole role) => role == PartyRole.PhysRangedDps ? new(13, 10) : new(-2, 19);

    // D3 nudged from (10,13): the logged spot sits 4.2 y from its own earth missile, which lands a second later.
    public static Vector2 MineBait(PartyRole role) => role == PartyRole.PhysRangedDps ? new(9, 14) : new(4, 18);

    public static Vector2 Group(PartyRole role, bool swapped) => (swapped ? SwappedGroupSpots : GroupSpots)[(int)role];

    public static Vector2 IceSpot(PartyRole iceTank) => iceTank == PartyRole.MainTank ? new(-14, -8) : new(-15, 9);

    public static Vector2 OtherTankSpot(PartyRole iceTank) => iceTank == PartyRole.MainTank ? new(-4, 10) : new(-8, -12);

    public static Vector2 Stack(PartyRole waterDps, PartyRole lightningHealer, PartyRole role) => StackSpots[(waterDps, lightningHealer)][(int)role];

    public static Vector2 Flare(PartyRole role) => FlareSpots[(int)role];

    public static Vector2 HealerPassSpot(PartyRole healer, bool swapped)
    {
        var dps = TeaP2MissileRules.SecondPassPartner(healer, swapped);
        return (Group(healer, swapped) + Group(dps, swapped)) / 2f;
    }

    public static Vector2 Destination(TeaP2MissileState s, PartyRole role, float t)
    {
        if (t < BaitLeave) return Start(role);
        if (t >= FlareStart(s, role)) return FlareRun(role, t);
        if (t >= StackStart(s, role)) return Stack(s.WaterDps, s.LightningHealer, role);
        return role switch
        {
            PartyRole.MainTank or PartyRole.OffTank => Tank(s, role, t),
            PartyRole.PhysRangedDps or PartyRole.CasterDps when t < GroupLeave => t < MineBaitLeave ? EarthBait(role) : MineBait(role),
            _ when t < GroupLeave => t < PreLeave ? Start(role) : Pre(role),
            _ => Grouped(s, role, t),
        };
    }

    private static float StackStart(TeaP2MissileState s, PartyRole role) => role switch
    {
        PartyRole.MeleeDpsA => MeleeStackLeave,
        PartyRole.PhysRangedDps when s.Swapped => SwappedStackLeave,
        _ => StackLeave,
    };

    private static float FlareStart(TeaP2MissileState s, PartyRole role)
        => (role, s.WaterDps) is (PartyRole.MeleeDpsA, PartyRole.MeleeDpsA) or (PartyRole.PhysRangedDps, not PartyRole.MeleeDpsA) ? LateFlareLeave : FlareLeave;

    private static Vector2 FlareRun(PartyRole role, float t) => role switch
    {
        PartyRole.PhysRangedDps when t < FlareDetourEnd => RangedDetourNorth,
        PartyRole.CasterDps when t < FlareDetourEnd => RangedDetourSouth,
        _ => Flare(role),
    };

    // Re-issuing an unchanged destination would re-roll the jitter and shuffle the doppel.
    public static Vector2? MoveAt(TeaP2MissileState s, PartyRole role, float t, float? previousTime)
    {
        var destination = Destination(s, role, t);
        return previousTime is { } before && Destination(s, role, before) == destination ? null : destination;
    }

    // Both tanks leave early so the hand-offs land in time: from the ice spot the main tank needs 2.2 s to
    // reach D1, and the off-tank needs 1.5 s back from the mines (logged OT receives: median 19.3 s).
    private static Vector2 Tank(TeaP2MissileState s, PartyRole role, float t)
    {
        if (t < IceLeave) return t < PreLeave ? Start(role) : Pre(role);
        if (t < MineLeave) return role == s.IceTank ? IceSpot(role) : OtherTankSpot(s.IceTank);
        if (role == PartyRole.MainTank)
            return t < MeleePassEnd ? MeleePassSpot : Stack(s.WaterDps, s.LightningHealer, role);
        return t < OffTankReturn ? SoakSpot(s) : OffTankPassSpot;
    }

    // Between the two mines as actually baited; reaches both while they are under ~9 y apart, which the
    // sep改 baits always are.
    private static Vector2 SoakSpot(TeaP2MissileState s) => s.Mines is { } m ? (m.A + m.B) / 2f : MineSpot;

    private static Vector2 Grouped(TeaP2MissileState s, PartyRole role, float t)
    {
        var partner = TeaP2MissileRules.SecondPassPartner(role, s.Swapped);
        if (t >= HealerPass && t < HealerPassEnd && (role is PartyRole.RegenHealer or PartyRole.ShieldHealer || partner is PartyRole.RegenHealer or PartyRole.ShieldHealer))
            return HealerPassSpot(role is PartyRole.RegenHealer or PartyRole.ShieldHealer ? role : partner, s.Swapped);
        if (role == PartyRole.MeleeDpsA && t >= MeleePass && t < MeleePassEnd) return MeleePassSpot;
        if (role == PartyRole.MeleeDpsB && t >= OffTankPass) return OffTankPassSpot;
        if (role == PartyRole.PhysRangedDps && s.Swapped && t < SwapHoldEnd) return SwapHold;
        return Group(role, s.Swapped);
    }
}
