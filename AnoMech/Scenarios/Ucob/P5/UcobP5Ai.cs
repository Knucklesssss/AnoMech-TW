using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.SimObjects;
using static AnoMech.Core.Game.Party.PartyRole;
using static AnoMech.Scenarios.Ucob.UcobMoves;
using Layout = AnoMech.Scenarios.Ucob.P5.UcobP5Layout;

namespace AnoMech.Scenarios.Ucob.P5;

public sealed class UcobP5Ai(string name, float from) : IScenarioAi<UcobP5State>
{
    public string Name => name;

    public void Run(UcobP5State state, SimWorld world)
    {
        var clock = new UcobClock(world, from);

        clock.Move(6.5f, () => Everyone(role => Layout.Buster(state, 0, role, MainTank, OffTank)));
        clock.Move(15.8f, () => Everyone(role => Layout.Gather(role)));

        clock.Move(23.1f, () => Everyone(role => Layout.BesideLane(state, 0, 1, role)), jitter: 0f);
        clock.Move(26.1f, () => Everyone(role => Layout.BesideLane(state, 0, 2, role)), jitter: 0f);
        clock.Move(28.25f, () => Everyone(role => Layout.IntoLane(state, 0, 1, role)), jitter: 0f);
        clock.Move(31.25f, () => Everyone(role => Layout.IntoLane(state, 0, 2, role)), jitter: 0f);
        clock.Move(33.1f, () => Everyone(role => state.Tuuf ? null : Layout.FollowFire(state, 0, role)));

        clock.Move(40.2f, () => Everyone(role => Layout.Buster(state, 1, role, state.SecondBuster)));
        clock.Move(48.6f, () => Everyone(role => Layout.SecondStack(state, role)));
        clock.Move(62.3f, () => Everyone(role => state.Tuuf ? Layout.Gather(role) : null));

        clock.Move(71.9f, () => Everyone(role => Layout.BesideLane(state, 1, 1, role)), jitter: 0f);
        clock.Move(74.9f, () => Everyone(role => Layout.BesideLane(state, 1, 2, role)), jitter: 0f);
        clock.Move(77.05f, () => Everyone(role => Layout.IntoLane(state, 1, 1, role)), jitter: 0f);
        clock.Move(80.05f, () => Everyone(role => Layout.IntoLane(state, 1, 2, role)), jitter: 0f);

        clock.Move(95.2f, () => Everyone(role => Layout.Buster(state, 2, role, state.ThirdBuster)));
        clock.Move(112.6f, () => Everyone(role => Layout.Gather(role)));

        clock.Move(121.6f, () => Everyone(role => Layout.BesideLane(state, 2, 1, role)), jitter: 0f);
        clock.Move(124.6f, () => Everyone(role => Layout.BesideLane(state, 2, 2, role)), jitter: 0f);
        clock.Move(126.75f, () => Everyone(role => Layout.IntoLane(state, 2, 1, role)), jitter: 0f);
        clock.Move(129.75f, () => Everyone(role => Layout.IntoLane(state, 2, 2, role)), jitter: 0f);

        clock.Move(144.9f, () => Everyone(role => Layout.Buster(state, 3, role, MainTank, OffTank)));
        clock.Move(163.4f, () => Everyone(role => Layout.Gather(role)));

        clock.Move(172.4f, () => Everyone(role => Layout.BesideLane(state, 3, 1, role)), jitter: 0f);
        clock.Move(175.4f, () => Everyone(role => Layout.BesideLane(state, 3, 2, role)), jitter: 0f);
        clock.Move(177.55f, () => Everyone(role => Layout.IntoLane(state, 3, 1, role)), jitter: 0f);
        clock.Move(180.55f, () => Everyone(role => Layout.IntoLane(state, 3, 2, role)), jitter: 0f);

        clock.Move(195.6f, () => Everyone(role => Layout.Gather(role)));
    }
}
