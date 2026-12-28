using System.Collections.Generic;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.SimObjects;

namespace AnoMech.Scenarios.Ucob.P5;

// Golden Bahamut up to his enrage, in seconds from the moment he can be hit. A scenario joins at `from` and plays
// to the end of the phase.
public sealed class UcobP5Scenario(string name, float from) : IScenario
{
    public const float Opening = -3f;
    public const float SecondFlares = 64f;
    public const float ThirdFlares = 114f;
    public const float FourthFlares = 165f;

    private const float TankSwap = 62.5f;

    public string Name => name;
    public IPhase Phase => UcobZone.P5;
    public IReadOnlyList<IScenarioAi> AiStrats => UcobStrats.Menu(strat => new UcobP5Ai(strat, from));
    public void DrawSettings() => UcobSettingsWindow.Shared.Draw();

    private UcobStage? stage;
    private UcobExaflares? exaflares;

    public void Run(SimWorld world, int? selectedAi)
    {
        var state = new UcobP5State(MultiplayerOverrides.Resolve(UcobSettingsWindow.Shared.Overrides), UcobStrats.Chosen(selectedAi));
        var party = stage = new UcobStage(world);
        var flares = exaflares = new UcobExaflares(party);
        var bahamut = new UcobGoldenBahamut(party);
        var cooldowns = new UcobCooldowns(party);
        var clock = new UcobClock(world, from);
        ScenarioAiRunner.Run(AiStrats, selectedAi, state, world);

        world.Events.Add(0f, () =>
        {
            party.Place(UcobP5Layout.Gather, facing: new Vector2(0f, -10f));
            bahamut.Appear(facing: new Vector2(0f, -10f));
            bahamut.Chase(from > TankSwap ? state.ThirdBuster : PartyRole.MainTank);
        });
        world.Events.Add(0.5f, bahamut.TurnGolden);

        clock.At(0.1f, () => bahamut.CastMornAfah(state.Stacks[0]));
        clock.At(6.1f, bahamut.LandMornAfah);
        clock.At(8.1f, bahamut.CastAkhMorn);
        clock.At(12.1f, bahamut.LandAkhMorn);
        clock.At(14.2f, bahamut.HitAkhMorn);
        clock.At(15.3f, bahamut.HitAkhMorn);
        clock.At(20.6f, bahamut.CastExaflare);
        clock.At(22.6f, () => flares.Light(state.Flares[0], 0));
        clock.At(25.6f, () => flares.Light(state.Flares[0], 1));
        clock.At(28.6f, () => flares.Light(state.Flares[0], 2));

        clock.At(37f, () => bahamut.Chase(state.SecondBuster));
        clock.At(39.8f, bahamut.CastAkhMorn);
        clock.At(43f, () => cooldowns.TurnInvulnerable(state.SecondBuster));
        clock.At(43.8f, bahamut.LandAkhMorn);
        clock.At(45.9f, bahamut.HitAkhMorn);
        clock.At(47f, bahamut.HitAkhMorn);
        clock.At(48.1f, bahamut.HitAkhMorn);
        clock.At(55.3f, () => bahamut.CastMornAfah(state.Stacks[1]));
        clock.At(61.3f, bahamut.LandMornAfah);
        clock.At(TankSwap, () => bahamut.Chase(state.ThirdBuster));
        clock.At(69.4f, bahamut.CastExaflare);
        clock.At(71.4f, () => flares.Light(state.Flares[1], 0));
        clock.At(74.4f, () => flares.Light(state.Flares[1], 1));
        clock.At(77.4f, () => flares.Light(state.Flares[1], 2));

        clock.At(88.6f, () => bahamut.CastMornAfah(state.Stacks[2]));
        clock.At(94.6f, bahamut.LandMornAfah);
        clock.At(102.7f, bahamut.CastAkhMorn);
        clock.At(105.9f, () => cooldowns.TurnInvulnerable(state.ThirdBuster));
        clock.At(106.7f, bahamut.LandAkhMorn);
        clock.At(108.8f, bahamut.HitAkhMorn);
        clock.At(109.9f, bahamut.HitAkhMorn);
        clock.At(111f, bahamut.HitAkhMorn);
        clock.At(112.1f, bahamut.HitAkhMorn);
        clock.At(119.1f, bahamut.CastExaflare);
        clock.At(121.1f, () => flares.Light(state.Flares[2], 0));
        clock.At(124.1f, () => flares.Light(state.Flares[2], 1));
        clock.At(127.1f, () => flares.Light(state.Flares[2], 2));

        clock.At(138.3f, () => bahamut.CastMornAfah(state.Stacks[3]));
        clock.At(144.3f, bahamut.LandMornAfah);
        clock.At(152.4f, bahamut.CastAkhMorn);
        clock.At(156.4f, bahamut.LandAkhMorn);
        clock.At(158.5f, bahamut.HitAkhMorn);
        clock.At(159.6f, bahamut.HitAkhMorn);
        clock.At(160.7f, bahamut.HitAkhMorn);
        clock.At(161.8f, bahamut.HitAkhMorn);
        clock.At(162.9f, bahamut.HitAkhMorn);
        clock.At(169.9f, bahamut.CastExaflare);
        clock.At(171.9f, () => flares.Light(state.Flares[3], 0));
        clock.At(174.9f, () => flares.Light(state.Flares[3], 1));
        clock.At(177.9f, () => flares.Light(state.Flares[3], 2));

        clock.At(189f, () => bahamut.CastMornAfah(state.Stacks[4]));
        clock.At(195f, bahamut.LandMornAfah);
        clock.At(197.1f, bahamut.CastEnrage);
    }

    public void Tick(float delta, float elapsed)
    {
        stage?.Tick(delta);
        exaflares?.Tick(delta);
    }
}
