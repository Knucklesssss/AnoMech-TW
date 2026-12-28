using System;
using System.Numerics;
using static AnoMech.Scenarios.Ucob.UcobConstants;
using State = AnoMech.Scenarios.Ucob.P3.UcobHeavensfallState;

namespace AnoMech.Scenarios.Ucob.P3;

public sealed class UcobHeavensfallScenario() : UcobTrioScenario<State>("天地的三重奏", ActionId.HeavensfallTrio, name => new UcobHeavensfallAi(name))
{
    protected override State Roll(UcobOverrides overrides, UcobStrat strat) => new(overrides, strat);

    protected override void Timeline(UcobClock clock, UcobTrio trio, State state, bool bots)
    {
        clock.At(3.3f, () =>
        {
            foreach (var boss in Enum.GetValues<UcobBoss>()) trio.Show(boss, state.BossSpot(boss), Vector2.Zero);
        });
        clock.At(3.5f, () => trio.MarkDive(UcobBoss.Bahamut, state.BahamutTarget));
        clock.At(3.5f, () => trio.MarkDive(UcobBoss.Twintania, state.TwintaniaTarget));
        clock.At(3.5f, () => trio.AimDive(UcobBoss.Bahamut, state.BahamutTarget));
        clock.At(3.5f, () => trio.AimDive(UcobBoss.Twintania, state.TwintaniaTarget));
        clock.At(4.5f, () => trio.CastDive(UcobBoss.Bahamut));
        clock.At(4.5f, () => trio.CastDive(UcobBoss.Twintania));
        clock.At(8.5f, () => trio.LandDive(UcobBoss.Bahamut));
        clock.At(8.5f, () => trio.LandDive(UcobBoss.Twintania));
        clock.At(8.9f, trio.MarkTwisterSpots);
        clock.At(9.7f, () => trio.Hide(UcobBoss.Bahamut));
        clock.At(9.7f, () => trio.Hide(UcobBoss.Twintania));
        clock.At(9.8f, trio.SpawnTwisters);

        clock.At(10.5f, () => trio.CastTowers(state.Towers));
        clock.At(11.5f, () => trio.CastPuddles(state.PuddleTargets));
        clock.At(14.5f, trio.LandPuddles);
        clock.At(15.5f, trio.ClearTwisters);
        clock.At(16.1f, trio.Heavensfall);
        clock.At(18.5f, () => trio.LandTowers(state.Towers));

        clock.At(20f, () => trio.Show(UcobBoss.Twintania, state.BossSpot(UcobBoss.Twintania), Vector2.Zero));
        clock.At(20.1f, () => trio.CastBurst(state.Burst(0)));
        clock.At(21.7f, () => trio.DropNova(state.NovaTargets[0]));
        clock.At(22.1f, () => trio.CastBurst(state.Burst(1)));
        clock.At(22.6f, () => trio.CastBurst(state.Burst(2)));
        clock.At(23.1f, () => trio.LandBurst(state.Burst(0)));
        clock.At(23.1f, () => trio.CastBurst(state.Burst(3)));
        clock.At(23.3f, () => trio.DropNova(state.NovaTargets[1]));
        clock.At(23.6f, () => trio.CastBurst(state.Burst(4)));
        clock.At(24.1f, () => trio.CastBurst(state.Burst(5)));
        clock.At(24.6f, () => trio.CastBurst(state.Burst(6)));
        clock.At(24.9f, () => trio.DropNova(state.NovaTargets[2]));
        clock.At(25.1f, () => trio.LandBurst(state.Burst(1)));
        clock.At(25.1f, () => trio.CastBurst(state.Burst(7)));
        clock.At(25.6f, () => trio.LandBurst(state.Burst(2)));
        clock.At(25.8f, () => trio.MarkFireball(state.FireballTarget));
        clock.At(26.1f, () => trio.LandBurst(state.Burst(3)));
        clock.At(26.6f, () => trio.LandBurst(state.Burst(4)));
        clock.At(27.1f, () => trio.LandBurst(state.Burst(5)));
        clock.At(27.6f, () => trio.LandBurst(state.Burst(6)));
        clock.At(28.1f, () => trio.LandBurst(state.Burst(7)));

        clock.At(29.7f, () => trio.Return(Vector2.Zero));
        clock.At(29.8f, trio.CastGigaflare);
        clock.At(31f, () => trio.LandFireball(state.FireballTarget));
        clock.At(32.5f, () => trio.Hide(UcobBoss.Nael));
        clock.At(32.5f, () => trio.Hide(UcobBoss.Twintania));
        clock.At(45f, trio.FlareBreath);
        clock.At(47.1f, trio.FlareBreath);
        clock.At(49.2f, trio.FlareBreath);
    }
}
