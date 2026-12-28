using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.Ucob.UcobMoves;

namespace AnoMech.Scenarios.Ucob.P3;

public sealed class UcobHeavensfallAi(string name) : IScenarioAi<UcobHeavensfallState>
{
    public string Name => name;

    public void Run(UcobHeavensfallState state, SimWorld world)
    {
        var clock = new UcobClock(world, UcobHeavensfallScenario.From);

        clock.Move(0f, () => Everyone(role => Group(Vector2.Zero, role)), jitter: 0f);
        clock.Move(3.6f, () => Everyone(role => state.SideSpot(role)));
        clock.Move(9f, () => Everyone(role => state.SideStep(role)), jitter: 0.1f);
        clock.Move(11.6f, () => Everyone(role => state.KnockbackSpot(role)), jitter: 0.2f);

        clock.Move(20.2f, () => Everyone(role => state.BesideFirstBurst(role)));
        clock.Move(21.8f, () => Everyone(role => state.CloserIn(role)), jitter: 0.1f);
        clock.Move(23.35f, () => Everyone(role => state.BehindFirstBurst(role)), jitter: 0.1f);
        clock.Move(25.15f, () => Everyone(role => state.FollowTheBursts(role)), jitter: 0.1f);
        clock.Move(28.2f, () => Everyone(role => Group(Vector2.Zero, role)));

        clock.Move(41.5f, () => Everyone(role => UcobP3Party.BeforeTrio(role)));
    }
}
