using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Geometry;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.Ucob.UcobConstants;

namespace AnoMech.Scenarios.Ucob;

// Seconds count from the hit that leaves the puddle. Bots keep AvoidRadius away once it burns, or already from AvoidedFrom on.
public sealed record UcobPuddleKind(uint EObj, float Appears, float Burns, float Gone, float Radius, float AvoidRadius, string Cause,
    float? AvoidedFrom = null)
{
    // Timed off two real logs, 1801 puddles: Burns is when the first of those standing inside got its debuff. Only the fire's
    // Gone is off a clear video on the TC client, as its object stays on for a while after it stops burning.
    public static readonly UcobPuddleKind LiquidHell = new(EObjId.LiquidHell, 0.9f, 3.1f, 13.3f, 6f, 6.5f, "站在液體地獄的火圈裡", AvoidedFrom: 1.8f);
    public static readonly UcobPuddleKind Hypernova = new(EObjId.Hypernova, 1f, 3.2f, 16f, 5f, 5.5f, "站在超新星的圈裡", AvoidedFrom: 2f);
    public static readonly UcobPuddleKind EarthShaker = new(EObjId.EarthShaker, 1f, 3.1f, 12.9f, 4f, 4.5f, "站在大地搖動的岩漿圈裡", AvoidedFrom: 1.6f);
}

// A puddle shows, starts to burn, and goes out on its own.
public sealed class UcobPuddles(UcobStage stage, UcobPuddleKind kind)
{
    private sealed class Puddle(Vector2 at)
    {
        public readonly Vector2 At = at;
        public float Age;
        public SimEventObject? Model;
        public IObstacle? Obstacle;
    }

    private readonly List<Puddle> live = [];

    public void Drop(Vector2 at) => live.Add(new Puddle(at));

    public void Tick(float delta, Vector2?[] positions)
    {
        foreach (var puddle in live.ToList())
        {
            var before = puddle.Age;
            puddle.Age += delta;
            if (before < kind.Appears && puddle.Age >= kind.Appears) puddle.Model = stage.Object(kind.EObj, puddle.At);
            // Not sooner: bots still leaving a fresh puddle would be steered as if it were solid.
            if (puddle.Age >= (kind.AvoidedFrom ?? kind.Burns)) puddle.Obstacle ??= stage.World.Obstacles.Add(new CircleObstacle(puddle.At, kind.AvoidRadius));
            if (puddle.Age < kind.Burns) continue;
            stage.Kill(UcobRules.Within(positions, puddle.At, kind.Radius), kind.Cause);
            if (puddle.Age >= kind.Gone) Remove(puddle);
        }
    }

    public void Clear()
    {
        foreach (var puddle in live.ToList()) Remove(puddle);
    }

    private void Remove(Puddle puddle)
    {
        puddle.Model?.Despawn();
        if (puddle.Obstacle != null) stage.World.Obstacles.Remove(puddle.Obstacle);
        live.Remove(puddle);
    }
}
