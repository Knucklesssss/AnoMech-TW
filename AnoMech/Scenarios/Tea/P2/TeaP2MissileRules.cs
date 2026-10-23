using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Party;

namespace AnoMech.Scenarios.Tea.P2;

// Times are scenario seconds from tools/parser.py over the user's cleared pull 13 (window 2:28-4:00);
// the scenario repeats them as literals. Shapes from BossMod P2MissileCommand/P2Flarethrower; radii
// BossMod leaves unverified are bounded by the logs (spec).
public static class TeaP2MissileRules
{
    public const float MissileCastStart = 2.18f;
    public const float EarthPlace = 6.29f;
    public const float EarthCastStart = 6.33f;
    public const float MinefieldPlace = 7.82f;
    public const float MarkerTime = 8.26f;
    public const float MinefieldCastStart = 8.34f;
    public const float EarthResolve = 9.32f;
    public const float MinefieldResolve = 11.34f;
    public const float EnumerationResolve = 13.35f;
    public const float GaolSpawn = 15.35f;
    public const float FirstTornadoGone = 16.18f;
    public const float ShrapnelTime = 20.5f;
    public const float BjMoveStart = 20.68f;
    public const float PuddleEnd = 22.24f;
    public const float BjMoveEnd = 23.81f;
    public const float VerdictCastStart = 25.37f;
    public const float StackClear = 27.38f;
    public const float StackResolve = 27.47f;
    public const float ResistApplied = 28.19f;
    public const float StackPass = 28.23f;
    public const float SecondTornadoSpawn = 28.33f;
    public const float JudgmentApplied = 30.15f;
    public const float LimitCutCastStart = 32.52f;
    public const float FlareCastStart = 32.52f;
    public const float InvincibleFrom = 35.12f;
    public const float InvincibleTo = 40.12f;
    public const float FlareResolve = 36.68f;
    public const float SecondTornadoGone = 37.52f;
    public const float SegmentEnd = 38.0f;

    // Left on the first-pass copies when the segment starts (applied at 39.07-40.27 and 44.74 of the
    // opening, 36 s each) and on the compressed debuffs and resistances (29 s / 31 s at 53.52 / 53.49).
    public const float NisiRemainingPaired = 20.1f;
    public const float NisiRemainingOffTankPair = 25.7f;
    public const float CompressedRemaining = 27.47f;
    public const float ResistRemaining = 29.49f;
    public const float JudgmentSeconds = 45f;
    public const float FireResistSeconds = 5.96f;

    public const float EarthRadius = 5f;
    public const float MinefieldRadius = 5f;
    public const float MineTriggerRadius = 5f;
    public const float MineBlastRadius = 8f;
    public const float EnumerationRadius = 5f;
    public const int EnumerationSize = 3;
    public const float IceRadius = 6f;
    public const float TornadoRadius = 4f;
    public const float FlareHalfAngle = MathF.PI / 4f;
    public const float FlareLength = 100f;

    // Logged main tank to Brute Justice centre (MT (11,−6), BJ (8.23,−7.33)); the engine default of both
    // hitbox radii (~5.9 y) leaves D1 closer and the flarethrower on the wrong player.
    public const float BjFollowDistance = 3.0f;

    public static readonly Vector2 BjStart = new(-10.14f, -6.17f);
    public static readonly Vector2 BjEast = new(8.23f, -7.33f);
    public static readonly Vector2 ChaserStart = new(0.21f, 11.99f);
    public static readonly Vector2 FirstTornado = new(-13.71f, -0.06f);

    // Where the main tank leads Brute Justice in the logs; the scenario reads the boss itself.
    public static Vector2 BjAt(float t)
    {
        if (t <= BjMoveStart) return BjStart;
        if (t >= BjMoveEnd) return BjEast;
        return Vector2.Lerp(BjStart, BjEast, (t - BjMoveStart) / (BjMoveEnd - BjMoveStart));
    }

    public static IReadOnlyList<int> FarthestTwo(IReadOnlyList<Vector2?> positions, Vector2 from)
        => Alive(positions).OrderByDescending(i => Vector2.Distance(positions[i]!.Value, from)).Take(2).ToArray();

    public static int Closest(IReadOnlyList<Vector2?> positions, Vector2 from)
        => Alive(positions).OrderBy(i => Vector2.Distance(positions[i]!.Value, from)).DefaultIfEmpty(-1).First();

    public static IReadOnlyList<int> Within(IReadOnlyList<Vector2?> positions, Vector2 center, float radius)
        => Alive(positions).Where(i => Vector2.Distance(positions[i]!.Value, center) <= radius).ToArray();

    public static IReadOnlyList<int> EnumerationVictims(IReadOnlyList<Vector2?> positions, int target)
    {
        if (positions[target] is not { } at) return [];
        var inside = Within(positions, at, EnumerationRadius);
        return inside.Count == EnumerationSize ? [] : inside;
    }

    public static IReadOnlyList<int> IceVictims(IReadOnlyList<Vector2?> positions, int target)
        => positions[target] is { } at ? Within(positions, at, IceRadius).Where(i => i != target).ToArray() : [];

    public static bool FreezesTornado(Vector2? iceTarget, Vector2 tornado)
        => iceTarget is { } at && Vector2.Distance(at, tornado) <= IceRadius + TornadoRadius;

    // inside holds who already stood in a puddle: a player is hit on the frame they step in, not every
    // frame they stay (godmode keeps them alive and would otherwise report a death per frame).
    public static IReadOnlyList<int> EnteringPuddles(IReadOnlyList<Vector2?> positions, IReadOnlyList<Vector2> puddles, ISet<int> inside)
    {
        var now = Alive(positions).Where(i => puddles.Any(p => Vector2.Distance(positions[i]!.Value, p) <= EarthRadius)).ToHashSet();
        var entering = now.Where(i => !inside.Contains(i)).Order().ToArray();
        inside.Clear();
        inside.UnionWith(now);
        return entering;
    }

    public static int MineTrigger(IReadOnlyList<Vector2?> positions, Vector2 mine)
        => Within(positions, mine, MineTriggerRadius).OrderBy(i => Vector2.Distance(positions[i]!.Value, mine)).DefaultIfEmpty(-1).First();

    public static IReadOnlyList<int> MineVictims(IReadOnlyList<Vector2?> positions, Vector2 mine, IReadOnlyList<bool> isTank)
        => Within(positions, mine, MineBlastRadius).Where(i => !isTank[i]).ToArray();

    public static bool InsideFlare(Vector2 bj, Vector2 aim, Vector2 point)
    {
        var offset = point - bj;
        var length = offset.Length();
        if (length > FlareLength) return false;
        if (length < 1e-4f) return true;
        var forward = aim - bj;
        if (forward.LengthSquared() < 1e-8f) return false;
        return Vector2.Dot(offset / length, Vector2.Normalize(forward)) >= MathF.Cos(FlareHalfAngle);
    }

    public static IReadOnlyList<int> FlareVictims(IReadOnlyList<Vector2?> positions, Vector2 bj, IReadOnlyList<bool> isTank)
    {
        var bait = Closest(positions, bj);
        if (bait < 0) return [];
        var aim = positions[bait]!.Value;
        return Alive(positions).Where(i => !isTank[i] && InsideFlare(bj, aim, positions[i]!.Value)).ToArray();
    }

    public static bool EnumerationSwaps(PartyRole a, PartyRole b)
        => (Math.Min((int)a, (int)b), Math.Max((int)a, (int)b)) is
            ((int)PartyRole.MeleeDpsA, (int)PartyRole.PhysRangedDps) or ((int)PartyRole.MeleeDpsB, (int)PartyRole.CasterDps);

    public static PartyRole SecondPassPartner(PartyRole role, bool swapped) => role switch
    {
        PartyRole.MainTank => PartyRole.MeleeDpsA,
        PartyRole.MeleeDpsA => PartyRole.MainTank,
        PartyRole.OffTank => PartyRole.MeleeDpsB,
        PartyRole.MeleeDpsB => PartyRole.OffTank,
        PartyRole.RegenHealer => swapped ? PartyRole.CasterDps : PartyRole.PhysRangedDps,
        PartyRole.ShieldHealer => swapped ? PartyRole.PhysRangedDps : PartyRole.CasterDps,
        PartyRole.PhysRangedDps => swapped ? PartyRole.ShieldHealer : PartyRole.RegenHealer,
        PartyRole.CasterDps => swapped ? PartyRole.RegenHealer : PartyRole.ShieldHealer,
        _ => throw new ArgumentOutOfRangeException(nameof(role)),
    };

    private static IEnumerable<int> Alive(IReadOnlyList<Vector2?> positions)
        => Enumerable.Range(0, positions.Count).Where(i => positions[i] != null);
}
