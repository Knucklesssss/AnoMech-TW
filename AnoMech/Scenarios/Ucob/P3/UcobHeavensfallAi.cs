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
        clock.Move(4.4f, () => Everyone(role => state.SideSpot(role)));
        clock.Move(8.9f, () => Everyone(role => state.SideStep(role)), jitter: 0.1f);
        clock.Move(11.5f, () => Everyone(role => state.KnockbackSpot(role)), jitter: 0.2f);

        clock.Move(20.1f, () => Everyone(role => state.BesideFirstBurst(role)));
        clock.Move(21.7f, () => Everyone(role => state.CloserIn(role)), jitter: 0.1f);
        clock.Move(23.15f, () => Everyone(role => state.BehindFirstBurst(role)), jitter: 0.1f);
        clock.Move(25.05f, () => Everyone(role => state.FollowTheBursts(role)), jitter: 0.1f);
        clock.Move(28.3f, () => Everyone(role => Group(Vector2.Zero, role)));

        clock.Move(41.5f, () => Everyone(role => UcobP3Party.BeforeTrio(role)));
        clock.Move(16.6f, () => Everyone(role => state.TowerSpot(role)));
    }
}
