using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Party;

namespace AnoMech.Scenarios.Ucob.P1;

// Positions are indexed by PartyRole; null is a dead or missing player.
public static class UcobP1Rules
{
    // BossMod's hitbox (3.96) on top of the client's 8y effect range.
    public const float PlummetRange = 8f + 3.96f;
    // UNVERIFIED: no log or BossMod value for the cone's width.
    private const float PlummetHalfAngle = MathF.PI / 3f;
    public const float FireballRadius = 4f;
    public const int FireballSharers = 4;
    public const int TwisterCount = 4;
    public const float TwisterReach = 1.25f;
    public const float TwisterBlastRadius = 8f;
    public const float TwisterKnockback = 50f;
    // How wide the bots pass; wider than the reach so a frame's step never clips it.
    public const float TwisterAvoidRadius = 2f;
    // UNVERIFIED: long enough to cover the plummet after the tank swap.
    public const float SlashingDownSeconds = 15f;

    // Seconds from a Liquid Hell shot; the last is timed off a clear video on the TC client.
    public const float HellAppears = 1.3f;
    public const float HellBurns = 1.8f;
    public const float HellGone = 13.3f;
    public const float HellRadius = 6f;
    public const float HellAvoidRadius = 6.5f;

    // The orb's wait counts from the start of Generate. Wait and speed are timed off the same video.
    public const float OrbWait = 4.8f;
    public const float OrbSpeed = 5.5f;
    public const float OrbReach = 1.5f;
    public const float OrbBlastRadius = 8f;
    public const float NeurolinkRadius = 2f;
    public const float HypersensitivitySeconds = 16f;

    public static List<int> PlummetVictims(Vector2?[] positions, Vector2 boss, Vector2 aim, bool[] slashingDown)
    {
        var direction = Vector2.Normalize(aim - boss);
        return Living(positions)
            .Where(i => !((PartyRole)i).IsTank() || slashingDown[i])
            .Where(i => InCone(positions[i]!.Value - boss, direction))
            .ToList();
    }

    private static bool InCone(Vector2 offset, Vector2 direction)
    {
        var distance = offset.Length();
        return distance <= PlummetRange && Vector2.Dot(offset, direction) >= distance * MathF.Cos(PlummetHalfAngle);
    }

    public static List<int> FireballVictims(Vector2?[] positions, int target)
    {
        if (positions[target] is not { } at) return [];
        var sharers = Within(positions, at, FireballRadius);
        return sharers.Count >= FireballSharers ? [] : sharers;
    }

    public static PartyRole FireballSitOut(PartyRole baiter, PartyRole target)
        => target != baiter ? baiter
            : baiter == PartyRole.PhysRangedDps ? PartyRole.ShieldHealer
            : PartyRole.PhysRangedDps;

    public static List<int> TwisterTargets(IEnumerable<int> order, Vector2?[] positions)
        => order.Where(i => positions[i] != null).Take(TwisterCount).ToList();

    public static int TwisterTrigger(Vector2?[] positions, Vector2 twister)
        => Within(positions, twister, TwisterReach).DefaultIfEmpty(-1).First();

    public static List<int> TwisterBlown(Vector2?[] positions, Vector2 twister, int victim)
        => Within(positions, twister, TwisterBlastRadius).Where(i => i != victim).ToList();

    public static int FarthestFrom(Vector2?[] positions, Vector2 boss)
        => Living(positions).OrderByDescending(i => Vector2.Distance(positions[i]!.Value, boss)).DefaultIfEmpty(-1).First();

    public static List<int> HellVictims(Vector2?[] positions, Vector2 puddle) => Within(positions, puddle, HellRadius);

    public static int OrbTouchedBy(Vector2?[] positions, Vector2 orb)
        => Within(positions, orb, OrbReach).OrderBy(i => Vector2.Distance(positions[i]!.Value, orb)).DefaultIfEmpty(-1).First();

    public static bool InNeurolink(Vector2 at, IEnumerable<Vector2> neurolinks)
        => neurolinks.Any(link => Vector2.Distance(link, at) <= NeurolinkRadius);

    // Whoever sets the orb off survives it, unless the last orb's debuff is still on them.
    public static List<int> OrbVictims(Vector2?[] positions, Vector2 orb, int touchedBy, bool hypersensitive)
        => Within(positions, orb, OrbBlastRadius).Where(i => i != touchedBy || hypersensitive).ToList();

    private static List<int> Within(Vector2?[] positions, Vector2 center, float radius)
        => Living(positions).Where(i => Vector2.Distance(positions[i]!.Value, center) <= radius).ToList();

    private static IEnumerable<int> Living(Vector2?[] positions)
        => Enumerable.Range(0, positions.Length).Where(i => positions[i] != null);
}
