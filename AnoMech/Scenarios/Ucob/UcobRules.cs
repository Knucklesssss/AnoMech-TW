using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace AnoMech.Scenarios.Ucob;

// Who a shape covers. Positions are indexed by PartyRole; null is a dead or missing player.
public static class UcobRules
{
    public static IEnumerable<int> Living(Vector2?[] positions)
        => Enumerable.Range(0, positions.Length).Where(i => positions[i] != null);

    public static List<int> Within(Vector2?[] positions, Vector2 center, float radius)
        => Living(positions).Where(i => Vector2.Distance(positions[i]!.Value, center) <= radius).ToList();

    public static List<int> Beyond(Vector2?[] positions, Vector2 center, float radius)
        => Living(positions).Where(i => Vector2.Distance(positions[i]!.Value, center) > radius).ToList();

    public static List<int> InCone(Vector2?[] positions, Vector2 origin, Vector2 direction, float range, float halfAngle)
        => Living(positions).Where(i =>
        {
            var offset = positions[i]!.Value - origin;
            var distance = offset.Length();
            return distance <= range && Vector2.Dot(offset, direction) >= distance * MathF.Cos(halfAngle);
        }).ToList();

    public static List<int> InLane(Vector2?[] positions, Vector2 origin, Vector2 direction, float length, float halfWidth)
        => Living(positions).Where(i => LaneCovers(positions[i]!.Value, origin, direction, length, halfWidth)).ToList();

    public static bool LaneCovers(Vector2 at, Vector2 origin, Vector2 direction, float length, float halfWidth)
    {
        var offset = at - origin;
        var along = Vector2.Dot(offset, direction);
        return along >= 0f && along <= length && MathF.Abs(offset.X * direction.Y - offset.Y * direction.X) <= halfWidth;
    }

    // Everyone standing in a circle that is centred on somebody else.
    public static List<int> Overlapped(Vector2?[] positions, IEnumerable<int> targets, float radius)
        => targets.Where(t => positions[t] != null)
            .SelectMany(t => Within(positions, positions[t]!.Value, radius).Where(i => i != t))
            .Distinct().ToList();

    // Degrees run clockwise from south as the map is drawn: 90 is west, 180 north.
    public static Vector2 Polar(float radius, float degrees)
    {
        var angle = degrees * MathF.PI / 180f;
        return new Vector2(-MathF.Sin(angle), MathF.Cos(angle)) * radius;
    }

    public static Vector2 Turn(Vector2 v, float degrees)
        => Vector2.Transform(v, Matrix3x2.CreateRotation(degrees * MathF.PI / 180f));

    public static Vector2 Toward(Vector2 from, Vector2 to, float distance)
        => Vector2.DistanceSquared(from, to) < 1e-4f ? from : from + Vector2.Normalize(to - from) * distance;

    // The spot, or the nearest place that far from what is in the way.
    public static Vector2 ClearOf(Vector2 spot, Vector2 inTheWay, float distance)
        => Vector2.Distance(spot, inTheWay) >= distance ? spot : Toward(inTheWay, spot, distance);
}
