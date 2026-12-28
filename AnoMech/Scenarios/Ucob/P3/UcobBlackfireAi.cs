using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.Ucob.UcobMoves;

namespace AnoMech.Scenarios.Ucob.P3;

public sealed class UcobBlackfireAi(string name) : IScenarioAi<UcobBlackfireState>
{
    public string Name => name;

    public void Run(UcobBlackfireState state, SimWorld world)
    {
        var clock = new UcobClock(world, UcobBlackfireScenario.From);

        clock.Move(0f, () => Everyone(role => Group(Vector2.Zero, role)), jitter: 0f);
        clock.Move(4.45f, () => Everyone(role => state.InColumn(1, role)), jitter: 0.1f);
        clock.Move(5.65f, () => Everyone(role => state.InColumn(2, role)), jitter: 0.1f);
        clock.Move(6.75f, () => Everyone(role => state.InColumn(3, role)), jitter: 0.1f);
        clock.Move(7.95f, () => Everyone(role => state.InColumn(4, role)), jitter: 0.1f);
        clock.Move(9.15f, () => Everyone(role => state.OffTheColumn(role)), jitter: 0.2f);
        clock.Move(9.95f, () => Everyone(role => state.DownTheSide(role)));

        clock.Move(11.5f, () => Everyone(role => state.CrossOver(role, 0) ?? state.WaitSpot(role)));
        clock.Move(13.8f, () => Everyone(role => state.CrossOver(role, 1)), jitter: 0.1f);
        clock.Move(14.8f, () => Everyone(role => state.CrossOver(role, 2)), jitter: 0.1f);
        clock.Move(14.7f, () => Everyone(role => role == state.NovaTargets[0] ? state.TowerSpot(role) : null));
        clock.Move(16.2f, () => Everyone(state.TowerSpot));
        clock.Move(17.9f, () => Everyone(role => state.IsSoaker(role) ? null : state.BehindBahamut(role)));
        clock.Move(18.5f, () => Everyone(state.BetweenTowers));
        clock.Move(19.5f, () => Everyone(role => state.BehindBahamut(role)));
        clock.Move(23f, () => Only(PartyRole.MainTank, state.TankSpot));
    }
}
