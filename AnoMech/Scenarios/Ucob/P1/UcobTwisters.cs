using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Geometry;
using AnoMech.Core.Game.Party;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.Ucob.UcobConstants;

namespace AnoMech.Scenarios.Ucob.P1;

// Twisters left where the marked players stood. The first player to walk into one sets it off and it is
// gone; bots steer around the rest.
public sealed class UcobTwisters(SimWorld world, SimEnemy? helper)
{
    private readonly List<(Vector2 At, SimEventObject? Model, IObstacle Obstacle)> live = [];

    public void Spawn(IEnumerable<Vector2> spots)
    {
        foreach (var spot in spots)
            live.Add((spot,
                world.SpawnEventObject(new EventObjectSpawnConfig
                {
                    EObjId = EObjId.Twister,
                    Placement = new Placement(Flat3(spot), 0f),
                    TargetableStatus = 5,
                    TimelineState = 4,
                }),
                world.Obstacles.Add(new CircleObstacle(spot, UcobP1Rules.TwisterAvoidRadius))));
    }

    public void SetOffSteppedInto(Vector2?[] positions)
    {
        foreach (var twister in live.ToList())
        {
            var victim = UcobP1Rules.TwisterTrigger(positions, twister.At);
            if (victim < 0) continue;
            helper?.SetPosition(new Placement(Flat3(twister.At), 0f));
            helper?.Cast(ActionId.TwisterHit, targetLocation: Flat3(twister.At), castSeconds: 0f);
            foreach (var blown in UcobP1Rules.TwisterBlown(positions, twister.At, victim))
                (world.Party.Get((PartyRole)blown) as ISimPartyMember)?.Knockback(Flat3(twister.At), UcobP1Rules.TwisterKnockback);
            world.Party.Get((PartyRole)victim)?.Die("踩到旋風");
            Remove(twister);
        }
    }

    public void Clear()
    {
        foreach (var twister in live.ToList()) Remove(twister);
    }

    private void Remove((Vector2 At, SimEventObject? Model, IObstacle Obstacle) twister)
    {
        twister.Model?.Despawn();
        world.Obstacles.Remove(twister.Obstacle);
        live.Remove(twister);
    }

    private static Vector3 Flat3(Vector2 v) => new(v.X, 0f, v.Y);
}
