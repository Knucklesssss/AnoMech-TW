using static AnoMech.Scenarios.Ucob.UcobConstants;
using State = AnoMech.Scenarios.Ucob.P3.UcobQuickmarchState;

namespace AnoMech.Scenarios.Ucob.P3;

public sealed class UcobQuickmarchScenario() : UcobTrioScenario<State>("進軍的三重奏", ActionId.QuickmarchTrio, name => new UcobQuickmarchAi(name))
{
    private static readonly UcobBoss[] Bosses = [UcobBoss.Bahamut, UcobBoss.Nael, UcobBoss.Twintania];

    protected override State Roll(UcobOverrides overrides, UcobStrat strat) => new(overrides, strat);

    protected override void Timeline(UcobClock clock, UcobTrio trio, State state, bool bots)
    {
        clock.At(3.3f, () => ForEachBoss(boss => trio.Show(boss, state.BossSpot(boss), state.South(state.BossSpot(boss)))));
        clock.At(4.4f, () => ForEachBoss(boss => trio.AimDive(boss, state.South(state.BossSpot(boss)))));
        clock.At(4.4f, () => ForEachBoss(trio.CastDive));
        clock.At(8.4f, () => ForEachBoss(trio.LandDive));
        clock.At(9.3f, trio.SpawnTwisters);
        clock.At(9.6f, () => ForEachBoss(trio.Hide));

        clock.At(11.3f, () => trio.MarkStack(State.StackTargets));
        clock.At(11.4f, () => trio.CastPuddles(state.PuddleTargets));
        clock.At(12.4f, () => trio.LandSpread(state.SpreadTargets));
        clock.At(13.6f, () => trio.Return(System.Numerics.Vector2.Zero));
        clock.At(13.6f, () => trio.MarkShakers(State.ShakerTargets));
        clock.At(14.4f, trio.LandPuddles);
        clock.At(14.7f, () => trio.TetherWings(state.WingTargets));
        clock.At(16.3f, trio.ClearTwisters);
        clock.At(16.4f, () => trio.LandStack(State.StackTargets));
        clock.At(18.7f, () => trio.LandShakers(State.ShakerTargets));
        clock.At(20.8f, trio.CastWings);
        clock.At(21.95f, trio.LandWings);
        clock.At(24.9f, trio.FlareBreath);
        clock.At(29f, trio.CastFlatten);
    }

    private static void ForEachBoss(System.Action<UcobBoss> act)
    {
        foreach (var boss in Bosses) act(boss);
    }
}
