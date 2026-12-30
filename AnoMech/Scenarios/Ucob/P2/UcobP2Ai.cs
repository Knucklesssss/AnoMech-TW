using System;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.Ucob.P2.UcobP2Layout;
using static AnoMech.Scenarios.Ucob.UcobMoves;

namespace AnoMech.Scenarios.Ucob.P2;

public sealed class UcobP2Ai(float from) : IScenarioAi<UcobP2State>
{
    public string Name => "minto";

    public void Run(UcobP2State state, SimWorld world)
    {
        var clock = new UcobClock(world, from);

        clock.Move(8.4f, () => Everyone(role => ConeSpread(0, role)));
        clock.Move(14.6f, () => Everyone(role => ConeSpread(1, role)));
        clock.Move(19.4f, () => Everyone(role => Home(state, role)));

        clock.Move(39.2f, () => Everyone(role => Lightning(state, 0, role)), jitter: 0f);
        clock.Move(43.6f, () => Everyone(role => Group(Three, role)));
        clock.Move(47.4f, () => Everyone(role => Group(EdgeOfThree, role)));
        clock.Move(49.3f, () => Everyone(role => IsDoomed(0, 0, role) ? Group(Four, role) : Home(state, role)));
        clock.Move(51.5f, () => Only(state.Dooms[0][0], state.Whites[0]), jitter: 0f);
        clock.Move(51.6f, () => Everyone(role => IsDoomed(0, 0, role) ? null : role == state.CurrentTank ? ClearOfCircle(TankSpot, state.Whites[1]) : Group(OffFour, role)));
        clock.Move(54.6f, () => Only(state.Dooms[0][1], state.Whites[1]), jitter: 0f);
        clock.Move(58.4f, () => Everyone(role => Home(state, role)));

        clock.Move(60.8f, () => Everyone(role => TakesSecondFire(role) ? MarkerA : Group(Four, role)));
        clock.Move(64.6f, () => Everyone(role => Lightning(state, 1, role) ?? Home(state, role)));
        clock.Move(68.6f, () => Everyone(role => Answer(state, 1, 0, role)));
        clock.Move(71.9f, () => Everyone(role => Answer(state, 1, 1, role)));

        clock.Move(75.7f, () => Everyone(role => Group(ThirdRoundStack(state), role)));
        clock.Move(79.8f, () => Only(state.Dooms[1][0], state.Whites[2]), jitter: 0f);
        clock.Move(79.9f, () => Everyone(role => IsDoomed(1, 0, role) ? null : Group(BesideTwo, role)));
        clock.Move(81.7f, () => Everyone(role => IsDoomed(1, 0, role) && InReachOfTheParty(state) ? Group(BesideTwo, role) : null));
        clock.Move(84f, () => Only(state.Dooms[1][1], state.Whites[3]), jitter: 0f);
        clock.Move(84.1f, () => Everyone(role => Lightning(state, 2, role) ?? (IsDoomed(1, 1, role) ? null : ForThirdFire(role))), jitter: 0f);
        clock.Move(85.9f, () => Everyone(role => IsDoomed(1, 1, role) && !state.Lightning[2].Contains(role) ? ForThirdFire(role) : null));
        clock.Move(87.7f, () => Everyone(role => TakesSecondFire(role)
            ? IsDoomed(1, 2, role) ? state.Whites[4] : null
            : state.Lightning[2].Contains(role) ? ForThirdFire(role) : null), jitter: 0f);
        clock.Move(90.8f, () => Only(state.Dooms[1][2], state.Whites[4]), jitter: 0f);
        clock.Move(93.8f, () => Everyone(role => Home(state, role)));

        clock.Move(101f, () => Everyone(role => Answer(state, 2, 0, role)));
        clock.Move(105.4f, () => Everyone(role => Answer(state, 2, 1, role)));
        clock.Move(108.5f, () => Everyone(role => Group(Four, role)));
        clock.Move(111.8f, () => Everyone(role => Lightning(state, 3, role)));
        clock.Move(112.3f, () => Everyone(role => state.Lightning[3].Contains(role) ? null : Group(MarkerA, role)));
        clock.Move(114.9f, () => Only(state.Lightning[3][0], Group(MarkerA, state.Lightning[3][0])));
        clock.Move(116.3f, () => Only(state.Dooms[2][0], state.Whites[5]), jitter: 0f);
        clock.Move(116.4f, () => Everyone(role => IsDoomed(2, 0, role) || state.Lightning[3][0] == role ? null : Group(BesideTwo, role)));
        clock.Move(118f, () => Everyone(role => IsDoomed(2, 0, role) || state.Lightning[3][0] == role ? Group(BesideTwo, role) : null));
        clock.Move(120.5f, () => Only(state.Dooms[2][1], state.Whites[6]), jitter: 0f);
        clock.Move(120.6f, () => Everyone(role => IsDoomed(2, 1, role) ? null : Group(Four, role)));
        clock.Move(122.9f, () => Only(state.Dooms[2][1], Group(Four, state.Dooms[2][1])));
        clock.Move(123.6f, () => Only(state.Dooms[2][2], state.Whites[7]), jitter: 0f);
        clock.Move(129.8f, () => Everyone(role => Home(state, role)));

        clock.Move(133.6f, () => Everyone(role => Group(Four, role)));
        clock.Move(138.9f, () => Only(state.Divers[0], MarkerB), jitter: 0f);
        clock.Move(142.9f, () => Only(state.Divers[1], SouthNova), jitter: 0f);
        clock.Move(145.7f, () => Only(state.Divers[0], Group(Four, state.Divers[0])));
        clock.Move(147.6f, () => Only(state.Divers[1], SecondBait(state)), jitter: 0f);
        clock.Move(150f, () => Only(state.Divers[1], Group(Four, state.Divers[1])));
        clock.Move(158.8f, () => Everyone(role => Home(state, role)));

        clock.Move(173.5f, () => Everyone(role => Answer(state, 4, 0, role)));
        clock.Move(177.8f, () => Everyone(role => Answer(state, 4, 1, role)));
        clock.Move(180.9f, () => Everyone(role => Home(state, role)));
        clock.Move(184.8f, () => Everyone(role => Answer(state, 5, 0, role)));
        clock.Move(189.1f, () => Everyone(role => Answer(state, 5, 1, role)));
        clock.Move(192.2f, () => Everyone(role => Home(state, role)));

        clock.Move(201f, () => Everyone(role => Group(KnockbackSpot, role)));
        clock.Move(210.8f, () => Everyone(role => Group(Three, role)));

        bool IsDoomed(int round, int place, PartyRole role) => state.Dooms[round][place] == role;
        bool TakesSecondFire(PartyRole role) => state.FireTargets[1] == role;
        Vector2 ForThirdFire(PartyRole role) => TakesSecondFire(role) ? AwayFromFire : Group(ClearOfCircle(Four, state.Whites[4]), role);
    }
}
