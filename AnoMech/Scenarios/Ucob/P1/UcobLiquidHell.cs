using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Geometry;
using AnoMech.Core.Game.Party;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.Ucob.UcobConstants;

namespace AnoMech.Scenarios.Ucob.P1;

// Fire left where Liquid Hell's shots landed. A puddle shows, starts to burn, and goes out on its own.
public sealed class UcobLiquidHell(SimWorld world)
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
            if (before < UcobP1Rules.HellAppears && puddle.Age >= UcobP1Rules.HellAppears)
                puddle.Model = world.SpawnEventObject(new EventObjectSpawnConfig
                {
                    EObjId = EObjId.LiquidHell,
                    Placement = new Placement(new Vector3(puddle.At.X, 0f, puddle.At.Y), 0f),
                    TargetableStatus = 5,
                });
            if (puddle.Age < UcobP1Rules.HellBurns) continue;
            // Only now: bots still leaving a fresh puddle would be steered as if it were solid.
            puddle.Obstacle ??= world.Obstacles.Add(new CircleObstacle(puddle.At, UcobP1Rules.HellAvoidRadius));
            foreach (var victim in UcobP1Rules.HellVictims(positions, puddle.At))
                world.Party.Get((PartyRole)victim)?.Die("站在液體地獄的火圈裡");
            if (puddle.Age < UcobP1Rules.HellGone) continue;
            puddle.Model?.Despawn();
            world.Obstacles.Remove(puddle.Obstacle);
            live.Remove(puddle);
        }
    }
}
