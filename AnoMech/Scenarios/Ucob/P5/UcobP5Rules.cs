using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Party;
using static AnoMech.Scenarios.Ucob.UcobRules;

namespace AnoMech.Scenarios.Ucob.P5;

// Ranges are BossMod's. Positions are indexed by PartyRole; null is a dead or missing player.
public static class UcobP5Rules
{
    public const float FlareRadius = 6f;
    public const float MornRadius = 4f;

    // For the two tanks together, or for one who is invulnerable, which Game.Kill sees to.
    public static List<int> AkhMornVictims(Vector2?[] positions, int target)
    {
        if (positions[target] is not { } at) return [];
        var hit = Within(positions, at, MornRadius);
        var shared = hit.Count(IsTank) >= 2;
        return hit.Where(i => !shared || !IsTank(i)).ToList();

        static bool IsTank(int i) => ((PartyRole)i).IsTank();
    }
}
