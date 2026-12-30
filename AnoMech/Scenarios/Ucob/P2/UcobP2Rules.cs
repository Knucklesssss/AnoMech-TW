using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace AnoMech.Scenarios.Ucob.P2;

public static class UcobP2Rules
{
    public const float KnockbackFromCenter = 11f;
    public const float ConeReach = 26f;
    public const float ConeHalfAngle = MathF.PI / 16f;
    public const float StreamRadius = 4f;
    public const float LunarDiveRadius = 5f;
    public const float FireRadius = 4f;
    public const float FireIceSeconds = 60f;
    public const float LightningRadius = 5f;
    public const float LightningSeconds = 5f;
    public const float WingsRadius = 4f;
    public const float CleanseRadius = 1f;
    public const float LaneLength = 52f;
    public const float LaneHalfWidth = 10f;
    public const float LaneKnockback = 50f;
    // Measured off minto's P2 video: three of them hover between 21 and 25.
    public const float DragonDistance = 24f;

    public static readonly IReadOnlyList<float> DoomSeconds = [6f, 10f, 16f];

    // In the phase's own seconds: when the main tank has her in the first place, and when Ravensbeak lands.
    public const float MainTankTakesNael = 24.6f;
    public const float FirstTankSwap = 132.4f;
    public const float SecondTankSwap = 199.4f;

    // The pillar's eight cones; the second wave fills the gaps of the first.
    public static IEnumerable<Vector2> ConeDirections(int wave)
        => Enumerable.Range(0, 8).Select(i => UcobRules.Polar(1f, i * 45f + wave * 22.5f));

    public static List<int> ConeVictims(Vector2?[] positions, int wave)
        => ConeDirections(wave).SelectMany(direction => UcobRules.InCone(positions, Vector2.Zero, direction, ConeReach, ConeHalfAngle)).Distinct().ToList();

    // Compass spot 0 is north, counted clockwise.
    public static Vector2 DragonSpot(int compass) => UcobRules.Polar(DragonDistance, 180f + compass * 45f);
}
