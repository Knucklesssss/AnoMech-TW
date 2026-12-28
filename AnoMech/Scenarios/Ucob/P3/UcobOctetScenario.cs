using System;
using System.Numerics;
using AnoMech.Scenarios.Ucob.P2;
using static AnoMech.Scenarios.Ucob.UcobConstants;
using State = AnoMech.Scenarios.Ucob.P3.UcobOctetState;

namespace AnoMech.Scenarios.Ucob.P3;

public sealed class UcobOctetScenario() : UcobTrioScenario<State>("群龍的八重奏", ActionId.GrandOctet, name => new UcobOctetAi(name))
{
    protected override State Roll(UcobOverrides overrides, UcobStrat strat) => new(overrides, strat);

    protected override void Timeline(UcobClock clock, UcobTrio trio, State state, bool bots)
    {
        clock.At(3.3f, () =>
        {
            foreach (var boss in Enum.GetValues<UcobBoss>()) trio.Show(boss, state.BossSpot(boss), Vector2.Zero);
            foreach (var dragon in Enum.GetValues<UcobDragon>()) trio.ShowDragon(dragon, state.DragonSpot(dragon));
        });

        clock.At(8.4f, () => trio.MarkDive(UcobBoss.Nael, state.Divers[0]));
        clock.At(8.4f, () => trio.AimDive(UcobBoss.Nael, state.Divers[0]));
        clock.At(8.4f, () => trio.CastDive(UcobBoss.Nael));
        clock.At(8.4f, () => trio.MarkDragonDive(state.Divers[1]));
        clock.At(10.4f, () => trio.MarkDragonDive(state.Divers[2]));
        clock.At(12.4f, () => trio.LandDive(UcobBoss.Nael));
        clock.At(12.4f, () => trio.MarkDragonDive(state.Divers[3]));
        clock.At(13.6f, () => trio.Hide(UcobBoss.Nael));
        clock.At(14.4f, () => trio.MarkDragonDive(state.Divers[4]));
        clock.At(15.4f, () => trio.CastDragonDive(state.Dragons[0], state.Divers[1]));
        clock.At(16.4f, () => trio.MarkDragonDive(state.Divers[5]));
        clock.At(17.4f, () => trio.CastDragonDive(state.Dragons[1], state.Divers[2]));
        clock.At(19.4f, () => trio.LandDragonDive(state.Dragons[0]));
        clock.At(19.4f, () => trio.CastDragonDive(state.Dragons[2], state.Divers[3]));
        clock.At(20.6f, () => trio.HideDragon(state.Dragons[0]));
        clock.At(21.4f, () => trio.LandDragonDive(state.Dragons[1]));
        clock.At(21.4f, () => trio.CastDragonDive(state.Dragons[3], state.Divers[4]));
        clock.At(22.6f, () => trio.HideDragon(state.Dragons[1]));
        clock.At(23.4f, () => trio.LandDragonDive(state.Dragons[2]));
        clock.At(23.4f, () => trio.CastDragonDive(state.Dragons[4], state.Divers[5]));
        clock.At(24.6f, () => trio.HideDragon(state.Dragons[2]));
        clock.At(25.4f, () => trio.LandDragonDive(state.Dragons[3]));
        clock.At(25.4f, () => trio.MarkDive(UcobBoss.Bahamut, state.Divers[6]));
        clock.At(25.4f, () => trio.AimDive(UcobBoss.Bahamut, state.Divers[6]));
        clock.At(25.7f, () => trio.CastDive(UcobBoss.Bahamut));
        clock.At(26.6f, () => trio.HideDragon(state.Dragons[3]));
        clock.At(27.4f, () => trio.LandDragonDive(state.Dragons[4]));
        clock.At(28.6f, () => trio.HideDragon(state.Dragons[4]));
        clock.At(29.7f, () => trio.LandDive(UcobBoss.Bahamut));
        clock.At(30.9f, () => trio.Hide(UcobBoss.Bahamut));

        clock.At(28f, trio.Cooldowns.FillGauge);
        clock.At(31.5f, () => trio.CastTowers(state.Towers));
        clock.At(32.4f, () => trio.MarkStack(state.StackTargets));
        clock.At(34.1f, () => { if (bots) trio.Cooldowns.BotPressesTankLb(state.LimitBreaker, busy: state.Baiter); });
        clock.At(34.4f, () => trio.MarkDive(UcobBoss.Twintania, state.Baiter));
        clock.At(34.4f, () => trio.AimDive(UcobBoss.Twintania, state.Baiter));
        clock.At(34.7f, () => trio.CastDive(UcobBoss.Twintania));
        clock.At(37.5f, () => trio.LandStack(state.StackTargets));
        clock.At(38.7f, () => trio.LandDive(UcobBoss.Twintania));
        clock.At(39.2f, trio.MarkTwisterSpots);
        clock.At(39.5f, () => trio.LandTowers(state.Towers));
        clock.At(40f, trio.SpawnTwisters);
        clock.At(40f, () => trio.Hide(UcobBoss.Twintania));
        clock.At(42f, trio.Cooldowns.EmptyGauge);
        clock.At(46f, trio.ClearTwisters);
    }
}
