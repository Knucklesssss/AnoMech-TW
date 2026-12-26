using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.Ucob.P1.UcobP1Arena;
using static AnoMech.Scenarios.Ucob.P1.UcobP1Moves;
using Layout = AnoMech.Scenarios.Ucob.P1.UcobP1ThirdLayout;

namespace AnoMech.Scenarios.Ucob.P1;

public sealed class UcobP1ThirdAi : IScenarioAi<UcobP1State>
{
    public string Name => "攻略";

    public void Run(UcobP1State state, SimWorld world)
    {
        var ai = new AiManager(world);
        var far = state.FarBaiter;
        var chased = state.HellTarget;

        ai.Move(0.5f, () => Everyone(role => role == far ? Edge(Layout.BaitFrom) : Layout.Home(state, role)));

        ai.Move(8.5f, () => Only(far, HellBait(Layout.BaitFrom, Layout.BaitTo, 1)), jitter: 0f);
        ai.Move(9.7f, () => Only(far, HellBait(Layout.BaitFrom, Layout.BaitTo, 2)), jitter: 0f);
        ai.Move(10.9f, () => Only(far, HellBait(Layout.BaitFrom, Layout.BaitTo, 3)), jitter: 0f);
        ai.Move(12.1f, () => Only(far, HellBait(Layout.BaitFrom, Layout.BaitTo, 4)), jitter: 0f);
        ai.Move(13.3f, () => Only(far, HellBait(Layout.BaitFrom, Layout.BaitTo, 5)), jitter: 0f);

        ai.Move(14.7f, () => Everyone(role => Layout.Neurolink(state, state.FirstOrbs, role) ?? (role == far ? Layout.FarSpot : null)));

        ai.Move(19.9f, () => Everyone(role => WaitsOnAnOrb(role) || role.IsTank() || role == chased ? null : Layout.FireballSpot(state, role)));

        ai.Move(20.5f, () => Only(chased, Layout.HellRun(state, 0)), jitter: 0f);
        ai.Move(21.7f, () => Only(chased, Layout.HellRun(state, 1)), jitter: 0f);
        ai.Move(22.4f, () => Everyone(role => WaitsOnAnOrb(role) && role != chased ? Layout.FireballSpot(state, role) : null));
        ai.Move(22.9f, () => Only(chased, Layout.HellRun(state, 2)), jitter: 0f);
        ai.Move(24.1f, () => Only(chased, Layout.HellRun(state, 3)), jitter: 0f);
        ai.Move(25.3f, () => Only(chased, Layout.Stack));

        ai.Move(35.2f, () => Everyone(role => role.IsTank() ? Layout.Home(state, role) : Layout.SitsOut(state, role) && role != far ? Layout.Stack : null));
        ai.Move(40f, () => Everyone(role => Layout.Home(state, role)));

        ai.Move(43.9f, () => Everyone(role => Layout.Neurolink(state, state.SecondOrbs, role) is { } link ? WaitForTwister(link, Marker3) : null));
        ai.Move(49.4f, () => Everyone(role => Layout.AfterTwister(state, role)));

        bool WaitsOnAnOrb(PartyRole role) => role == far || state.FirstOrbs.Contains(role);
    }
}
