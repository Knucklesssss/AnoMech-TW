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
        ai.Move(9.75f, () => Only(first, HellBait(Layout.FirstFrom, Layout.FirstTo, 2)), jitter: 0f);
        ai.Move(10.9f, () => Only(first, HellBait(Layout.FirstFrom, Layout.FirstTo, 3)), jitter: 0f);
        ai.Move(12.1f, () => Only(first, HellBait(Layout.FirstFrom, Layout.FirstTo, 4)), jitter: 0f);
        ai.Move(13.25f, () => Only(first, HellBait(Layout.FirstFrom, Layout.FirstTo, 5)), jitter: 0f);

        ai.Move(14.85f, () => Everyone(role => state.FirstOrbs.Contains(role) ? Marker1 : role == second ? Edge(Layout.FirstTo) : null));

        ai.Move(20.8f, () => Only(second, HellBait(Layout.FirstTo, Layout.SecondTo, 1)), jitter: 0f);
        ai.Move(21.95f, () => Only(second, HellBait(Layout.FirstTo, Layout.SecondTo, 2)), jitter: 0f);
        ai.Move(22.75f, () => Everyone(role => state.FirstOrbs.Contains(role) ? Layout.Home(state, role) : null));
        ai.Move(23.1f, () => Only(second, HellBait(Layout.FirstTo, Layout.SecondTo, 3)), jitter: 0f);
        ai.Move(24.3f, () => Only(second, HellBait(Layout.FirstTo, Layout.SecondTo, 4)), jitter: 0f);
        ai.Move(25.45f, () => Only(second, HellBait(Layout.FirstTo, Layout.SecondTo, 5)), jitter: 0f);

        ai.Move(33.3f, () => Everyone(role => Layout.AfterSwap(state, role)));
        ai.Move(37.2f, () => Everyone(role => state.SecondOrbs.Contains(role) ? Layout.SecondOrbWait(state) : null));
        ai.Move(42.9f, () => Everyone(role => Layout.AfterTwister(state, role)));
    }
}
