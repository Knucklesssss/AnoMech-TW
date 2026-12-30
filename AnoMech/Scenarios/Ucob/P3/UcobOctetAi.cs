using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.Ucob.UcobMoves;

namespace AnoMech.Scenarios.Ucob.P3;

public sealed class UcobOctetAi(string name) : IScenarioAi<UcobOctetState>
{
    public string Name => name;

    public void Run(UcobOctetState state, SimWorld world)
    {
        var clock = new UcobClock(world, UcobOctetScenario.From);

        clock.Move(0f, () => Everyone(role => Group(Vector2.Zero, role)), jitter: 0.1f);
        clock.Move(8.5f, () => Everyone(role => state.RunSpot(0f, role)), jitter: 0f);

        clock.Move(13.9f, () => Everyone(role => state.RunSpot(1f, role)), jitter: 0f);
        clock.Move(14.9f, () => Everyone(role => state.RunSpot(2f, role)), jitter: 0f);
        clock.Move(15.9f, () => Everyone(role => state.RunSpot(3f, role)), jitter: 0f);
        clock.Move(16.9f, () => Everyone(role => state.RunSpot(4f, role)), jitter: 0f);
        clock.Move(17.9f, () => Everyone(role => state.RunSpot(5f, role)), jitter: 0f);
        clock.Move(18.9f, () => Everyone(role => state.RunSpot(6f, role)), jitter: 0f);
        clock.Move(19.9f, () => Everyone(role => state.RunSpot(7f, role)), jitter: 0f);
        clock.Move(20.9f, () => Everyone(role => state.RunSpot(8f, role)), jitter: 0f);
        clock.Move(21.9f, () => Everyone(role => state.RunSpot(9f, role)), jitter: 0f);
        clock.Move(22.9f, () => Everyone(role => state.RunSpot(10f, role)), jitter: 0f);
        clock.Move(23.9f, () => Everyone(role => state.RunSpot(11f, role)), jitter: 0f);
        clock.Move(24.9f, () => Everyone(role => state.RunSpot(12f, role)), jitter: 0f);

        clock.Move(25.45f, () => Everyone(role => Group(Vector2.Zero, role)));

        clock.Move(29.8f, () => Only(state.Baiter, state.BaitSpot(marked: false)));
        clock.Move(31.6f, () => Everyone(role => state.TowerSpot(role)), jitter: 0.1f);
        clock.Move(34.6f, () => Only(state.Baiter, state.BaitSpot(marked: true)));
        clock.Move(39.25f, () => Everyone(role => role == state.Baiter
            ? state.BaitSpot(marked: true, twister: true)
            : state.TowerSpot(role, twister: true) ?? Group(Vector2.Zero, role, radius: 5.5f)), jitter: 0f);
    }
}
