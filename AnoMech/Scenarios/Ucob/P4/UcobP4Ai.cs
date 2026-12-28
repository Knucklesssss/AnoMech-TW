using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.Ucob.UcobMoves;
using Layout = AnoMech.Scenarios.Ucob.P4.UcobP4Layout;

namespace AnoMech.Scenarios.Ucob.P4;

public sealed class UcobP4Ai(string name, float from) : IScenarioAi<UcobP4State>
{
    public string Name => name;

    public void Run(UcobP4State state, SimWorld world)
    {
        var clock = new UcobClock(world, from);
        var far = state.Twintania.FarBaiter;

        clock.Move(0.3f, () => Everyone(role => Layout.Pull(state, role)));
        clock.Move(5.5f, () => Everyone(role => Layout.Hold(state, role)));
        clock.Move(11.2f, () => Only(far, Layout.Bait(state, 1)), jitter: 0f);
        clock.Move(12.4f, () => Only(far, Layout.Bait(state, 2)), jitter: 0f);
        clock.Move(13.6f, () => Only(far, Layout.Bait(state, 3)), jitter: 0f);
        clock.Move(14.8f, () => Only(far, Layout.Bait(state, 4)), jitter: 0f);
        clock.Move(16f, () => Only(far, Layout.Bait(state, 5)), jitter: 0f);

        clock.Move(17.5f, () => Everyone(role => Layout.WaitForOrbs(state, role)), jitter: 0.2f);
        clock.Move(24.2f, () => Everyone(role => Layout.DodgeAfterOrbs(state, role)), jitter: 0.2f);
        clock.Move(26.5f, () => Everyone(role => role.IsTank() ? null : Layout.Answer(state, UcobNaelMove.IronChariot, role)));

        clock.Move(27.7f, () => Everyone(role => Answer(0, 0, role)));
        clock.Move(32.05f, () => Everyone(role => Answer(0, 1, role)));
        clock.Move(35.05f, () => Everyone(role => Answer(0, 2, role)));
        clock.Move(38.25f, () => Everyone(role => Layout.BeforeTwister(state, role)));
        clock.Move(41.3f, () => Everyone(role => Layout.AfterTwister(state, role)));
        clock.Move(42.7f, () => Everyone(role => Layout.Gather(state, role)));

        clock.Move(53f, () => Everyone(role => Layout.Hold(state, role)));
        clock.Move(60.5f, () => Everyone(role => Layout.Hold(state, role)));
        clock.Move(73.6f, () => Only(far, Layout.Bait(state, 1)), jitter: 0f);
        clock.Move(74.8f, () => Only(far, Layout.Bait(state, 2)), jitter: 0f);
        clock.Move(76f, () => Only(far, Layout.Bait(state, 3)), jitter: 0f);
        clock.Move(77.2f, () => Only(far, Layout.Bait(state, 4)), jitter: 0f);
        clock.Move(78.4f, () => Only(far, Layout.Bait(state, 5)), jitter: 0f);

        clock.Move(79.9f, () => Everyone(role => Layout.WaitForOrbs(state, role)), jitter: 0.2f);
        clock.Move(86.7f, () => Everyone(role => Layout.DodgeAfterOrbs(state, role)), jitter: 0.2f);
        clock.Move(89.1f, () => Everyone(role => role.IsTank() ? null : Layout.Answer(state, UcobNaelMove.IronChariot, role)));

        clock.Move(90.3f, () => Everyone(role => Answer(1, 0, role)));
        clock.Move(94.65f, () => Everyone(role => Answer(1, 1, role)));
        clock.Move(97.65f, () => Everyone(role => Answer(1, 2, role)));
        clock.Move(100.85f, () => Everyone(role => Layout.BeforeTwister(state, role)));
        clock.Move(103.8f, () => Everyone(role => Layout.AfterTwister(state, role)));
        clock.Move(105.2f, () => Everyone(role => Layout.Gather(state, role)));

        clock.Move(110f, () => Everyone(role => role.IsTank() ? Layout.Hold(state, role) : null));

        Vector2 Answer(int round, int move, PartyRole role) => Layout.Answer(state, state.Quotes[round].Moves[move], role);
    }
}
