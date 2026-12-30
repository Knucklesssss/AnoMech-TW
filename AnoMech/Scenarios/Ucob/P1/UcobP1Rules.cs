using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Party;
using static AnoMech.Scenarios.Ucob.UcobRules;

namespace AnoMech.Scenarios.Ucob.P1;

// Positions are indexed by PartyRole; null is a dead or missing player.
public static class UcobP1Rules
{
    // BossMod's hitbox (3.96) on top of the client's 8y effect range.
    public const float PlummetRange = 8f + 3.96f;
    private const float PlummetHalfAngle = MathF.PI / 3f;
    public const float FireballRadius = 4f;
    public const int FireballSharers = 4;
    public const int TwisterCount = 4;
    public const float TwisterReach = 1.25f;
    // From a real log: none goes off sooner after it shows, and players who stood in one until then walk away.
    public const float TwisterArming = 0.5f;
    public const float TwisterBlastRadius = 8f;
    public const float TwisterKnockback = 50f;
    // How wide the bots pass; wider than the reach so a frame's step never clips it.
    public const float TwisterAvoidRadius = 2f;
    public const float SlashingDownSeconds = 34f;

    // The orb's wait counts from the start of Generate. Wait and speed are timed off the same video.
    public const float OrbWait = 4.8f;
    public const float OrbSpeed = 5.5f;
    public const float OrbReach = 1.5f;
    public const float OrbBlastRadius = 8f;
    public const float NeurolinkRadius = 2f;
    public const float HypersensitivitySeconds = 16f;
    // The guides say 15y, which leaves out her hitbox (3.96).
    public const float FarHellDistance = 18f;

    // Tanks live through it, in a real log even with the slashing debuff still on them.
    public static List<int> PlummetVictims(Vector2?[] positions, Vector2 boss, Vector2 aim)
        => InCone(positions, boss, Vector2.Normalize(aim - boss), PlummetRange, PlummetHalfAngle)
            .Where(i => !((PartyRole)i).IsTank()).ToList();

    public static List<int> FireballVictims(Vector2?[] positions, int target)
    {
        if (positions[target] is not { } at) return [];
        var sharers = Within(positions, at, FireballRadius);
        return sharers.Count >= FireballSharers ? [] : sharers;
    }

    // The far baiter, or whoever each guide sends out in place of a marked one.
    public static PartyRole FireballSitOut(PartyRole baiter, PartyRole target, UcobStrat strat = UcobStrat.Minto)
        => target != baiter ? baiter
            : strat == UcobStrat.Tuuf && baiter != PartyRole.CasterDps ? PartyRole.CasterDps
            : baiter == PartyRole.PhysRangedDps ? PartyRole.ShieldHealer
            : PartyRole.PhysRangedDps;

    public static List<int> TwisterTargets(IEnumerable<int> order, Vector2?[] positions)
        => order.Where(i => positions[i] != null).Take(TwisterCount).ToList();

    public static int TwisterTrigger(Vector2?[] positions, Vector2 twister)
        => Within(positions, twister, TwisterReach).DefaultIfEmpty(-1).First();

    public static List<int> TwisterBlown(Vector2?[] positions, Vector2 twister, int victim)
        => Within(positions, twister, TwisterBlastRadius).Where(i => i != victim).ToList();

    // The first of the draw who stands far off; with nobody out there, the first of the draw.
    public static int FarHellTarget(IEnumerable<int> order, Vector2?[] positions, Vector2 boss)
        => order.Where(i => positions[i] != null)
            .OrderByDescending(i => Vector2.Distance(positions[i]!.Value, boss) > FarHellDistance).DefaultIfEmpty(-1).First();

    public static int OrbTouchedBy(Vector2?[] positions, Vector2 orb)
        => Within(positions, orb, OrbReach).OrderBy(i => Vector2.Distance(positions[i]!.Value, orb)).DefaultIfEmpty(-1).First();

    public static bool InNeurolink(Vector2 at, IEnumerable<Vector2> neurolinks)
        => neurolinks.Any(link => Vector2.Distance(link, at) <= NeurolinkRadius);

    // Whoever sets the orb off survives it, unless the last orb's debuff is still on them.
    public static List<int> OrbVictims(Vector2?[] positions, Vector2 orb, int touchedBy, bool hypersensitive)
        => Within(positions, orb, OrbBlastRadius).Where(i => i != touchedBy || hypersensitive).ToList();
}
