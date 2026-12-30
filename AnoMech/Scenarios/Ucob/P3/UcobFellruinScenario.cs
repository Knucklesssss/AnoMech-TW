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
        clock.At(9.3f, () => trio.TetherWings(state.WingTargets));
        clock.At(9.5f, () => trio.Nael.Do(state.Quote.Moves[0], state.DiveOrder));
        clock.At(11.4f, trio.CastProfusion);
        clock.At(12.5f, () => trio.Nael.Do(state.Quote.Moves[1], state.DiveOrder));
        clock.At(15.4f, trio.CastWings);
        clock.At(16.4f, trio.LandProfusion);
        clock.At(16.6f, trio.LandWings);
        clock.At(18.5f, () => trio.Return(state.Link(UcobBoss.Bahamut)));
        clock.At(18.6f, trio.CastGigaflare);
        clock.At(19.7f, () => trio.Nael.Do(state.Quote.Moves[2], state.DiveOrder));
        clock.At(21.2f, () => trio.Hide(UcobBoss.Nael));
        clock.At(21.2f, () => trio.Hide(UcobBoss.Twintania));

        clock.At(29.9f, trio.FlareBreath);
        clock.At(35f, trio.CastFlatten);
        clock.At(44.2f, trio.FlareBreath);
    }
}
