using System.Linq;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.Ucob.P1.UcobP1Arena;
using static AnoMech.Scenarios.Ucob.UcobMoves;
using Layout = AnoMech.Scenarios.Ucob.P1.UcobP1SecondLayout;

namespace AnoMech.Scenarios.Ucob.P1;

public sealed class UcobP1SecondAi(string name) : IScenarioAi<UcobP1State>
{
    public string Name => name;

    public void Run(UcobP1State state, SimWorld world)
    {
        var ai = new AiManager(world);
        var first = Layout.FirstBaiter(state);
        var second = Layout.SecondBaiter(state);

        ai.Move(0.5f, () => Everyone(role => role == first ? Edge(Layout.FirstFrom) : Layout.Home(state, role)));

        ai.Move(8.6f, () => Only(first, HellBait(Layout.FirstFrom, Layout.FirstTo, 1)), jitter: 0f);
        ai.Move(9.8f, () => Only(first, HellBait(Layout.FirstFrom, Layout.FirstTo, 2)), jitter: 0f);
        ai.Move(11f, () => Only(first, HellBait(Layout.FirstFrom, Layout.FirstTo, 3)), jitter: 0f);
        ai.Move(12.2f, () => Only(first, HellBait(Layout.FirstFrom, Layout.FirstTo, 4)), jitter: 0f);
        ai.Move(13.4f, () => Only(first, HellBait(Layout.FirstFrom, Layout.FirstTo, 5)), jitter: 0f);

        ai.Move(14.8f, () => Everyone(role => state.FirstOrbs.Contains(role) ? Marker1 : role == second ? Edge(Layout.FirstTo) : null));

        ai.Move(20.7f, () => Only(second, HellBait(Layout.FirstTo, Layout.SecondTo, 1)), jitter: 0f);
        ai.Move(21.9f, () => Only(second, HellBait(Layout.FirstTo, Layout.SecondTo, 2)), jitter: 0f);
        ai.Move(22.7f, () => Everyone(role => state.FirstOrbs.Contains(role) ? Layout.Home(state, role) : null));
        ai.Move(23.1f, () => Only(second, HellBait(Layout.FirstTo, Layout.SecondTo, 3)), jitter: 0f);
        ai.Move(24.3f, () => Only(second, HellBait(Layout.FirstTo, Layout.SecondTo, 4)), jitter: 0f);
        ai.Move(25.5f, () => Only(second, HellBait(Layout.FirstTo, Layout.SecondTo, 5)), jitter: 0f);

        ai.Move(33f, () => Everyone(role => Layout.AfterSwap(state, role)));
        ai.Move(36.8f, () => Everyone(role => state.SecondOrbs.Contains(role) ? Layout.SecondOrbWait(state) : null));
        ai.Move(42.3f, () => Everyone(role => Layout.AfterTwister(state, role)));
    }
}
