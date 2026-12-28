using System;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.SimObjects;

namespace AnoMech.Scenarios.Ucob;

// A phase has one timeline, written in the phase's own seconds; a scenario may join it part-way through.
public sealed class UcobClock(SimWorld world, float from = 0f)
{
    private readonly AiManager ai = new(world);

    public void At(float time, Action action)
    {
        if (time >= from) world.Events.Add(time - from, action);
    }

    public void Move(float time, Func<IAiMove> positions, float jitter = 0.3f)
    {
        if (time >= from) ai.Move(time - from, positions, jitter);
    }
}
