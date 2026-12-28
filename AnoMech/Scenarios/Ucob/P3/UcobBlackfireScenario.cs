using System.Numerics;
using static AnoMech.Scenarios.Ucob.UcobConstants;
using State = AnoMech.Scenarios.Ucob.P3.UcobBlackfireState;

namespace AnoMech.Scenarios.Ucob.P3;

public sealed class UcobBlackfireScenario() : UcobTrioScenario<State>("黑炎的三重奏", ActionId.BlackfireTrio, name => new UcobBlackfireAi(name))
{
    protected override State Roll(UcobOverrides overrides, UcobStrat strat) => new(overrides, strat);

    protected override void Timeline(UcobClock clock, UcobTrio trio, State state, bool bots)
    {
        clock.At(3.3f, () => trio.Show(UcobBoss.Nael, state.BossSpot(UcobBoss.Nael), Vector2.Zero));
        clock.At(3.3f, () => trio.Show(UcobBoss.Twintania, state.BossSpot(UcobBoss.Twintania), Vector2.Zero));
        clock.At(3.3f, () => trio.Show(UcobBoss.Bahamut, state.BossSpot(UcobBoss.Bahamut), Vector2.Zero));
        clock.At(3.5f, () => trio.MarkDive(UcobBoss.Bahamut, state.DiveTarget));
        clock.At(3.5f, () => trio.AimDive(UcobBoss.Bahamut, state.DiveTarget));

        clock.At(4.4f, () => trio.ShootHell(state.HellTargets[0]));
        clock.At(4.5f, () => trio.CastDive(UcobBoss.Bahamut));
        clock.At(5.6f, () => trio.ShootHell(state.HellTargets[1]));
        clock.At(6.7f, () => trio.ShootHell(state.HellTargets[2]));
        clock.At(7.4f, () => trio.Nael.Do(UcobNaelMove.ThermionicBeam, state.BeamOrder));
        clock.At(7.9f, () => trio.ShootHell(state.HellTargets[3]));
        clock.At(8.5f, () => trio.LandDive(UcobBoss.Bahamut));
        clock.At(9.1f, () => trio.ShootHell(state.HellTargets[4]));
        clock.At(9.7f, () => trio.Hide(UcobBoss.Bahamut));

        clock.At(10.4f, () => trio.CastTowers(state.Towers));
        clock.At(11.3f, () => trio.MarkStack(state.StackTargets));
        clock.At(11.5f, () => trio.Hide(UcobBoss.Twintania));
        clock.At(14.5f, () => trio.DropNova(state.NovaTargets[0]));
        clock.At(16.1f, () => trio.DropNova(state.NovaTargets[1]));
        clock.At(16.4f, () => trio.LandStack(state.StackTargets));
        clock.At(17.8f, () => trio.DropNova(state.NovaTargets[2]));
        clock.At(18.4f, () => trio.LandTowers(state.Towers));
        clock.At(18.6f, () => trio.Return(Vector2.Zero));
        clock.At(18.7f, trio.CastGigaflare);
        clock.At(19.4f, () => trio.DropNova(state.NovaTargets[3]));
        clock.At(21f, () => trio.Hide(UcobBoss.Nael));

        clock.At(33.9f, trio.FlareBreath);
        clock.At(36f, trio.FlareBreath);
        clock.At(38.1f, trio.FlareBreath);
    }
}
