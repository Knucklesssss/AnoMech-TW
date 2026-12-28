using System.Numerics;
using static AnoMech.Scenarios.Ucob.UcobConstants;
using State = AnoMech.Scenarios.Ucob.P3.UcobTenstrikeState;

namespace AnoMech.Scenarios.Ucob.P3;

public sealed class UcobTenstrikeScenario() : UcobTrioScenario<State>("連擊的三重奏", ActionId.TenstrikeTrio, name => new UcobTenstrikeAi(name))
{
    protected override State Roll(UcobOverrides overrides, UcobStrat strat) => new(overrides, strat);

    protected override void Timeline(UcobClock clock, UcobTrio trio, State state, bool bots)
    {
        clock.At(3.3f, () => trio.Show(UcobBoss.Twintania, Vector2.Zero, Vector2.UnitY));
        clock.At(4.3f, () => trio.MarkOrbs(state.OrbTargets));
        clock.At(4.4f, () => trio.CastOrbs(state.OrbTargets));
        clock.At(8.3f, () => trio.DropStream(state.StreamOrder[0]));
        clock.At(8.4f, () => trio.MarkOrbs(state.OrbTargets));
        clock.At(8.5f, () => trio.CastOrbs(state.OrbTargets));
        clock.At(9.3f, () => trio.DropStream(state.StreamOrder[1]));
        clock.At(10.3f, () => trio.DropStream(state.StreamOrder[2]));
        clock.At(11.3f, () => trio.DropStream(state.StreamOrder[3]));
        clock.At(12.3f, () => trio.DropStream(state.StreamOrder[4]));
        clock.At(13.3f, () => trio.DropStream(state.StreamOrder[5]));
        clock.At(14.3f, () => trio.DropStream(state.StreamOrder[6]));
        clock.At(15.3f, () => trio.DropStream(state.StreamOrder[7]));
        clock.At(16f, () => trio.Hide(UcobBoss.Twintania));

        clock.At(16.2f, () => trio.MarkShakers(state.FirstShakers));
        clock.At(21.4f, () => trio.Return(Vector2.Zero));
        clock.At(21.4f, () => trio.MarkShakers(state.SecondShakers));
        clock.At(21.5f, () => trio.LandShakers(state.FirstShakers));
        clock.At(26.5f, () => trio.LandShakers(state.SecondShakers));
        clock.At(28.6f, trio.CastGigaflare);
        clock.At(41.8f, trio.CastFlatten);
        clock.At(49f, trio.FlareBreath);
    }
}
