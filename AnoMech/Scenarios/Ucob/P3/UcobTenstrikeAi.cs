using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.Ucob.UcobMoves;

namespace AnoMech.Scenarios.Ucob.P3;

public sealed class UcobTenstrikeAi(string name) : IScenarioAi<UcobTenstrikeState>
{
    public string Name => name;

    public void Run(UcobTenstrikeState state, SimWorld world)
    {
        var clock = new UcobClock(world, UcobTenstrikeScenario.From);

        clock.Move(2.2f, () => Everyone(role => state.StartSpot(role)));
        clock.Move(4.6f, () => Everyone(role => state.AfterMarks(role)), jitter: 0.2f);
        clock.Move(11.35f, () => Everyone(state.RunPastTheLink), jitter: 0.1f);
        clock.Move(12.35f, () => Everyone(state.StepIntoLink), jitter: 0.2f);

        clock.Move(15.5f, () => Everyone(role => Group(Vector2.Zero, role)));
        clock.Move(16.8f, () => Everyone(state.FirstShakerSpot));
        clock.Move(21.6f, () => Everyone(state.SecondShakerSpot));
        clock.Move(26.6f, () => Everyone(role => Group(Vector2.Zero, role)));
        clock.Move(35.5f, () => Everyone(role => UcobP3Party.BeforeTrio(role)));
    }
}
