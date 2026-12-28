using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Party;
using static AnoMech.Scenarios.Ucob.UcobRules;

namespace AnoMech.Scenarios.Ucob.P3;

// Ranges are BossMod's. Positions are indexed by PartyRole; null is a dead or missing player.
public static class UcobP3Rules
{
    public const float LaneLength = 60f;
    public const float BahamutLane = 6f;
    public const float NarrowLane = 4f;
    public const float PuddleRadius = 6f;
    public const float SpreadRadius = 5f;
    public const float StackRadius = 5f;
    public const float WingRadius = 5f;
    public const float TowerRadius = 3f;
    public const float FireballRadius = 4f;
    // UNVERIFIED: how many it takes to live through the fireball the guide shares between all eight.
    public const int FireballSharers = 6;
    public const float BreathReach = 29.2f;
    public const float ShakerReach = 60f;
    public const float QuarterHalfAngle = MathF.PI / 4f;

    // One earth shaker is meant for its target, or a tank's to take; a second kills anyone.
    public static List<int> ShakerVictims(Vector2?[] positions, IReadOnlyList<int> targets, Vector2 boss)
    {
        var hits = targets.Where(t => positions[t] != null)
            .SelectMany(t => InCone(positions, boss, Vector2.Normalize(positions[t]!.Value - boss), ShakerReach, QuarterHalfAngle))
            .GroupBy(i => i);
        return hits.Where(hit => hit.Count() > 1 || (!targets.Contains(hit.Key) && !((PartyRole)hit.Key).IsTank()))
            .Select(hit => hit.Key).ToList();
    }

    public static List<int> BreathVictims(Vector2?[] positions, int tank, Vector2 boss)
        => positions[tank] is not { } at ? []
            : InCone(positions, boss, Vector2.Normalize(at - boss), BreathReach, QuarterHalfAngle).Where(i => !((PartyRole)i).IsTank()).ToList();

    // The wings are the tanks' to hold, away from everybody else.
    public static List<int> WingVictims(Vector2?[] positions, IReadOnlyList<int> holders)
        => holders.Where(i => !((PartyRole)i).IsTank()).Union(Overlapped(positions, holders, WingRadius)).ToList();

    public static List<int> StackVictims(Vector2?[] positions, Vector2 center, float radius, int needed)
        => Within(positions, center, radius) is var sharers && sharers.Count < needed ? sharers : [];
}
