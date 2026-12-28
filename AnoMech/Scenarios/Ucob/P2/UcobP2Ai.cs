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
        clock.Move(47.1f, () => Everyone(role => Group(EdgeOfThree, role)));
        clock.Move(49f, () => Everyone(role => IsDoomed(0, 0, role) ? Group(Four, role) : Home(state, role)));
        clock.Move(51.2f, () => Only(state.Dooms[0][0], state.Whites[0]), jitter: 0f);
        clock.Move(51.3f, () => Everyone(role => IsDoomed(0, 0, role) || role == state.CurrentTank ? null : Group(OffFour, role)));
        clock.Move(54.3f, () => Only(state.Dooms[0][1], state.Whites[1]), jitter: 0f);
        clock.Move(58.1f, () => Everyone(role => Home(state, role)));

        clock.Move(60.5f, () => Everyone(role => TakesSecondFire(role) ? MarkerA : Group(Four, role)));
        clock.Move(64.3f, () => Everyone(role => Lightning(state, 1, role) ?? Home(state, role)));
        clock.Move(68.3f, () => Everyone(role => Answer(state, 1, 0, role)));
        clock.Move(71.6f, () => Everyone(role => Answer(state, 1, 1, role)));

        clock.Move(75.3f, () => Everyone(role => Group(MarkerA, role)));
        clock.Move(79.5f, () => Only(state.Dooms[1][0], state.Whites[2]), jitter: 0f);
        clock.Move(79.6f, () => Everyone(role => IsDoomed(1, 0, role) ? null : Group(BesideTwo, role)));
        clock.Move(81.4f, () => Everyone(role => IsDoomed(1, 0, role) && InReachOfTheParty(state) ? Group(BesideTwo, role) : null));
        clock.Move(83.7f, () => Only(state.Dooms[1][1], state.Whites[3]), jitter: 0f);
        clock.Move(83.8f, () => Everyone(role => Lightning(state, 2, role) ?? (IsDoomed(1, 1, role) ? null : ForThirdFire(role))), jitter: 0f);
        clock.Move(85.6f, () => Everyone(role => IsDoomed(1, 1, role) && !state.Lightning[2].Contains(role) ? ForThirdFire(role) : null));
        clock.Move(86.9f, () => Everyone(role => TakesSecondFire(role)
            ? IsDoomed(1, 2, role) ? state.Whites[4] : null
            : state.Lightning[2].Contains(role) ? ForThirdFire(role) : null), jitter: 0f);
        clock.Move(90f, () => Only(state.Dooms[1][2], state.Whites[4]), jitter: 0f);
        clock.Move(93f, () => Everyone(role => Home(state, role)));

        clock.Move(100.2f, () => Everyone(role => Answer(state, 2, 0, role)));
        clock.Move(104.6f, () => Everyone(role => Answer(state, 2, 1, role)));
        clock.Move(107.7f, () => Everyone(role => Group(Four, role)));
        clock.Move(111.1f, () => Everyone(role => Lightning(state, 3, role)));
        clock.Move(111.4f, () => Everyone(role => state.Lightning[3].Contains(role) ? null : Group(MarkerA, role)));
        clock.Move(114.1f, () => Only(state.Lightning[3][0], Group(MarkerA, state.Lightning[3][0])));
        clock.Move(115.5f, () => Only(state.Dooms[2][0], state.Whites[5]), jitter: 0f);
        clock.Move(115.6f, () => Everyone(role => IsDoomed(2, 0, role) || state.Lightning[3][0] == role ? null : Group(BesideTwo, role)));
        clock.Move(117.2f, () => Everyone(role => IsDoomed(2, 0, role) || state.Lightning[3][0] == role ? Group(BesideTwo, role) : null));
        clock.Move(119.6f, () => Only(state.Dooms[2][1], state.Whites[6]), jitter: 0f);
        clock.Move(119.7f, () => Everyone(role => IsDoomed(2, 1, role) ? null : Group(Four, role)));
        clock.Move(122f, () => Only(state.Dooms[2][1], Group(Four, state.Dooms[2][1])));
        clock.Move(122.7f, () => Only(state.Dooms[2][2], state.Whites[7]), jitter: 0f);
        clock.Move(128.8f, () => Everyone(role => Home(state, role)));

        clock.Move(132.6f, () => Everyone(role => Group(Four, role)));
        clock.Move(138f, () => Only(state.Divers[0], FirstNova), jitter: 0f);
        clock.Move(142f, () => Only(state.Divers[1], SecondNova), jitter: 0f);
        clock.Move(142.9f, () => Only(state.Divers[0], MarkerB), jitter: 0f);
        clock.Move(145.1f, () => Only(state.Divers[0], Group(Four, state.Divers[0])));
        clock.Move(146.1f, () => Only(state.Divers[1], LastNova), jitter: 0f);
        clock.Move(147.7f, () => Only(state.Divers[1], SecondBait), jitter: 0f);
        clock.Move(149.1f, () => Only(state.Divers[1], Group(Four, state.Divers[1])));
        clock.Move(158.1f, () => Everyone(role => Home(state, role)));

        clock.Move(172.8f, () => Everyone(role => Answer(state, 4, 0, role)));
        clock.Move(177.1f, () => Everyone(role => Answer(state, 4, 1, role)));
        clock.Move(180.2f, () => Everyone(role => Home(state, role)));
        clock.Move(184f, () => Everyone(role => Answer(state, 5, 0, role)));
        clock.Move(188.3f, () => Everyone(role => Answer(state, 5, 1, role)));
        clock.Move(191.4f, () => Everyone(role => Home(state, role)));

        clock.Move(200.2f, () => Everyone(role => Group(KnockbackSpot, role)));
        clock.Move(210f, () => Everyone(role => Group(Three, role)));

        bool IsDoomed(int round, int place, PartyRole role) => state.Dooms[round][place] == role;
        bool TakesSecondFire(PartyRole role) => state.FireTargets[1] == role;
        Vector2 ForThirdFire(PartyRole role) => TakesSecondFire(role) ? AwayFromFire : Group(ClearOfCircle(Four, state.Whites[4]), role);
    }
}
