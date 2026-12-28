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
        clock.At(8.9f, trio.MarkTwisterSpots);
        clock.At(9.6f, () => ForEachBoss(trio.Hide));
        clock.At(9.8f, trio.SpawnTwisters);

        clock.At(11.4f, () => trio.MarkStack(State.StackTargets));
        clock.At(11.5f, () => trio.CastPuddles(state.PuddleTargets));
        clock.At(12.5f, () => trio.LandSpread(state.SpreadTargets));
        clock.At(13.7f, () => trio.Return(System.Numerics.Vector2.Zero));
        clock.At(13.7f, () => trio.MarkShakers(State.ShakerTargets));
        clock.At(14.5f, trio.LandPuddles);
        clock.At(14.8f, () => trio.TetherWings(state.WingTargets));
        clock.At(15.5f, trio.ClearTwisters);
        clock.At(16.5f, () => trio.LandStack(State.StackTargets));
        clock.At(18.8f, () => trio.LandShakers(State.ShakerTargets));
        clock.At(22.1f, trio.LandWings);
        clock.At(24.9f, trio.FlareBreath);
        clock.At(29f, trio.CastFlatten);
    }

    private static void ForEachBoss(System.Action<UcobBoss> act)
    {
        foreach (var boss in Bosses) act(boss);
    }
}
