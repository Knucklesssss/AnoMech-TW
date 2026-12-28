using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Geometry;
using AnoMech.Core.Game.Party;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.Ucob.UcobConstants;

namespace AnoMech.Scenarios.Ucob.P1;

// Twisters left where the marked players stood. The first player to walk into one sets it off and it is
// gone; bots steer around the rest.
public sealed class UcobTwisters(UcobStage stage)
{
    private readonly List<(Vector2 At, SimEventObject? Model, IObstacle Obstacle)> live = [];

    public void Spawn(IEnumerable<Vector2> spots)
    {
        foreach (var spot in spots)
            live.Add((spot,
                stage.Object(EObjId.Twister, spot, state: 4),
                stage.World.Obstacles.Add(new CircleObstacle(spot, UcobP1Rules.TwisterAvoidRadius))));
    }

    public void SetOffSteppedInto(Vector2?[] positions)
    {
        foreach (var twister in live.ToList())
        {
            var victim = UcobP1Rules.TwisterTrigger(positions, twister.At);
            if (victim < 0) continue;
            stage.CastFrom(twister.At, twister.At, ActionId.TwisterHit);
            foreach (var blown in UcobP1Rules.TwisterBlown(positions, twister.At, victim))
                (stage.Member((PartyRole)blown) as ISimPartyMember)?.Knockback(UcobStage.Flat3(twister.At), UcobP1Rules.TwisterKnockback);
            stage.Member((PartyRole)victim)?.Die("踩到旋風");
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
        stage.World.Obstacles.Remove(twister.Obstacle);
        live.Remove(twister);
    }
}
