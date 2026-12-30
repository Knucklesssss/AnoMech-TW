using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.SimObjects;
using Layout = AnoMech.Scenarios.Ucob.P2.UcobP2Layout;
using TuufLayout = AnoMech.Scenarios.Ucob.P2.UcobP2TuufLayout;

namespace AnoMech.Scenarios.Ucob.P2;

// The whole of P2 is one timeline, written in seconds from the last neurolink of P1. A scenario joins it at
// `from` and plays to the end of the phase.
public sealed class UcobP2Scenario(string name, float from) : IScenario
{
    public const float SecondRound = 58.6f;
    public const float ThirdQuote = 97.3f;
    public const float Dives = 127.4f;
    public const float SeventhUmbral = 200.8f;

    public string Name => name;
    public IPhase Phase => UcobZone.P2;
    public IReadOnlyList<IScenarioAi> AiStrats => [new UcobP2Ai(from), new UcobP2TuufAi(from)];
    public void DrawSettings() => UcobSettingsWindow.Shared.Draw();

    private UcobP2Fight? fight;

    public void Run(SimWorld world, int? selectedAi)
    {
        var state = new UcobP2State(MultiplayerOverrides.Resolve(UcobSettingsWindow.Shared.Overrides), from, UcobStrats.Chosen(selectedAi));
        var p2 = fight = new UcobP2Fight(world, state);
        var clock = new UcobClock(world, from);
        ScenarioAiRunner.Run(AiStrats, selectedAi, state, world);

        world.Events.Add(0f, () => Join(p2, state));

        clock.At(7.5f, p2.Heavensfall);
        clock.At(11.4f, () => p2.CastCones(0));
        clock.At(13f, () => p2.DropStreams(0));
        clock.At(14.4f, () => p2.LandCones(0));
        clock.At(15.6f, () => p2.CastCones(1));
        clock.At(16.2f, () => p2.DropStreams(1));
        clock.At(18.6f, () => p2.LandCones(1));
        clock.At(19f, p2.LandLunarDive);
        clock.At(21f, p2.JoinTheFight);
        clock.At(21.1f, p2.Nael.Claw);
        clock.At(21.9f, p2.Nael.Claw);
        clock.At(22.7f, p2.Nael.Claw);
        clock.At(23.5f, p2.Nael.Claw);
        clock.At(24.3f, p2.Nael.Claw);
        clock.At(UcobP2Rules.MainTankTakesNael, p2.MainTankTakesNael);

        clock.At(27.2f, p2.CastFavor);
        clock.At(30.2f, p2.Dragons.Appear);

        clock.At(37.2f, p2.Dragons.CastLightning);
        clock.At(38.2f, () => p2.Dragons.MarkLightning(0));
        clock.At(38.3f, () => p2.Say(0));
        clock.At(40.2f, () => p2.Dragons.ShootIce(0));
        clock.At(42.3f, () => p2.Dragons.ShootIce(1));
        clock.At(43.3f, () => p2.Dragons.StrikeLightning(0));
        clock.At(43.4f, () => p2.Do(0, 0));
        clock.At(44.1f, () => p2.Dragons.TetherFire(0));
        clock.At(44.3f, () => p2.Dragons.ShootIce(2));
        clock.At(46.4f, () => p2.Dragons.ShootIce(3));
        clock.At(46.5f, () => p2.Do(0, 1));
        clock.At(47.2f, p2.Dragons.CastDeathstorm);
        clock.At(47.2f, () => p2.Dragons.DropWhite(0));
        clock.At(48.3f, () => p2.Dragons.Doom(0));
        clock.At(49.2f, () => p2.Dragons.ShootFire(0));
        clock.At(50.2f, () => p2.Dragons.LandWhite(0));
        clock.At(51.4f, () => p2.Dragons.DropWhite(1));
        clock.At(54.4f, () => p2.Dragons.LandWhite(1));
        clock.At(55.5f, () => p2.Dragons.ShootIce(4));
        clock.At(57.6f, () => p2.Dragons.ShootIce(5));
        clock.At(57.6f, p2.Nael.Claw);
        clock.At(58.4f, p2.Nael.Claw);

        clock.At(59.3f, () => p2.Dragons.TetherFire(1));
        clock.At(59.3f, p2.Nael.Claw);
        clock.At(59.6f, () => p2.Dragons.ShootIce(6));
        clock.At(60.1f, p2.Nael.Claw);
        clock.At(60.9f, p2.Nael.Claw);
        clock.At(61.7f, () => p2.Dragons.ShootIce(7));
        clock.At(62.4f, p2.Dragons.CastLightning);
        clock.At(63.4f, () => p2.Dragons.MarkLightning(1));
        clock.At(64.4f, () => p2.Dragons.ShootFire(1));
        clock.At(66.6f, () => p2.Say(1));
        clock.At(68.4f, () => p2.Dragons.StrikeLightning(1));
        clock.At(71.7f, () => p2.Do(1, 0));
        clock.At(74.8f, () => p2.Do(1, 1));
        clock.At(75.6f, () => p2.Dragons.DropWhite(2));
        clock.At(76.4f, p2.Dragons.CastDeathstorm);
        clock.At(77.4f, () => p2.Dragons.Doom(1));
        clock.At(78.6f, () => p2.Dragons.LandWhite(2));
        clock.At(79.7f, () => p2.Dragons.DropWhite(3));
        clock.At(81.5f, p2.Dragons.CastLightning);
        clock.At(81.8f, () => p2.Dragons.ShootIce(8));
        clock.At(82.5f, () => p2.Dragons.MarkLightning(2));
        clock.At(82.7f, () => p2.Dragons.LandWhite(3));
        clock.At(83.85f, () => p2.Dragons.ShootIce(9));
        clock.At(83.9f, () => p2.Dragons.DropWhite(4));
        clock.At(85.5f, () => p2.Dragons.TetherFire(2));
        clock.At(85.9f, () => p2.Dragons.ShootIce(10));
        clock.At(86.9f, () => p2.Dragons.LandWhite(4));
        clock.At(87.6f, () => p2.Dragons.StrikeLightning(2));
        clock.At(88f, () => p2.Dragons.ShootIce(11));
        clock.At(90.6f, () => p2.Dragons.ShootFire(2));
        clock.At(94f, p2.Nael.Claw);
        clock.At(94.8f, p2.Nael.Claw);
        clock.At(95.6f, p2.Nael.Claw);
        clock.At(96.4f, p2.Nael.Claw);
        clock.At(97.2f, p2.Nael.Claw);

        clock.At(99.9f, () => p2.Say(2));
        clock.At(103.1f, () => p2.Dragons.ShootIce(12));
        clock.At(105.15f, () => p2.Dragons.ShootIce(13));
        clock.At(105.2f, () => p2.Do(2, 0));
        clock.At(106.6f, () => p2.Dragons.TetherFire(3));
        clock.At(107.2f, () => p2.Dragons.ShootIce(14));
        clock.At(108.2f, () => p2.Do(2, 1));
        clock.At(108.6f, p2.Dragons.CastLightning);
        clock.At(109.3f, () => p2.Dragons.ShootIce(15));
        clock.At(109.7f, () => p2.Dragons.MarkLightning(3));
        clock.At(111.7f, () => p2.Dragons.ShootFire(3));
        clock.At(112.1f, () => p2.Dragons.DropWhite(5));
        clock.At(112.5f, p2.Dragons.CastDeathstorm);
        clock.At(113.5f, () => p2.Dragons.Doom(2));
        clock.At(114.7f, () => p2.Dragons.StrikeLightning(3));
        clock.At(115.1f, () => p2.Dragons.LandWhite(5));
        clock.At(116.2f, () => p2.Dragons.DropWhite(6));
        clock.At(117.4f, () => p2.Dragons.ShootIce(16));
        clock.At(118.5f, () => p2.Dragons.ShootIce(17));
        clock.At(119.2f, () => p2.Dragons.LandWhite(6));
        clock.At(119.6f, () => p2.Dragons.ShootIce(18));
        clock.At(120.4f, () => p2.Dragons.DropWhite(7));
        clock.At(120.7f, () => p2.Dragons.ShootIce(19));
        clock.At(121.9f, () => p2.Dragons.ShootIce(20));
        clock.At(123f, () => p2.Dragons.ShootIce(21));
        clock.At(123.4f, () => p2.Dragons.LandWhite(7));
        clock.At(124.1f, () => p2.Dragons.ShootIce(22));
        clock.At(125.2f, () => p2.Dragons.ShootIce(23));

        clock.At(129.4f, p2.Nael.CastRavensbeak);
        clock.At(UcobP2Rules.FirstTankSwap, p2.LandRavensbeak);

        clock.At(138.5f, () => p2.Dragons.MarkDiver(0));
        clock.At(138.5f, () => p2.Say(3));
        clock.At(142.5f, () => p2.Dragons.MarkDiver(1));
        clock.At(143.7f, () => p2.DropHypernova(0));
        clock.At(145.3f, () => p2.DropHypernova(0));
        clock.At(145.6f, () => p2.Dragons.AimDive(0));
        clock.At(145.9f, () => p2.Dragons.CastDive(0));
        clock.At(146.6f, () => p2.Dragons.MarkDiver(2));
        clock.At(147f, () => p2.DropHypernova(1));
        clock.At(148.6f, () => p2.DropHypernova(1));
        clock.At(149.6f, () => p2.Dragons.AimDive(1));
        clock.At(149.9f, () => p2.Dragons.CastDive(1));
        clock.At(149.9f, () => p2.Dragons.LandDive(0));
        clock.At(152.8f, () => p2.Dragons.Leave(0));
        clock.At(153.2f, () => p2.Do(3, 0));
        clock.At(153.4f, () => p2.Dragons.AimDive(2));
        clock.At(153.7f, () => p2.Dragons.CastDive(2));
        clock.At(153.9f, () => p2.Dragons.LandDive(1));
        clock.At(155.4f, () => p2.Do(3, 1));
        clock.At(156.8f, () => p2.Dragons.Leave(1));
        clock.At(157.7f, () => p2.Dragons.LandDive(2));
        clock.At(160.5f, p2.Nael.Claw);
        clock.At(160.6f, () => p2.Dragons.Leave(2));
        clock.At(161.3f, p2.Nael.Claw);
        clock.At(162.1f, p2.Nael.Claw);
        clock.At(162.9f, p2.Nael.Claw);
        clock.At(163.7f, p2.Nael.Claw);

        // tuuf baits the third dive away as well.
        if (state.Strat == UcobStrat.Minto)
        {
            clock.At(147.7f, p2.Cooldowns.FillGauge);
            clock.At(150.1f, () => PressTankLb(p2, state, selectedAi));
            clock.At(156.1f, () => Brace(p2, selectedAi));
            clock.At(164.2f, p2.Cooldowns.EmptyGauge);
        }

        clock.At(172.5f, () => p2.Say(4));
        clock.At(177.6f, () => p2.Do(4, 0));
        clock.At(180.7f, () => p2.Do(4, 1));
        clock.At(183.8f, () => p2.Say(5));
        clock.At(188.9f, () => p2.Do(5, 0));
        clock.At(192f, () => p2.Do(5, 1));
        clock.At(196.1f, p2.Nael.CastRavensbeak);
        clock.At(UcobP2Rules.SecondTankSwap, p2.LandRavensbeak);

        clock.At(203.5f, p2.Nael.Leave);
        clock.At(205.8f, p2.Cooldowns.FillGauge);
        clock.At(208.8f, p2.SeventhUmbralEra);
        clock.At(211.8f, p2.CalamitousFlame);
        clock.At(212.9f, p2.CalamitousFlame);
        clock.At(213.8f, () => PressTankLb(p2, state, selectedAi));
        clock.At(213.9f, p2.CalamitousFlame);
        clock.At(216.8f, p2.CalamitousBlaze);
        clock.At(219.8f, p2.BahamutLands);
        clock.At(222.8f, p2.Cooldowns.EmptyGauge);
    }

    private void Join(UcobP2Fight p2, UcobP2State state)
    {
        if (from == 0f)
        {
            p2.Begin(role => UcobMoves.Group(Layout.KnockbackSpot, role), nael: null);
            return;
        }
        if (state.Strat == UcobStrat.Tuuf) p2.Begin(role => TuufLayout.Home(state, role), TuufLayout.NaelSpot);
        else p2.Begin(role => Layout.Home(state, role), Layout.NaelSpot);
        if (from < SeventhUmbral) p2.Dragons.Appear();
        // Whoever the last fire set alight and no iceball has reached yet.
        if (from == SecondRound) p2.Dragons.Burn(state.IceOrder.Skip(6).Take(2), 50f);
        if (from == ThirdQuote) p2.Dragons.Burn(state.IceOrder.Skip(12).Take(4), 53f);
    }

    // Before the first hit, late enough to last through the third dive. The tank on the second dive is still
    // running back then.
    private static void PressTankLb(UcobP2Fight p2, UcobP2State state, int? selectedAi)
    {
        if (selectedAi != null) p2.Cooldowns.BotPressesTankLb(state.Divers[1] == PartyRole.MainTank ? PartyRole.OffTank : PartyRole.MainTank);
    }

    private static void Brace(UcobP2Fight p2, int? selectedAi)
    {
        if (selectedAi != null) p2.Cooldowns.BotsBrace();
    }

    public void Tick(float delta, float elapsed) => fight?.Tick(delta);
}
