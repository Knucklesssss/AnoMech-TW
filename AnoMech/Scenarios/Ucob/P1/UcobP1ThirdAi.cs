using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.Ucob.P1.UcobP1Arena;
using static AnoMech.Scenarios.Ucob.UcobMoves;
using Layout = AnoMech.Scenarios.Ucob.P1.UcobP1ThirdLayout;

namespace AnoMech.Scenarios.Ucob.P1;

public sealed class UcobP1ThirdAi(string name) : IScenarioAi<UcobP1State>
{
    public string Name => name;

    public void Run(UcobP1State state, SimWorld world)
    {
        var ai = new AiManager(world);
        var far = state.FarBaiter;
        var chased = state.HellTarget;

        ai.Move(0.5f, () => Everyone(role => role == far ? Edge(Layout.BaitFrom) : Layout.Home(state, role)));

        ai.Move(8.5f, () => Only(far, HellBait(Layout.BaitFrom, Layout.BaitTo, 1)), jitter: 0f);
        ai.Move(9.65f, () => Only(far, HellBait(Layout.BaitFrom, Layout.BaitTo, 2)), jitter: 0f);
        ai.Move(10.8f, () => Only(far, HellBait(Layout.BaitFrom, Layout.BaitTo, 3)), jitter: 0f);
        ai.Move(12f, () => Only(far, HellBait(Layout.BaitFrom, Layout.BaitTo, 4)), jitter: 0f);
        ai.Move(13.15f, () => Only(far, HellBait(Layout.BaitFrom, Layout.BaitTo, 5)), jitter: 0f);

        ai.Move(14.75f, () => Everyone(role => Layout.FirstOrbSpot(state, role) ?? (role == far ? Layout.AfterBait(state) : null)));

        ai.Move(20.1f, () => Everyone(role => WaitsOnAnOrb(role) || role.IsTank() || role == chased ? null : Layout.FireballSpot(state, role)));

        ai.Move(20.7f, () => Only(chased, Layout.HellRun(state, 0)), jitter: 0f);
        ai.Move(state.FirstOrbs.Contains(chased) ? 22.1f : 21.85f, () => Only(chased, Layout.HellRun(state, 1)), jitter: 0f);
        if (far != chased && !state.FirstOrbs.Contains(far))
            ai.Move(Layout.WaitsNearby(state) ? 20.1f : 22.2f, () => Only(far, Layout.FireballSpot(state, far)));
        ai.Move(22.55f, () => Everyone(role => state.FirstOrbs.Contains(role) && role != chased ? Layout.FireballSpot(state, role) : null));
        ai.Move(23f, () => Only(chased, Layout.HellRun(state, 2)), jitter: 0f);
        ai.Move(24.2f, () => Only(chased, Layout.HellRun(state, 3)), jitter: 0f);
        ai.Move(25.35f, () => Only(chased, Layout.AfterHellRun(state)));

        if (state.Strat == UcobStrat.Tuuf)
        {
            ai.Move(22.55f, () => Everyone(role => role.IsTank() && role != chased ? Layout.Stack : null));
            ai.Move(28.1f, () => Everyone(role => role == chased ? Layout.Stack : role.IsTank() ? Layout.Home(state, role) : null));
        }

        ai.Move(35.5f, () => Everyone(role => role.IsTank() ? Layout.Home(state, role) : Layout.SitsOut(state, role) && role != far ? Layout.Stack : null));
        ai.Move(40.5f, () => Everyone(role => Layout.Home(state, role)));

        ai.Move(44.5f, () => Everyone(role => Layout.Neurolink(state, state.SecondOrbs, role) is { } link ? Layout.SecondOrbWait(state, link) : null));
        ai.Move(50.1f, () => Everyone(role => Layout.AfterTwister(state, role)));

        bool WaitsOnAnOrb(PartyRole role) => role == far || state.FirstOrbs.Contains(role);
    }
}
