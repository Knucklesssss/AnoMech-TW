using System;
using System.Numerics;
using static AnoMech.Scenarios.Ucob.UcobConstants;
using State = AnoMech.Scenarios.Ucob.P3.UcobFellruinState;

namespace AnoMech.Scenarios.Ucob.P3;

public sealed class UcobFellruinScenario() : UcobTrioScenario<State>("災厄的三重奏", ActionId.FellruinTrio, name => new UcobFellruinAi(name))
{
    protected override State Roll(UcobOverrides overrides, UcobStrat strat) => new(overrides, strat);

    protected override void Timeline(UcobClock clock, UcobTrio trio, State state, bool bots)
    {
        clock.At(3.3f, () =>
        {
            foreach (var boss in Enum.GetValues<UcobBoss>()) trio.Show(boss, state.Link(boss), Vector2.Zero);
        });
        clock.At(4.4f, () => trio.Nael.Say(state.Quote));
        clock.At(9.2f, () => trio.TetherWings(state.WingTargets));
        clock.At(9.5f, () => trio.Nael.Do(state.Quote.Moves[0], state.DiveOrder));
        clock.At(11.1f, trio.CastProfusion);
        clock.At(12.6f, () => trio.Nael.Do(state.Quote.Moves[1], state.DiveOrder));
        clock.At(16.1f, trio.LandProfusion);
        clock.At(16.5f, trio.LandWings);
        clock.At(18.7f, () => trio.Return(state.Link(UcobBoss.Bahamut)));
        clock.At(18.8f, trio.CastGigaflare);
        clock.At(20f, () => trio.Nael.Do(state.Quote.Moves[2], state.DiveOrder));
        clock.At(21.5f, () => trio.Hide(UcobBoss.Nael));
        clock.At(21.5f, () => trio.Hide(UcobBoss.Twintania));

        clock.At(30.2f, trio.FlareBreath);
        clock.At(35.4f, trio.CastFlatten);
        clock.At(44.6f, trio.FlareBreath);
    }
}
