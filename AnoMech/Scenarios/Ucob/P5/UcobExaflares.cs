using System.Collections.Generic;
using static AnoMech.Scenarios.Ucob.UcobConstants;

namespace AnoMech.Scenarios.Ucob.P5;

// The lanes that are burning, each keeping its own time from the moment its arrow went up.
public sealed class UcobExaflares(UcobStage stage)
{
    private sealed class Fire(UcobFlares set, float lane)
    {
        public readonly UcobFlares Set = set;
        public readonly float Lane = lane;
        public float Age;
        public int Bursts;
    }

    private readonly List<Fire> fires = [];

    // The gap before the second burst is longer than those after it.
    public static float BurstAt(int step) => step == 0 ? 3.97f : 5.58f + 1.476f * (step - 1);

    public void Light(UcobFlares set, int pair)
    {
        foreach (var lane in set.Pair(pair))
        {
            stage.CastFrom(set.Burst(lane, 0), set.Burst(lane, 1), ActionId.ExaflareFirst, seconds: BurstAt(0));
            fires.Add(new Fire(set, lane));
        }
    }

    public void Tick(float delta)
    {
        foreach (var fire in fires)
        {
            fire.Age += delta;
            if (fire.Age < BurstAt(fire.Bursts)) continue;
            var at = fire.Set.Burst(fire.Lane, fire.Bursts);
            if (fire.Bursts > 0) stage.CastFrom(at, at + fire.Set.Travel, ActionId.ExaflareRest);
            stage.Kill(UcobRules.Within(stage.Positions(), at, UcobP5Rules.FlareRadius), "被百京核爆炸到");
            fire.Bursts++;
        }
        fires.RemoveAll(fire => fire.Bursts == UcobFlares.Bursts);
    }
}
