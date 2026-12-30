using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.Ucob.P2.UcobP2TuufLayout;
using static AnoMech.Scenarios.Ucob.UcobMoves;

namespace AnoMech.Scenarios.Ucob.P2;

public sealed class UcobP2TuufAi(float from) : IScenarioAi<UcobP2State>
{
    public string Name => "tuuf";

    public void Run(UcobP2State state, SimWorld world)
    {
        var clock = new UcobClock(world, from);
        var stack = Vector2.Zero;

        clock.Move(8.4f, () => Everyone(role => ConeSpread(0, role)));
        clock.Move(14.6f, () => Everyone(role => ConeSpread(1, role)));
        clock.Move(19.4f, () => Everyone(role => AsideFromTheLunarDive(role)));
        clock.Move(24.8f, () => Everyone(role => BringNaelIn(state, role)));
        clock.Move(27.5f, () => Everyone(role => Home(state, role)));

        clock.Move(39.2f, () => Everyone(role => Lightning(state, 0, role) ?? Group(Middle, role)), jitter: 0f);
        clock.Move(43.6f, () => Everyone(role => Answer(state, 0, 1, role)));
        clock.Move(47.4f, () => Everyone(role => Group(OnTheWayRound(state, 1), role)));
        clock.Move(51.5f, () => Only(state.Dooms[0][0], state.Whites[0]), jitter: 0f);
        clock.Move(51.6f, () => Everyone(role => IsDoomed(0, 0, role) ? null : Group(OnTheWayRound(state, 2), role)));
        clock.Move(54.6f, () => Only(state.Dooms[0][1], state.Whites[1]), jitter: 0f);
        clock.Move(58.4f, () => Everyone(role => Home(state, role)));

        clock.Move(60.8f, () => Everyone(role => TakesSecondFire(role) && role != state.CurrentTank ? AloneWithTheSecondFire : Home(state, role)));
        clock.Move(64.6f, () => Everyone(role => Lightning(state, 1, role) ?? Home(state, role)));
        clock.Move(68.6f, () => Everyone(role => Answer(state, 1, 0, role)));
        clock.Move(71.9f, () => Everyone(role => Answer(state, 1, 1, role)));

        clock.Move(75.7f, () => Everyone(role => Group(Northwest, role)));
        clock.Move(79.8f, () => Only(state.Dooms[1][0], state.Whites[2]), jitter: 0f);
        clock.Move(79.9f, () => Everyone(role => IsDoomed(1, 0, role) ? null : Group(Northeast, role)));
        clock.Move(81.7f, () => Everyone(role => IsDoomed(1, 0, role) && UcobP2Layout.InReachOfTheParty(state) ? Group(Northeast, role) : null));
        clock.Move(84f, () => Only(state.Dooms[1][1], state.Whites[3]), jitter: 0f);
        clock.Move(84.1f, () => Everyone(role => Lightning(state, 2, role) ?? (IsDoomed(1, 1, role) ? null : ForThirdFire(role))), jitter: 0f);
        clock.Move(85.9f, () => Everyone(role => IsDoomed(1, 1, role) && !state.Lightning[2].Contains(role) ? ForThirdFire(role) : null));
        clock.Move(87.7f, () => Everyone(role => TakesSecondFire(role)
            ? IsDoomed(1, 2, role) ? state.Whites[4] : state.Lightning[2].Contains(role) ? null : AwayFromTheThirdFire
            : state.Lightning[2].Contains(role) ? ForThirdFire(role) : null), jitter: 0f);
        clock.Move(90.8f, () => Only(state.Dooms[1][2], state.Whites[4]), jitter: 0f);
        clock.Move(93.8f, () => Everyone(role => Answer(state, 2, 0, role)));

        clock.Move(101f, () => Everyone(role => Answer(state, 2, 0, role)));
        clock.Move(105.4f, () => Everyone(role => Answer(state, 2, 1, role)));
        clock.Move(108.5f, () => Everyone(role => Group(UnderTheFourthFire, role)));
        clock.Move(112.2f, () =>
        {
            stack = PastTheCircle(state);
            return Everyone(role => LastLightning(state, role) ?? Group(stack, role));
        });
        clock.Move(114.8f, () => Everyone(role => state.Lightning[3].Contains(role) ? Group(stack, role) : null));
        clock.Move(116.3f, () => Only(state.Dooms[2][0], state.Whites[5]), jitter: 0f);
        clock.Move(116.4f, () =>
        {
            stack = OutOfTheCircle(stack, dropped: state.Whites[6], needed: state.Whites[5]);
            return Everyone(role => IsDoomed(2, 0, role) ? null : Group(stack, role));
        });
        clock.Move(119.3f, () => Only(state.Dooms[2][0], Group(stack, state.Dooms[2][0])));
        clock.Move(120.5f, () => Only(state.Dooms[2][1], state.Whites[6]), jitter: 0f);
        clock.Move(120.6f, () =>
        {
            stack = OutOfTheCircle(stack, dropped: state.Whites[7], needed: state.Whites[6]);
            return Everyone(role => IsDoomed(2, 1, role) ? null : Group(stack, role));
        });
        clock.Move(123.6f, () => Only(state.Dooms[2][2], state.Whites[7]), jitter: 0f);
        clock.Move(126.7f, () => Everyone(role => Home(state, role)));

        clock.Move(133.6f, () => Everyone(role => BeforeTheDives(state, role)));
        clock.Move(138.9f, () => Only(state.Divers[0], FirstBait(state, 0)), jitter: 0f);
        clock.Move(142.9f, () => Only(state.Divers[1], SecondBait(state, 0)), jitter: 0f);
        clock.Move(143.8f, () => Only(state.Divers[0], FirstBait(state, 1)), jitter: 0f);
        clock.Move(146f, () => Only(state.Divers[0], Group(BetweenTheDives, state.Divers[0])));
        clock.Move(147f, () => Only(state.Divers[2], ThirdBait), jitter: 0f);
        clock.Move(147.1f, () => Only(state.Divers[1], SecondBait(state, 1)), jitter: 0f);
        clock.Move(147.2f, () => Everyone(role => state.Divers.Contains(role) ? null : Group(BetweenTheDives, role)));
        clock.Move(150.1f, () => Everyone(role => IsThirdDiver(role) ? null : DuringTheDives(state, 0, role)));
        clock.Move(153.4f, () => Everyone(role => IsThirdDiver(role) ? null : DuringTheDives(state, 1, role)));
        clock.Move(153.9f, () => Only(state.Divers[2], DuringTheDives(state, 1, state.Divers[2])));
        clock.Move(158.8f, () => Everyone(role => Home(state, role)));
        clock.Move(164.1f, () => Everyone(role => BringNaelIn(state, role)));
        clock.Move(166.9f, () => Everyone(role => Home(state, role)));

        clock.Move(173.5f, () => Everyone(role => Answer(state, 4, 0, role)));
        clock.Move(177.8f, () => Everyone(role => Answer(state, 4, 1, role)));
        clock.Move(180.9f, () => Everyone(role => Home(state, role)));
        clock.Move(184.8f, () => Everyone(role => Answer(state, 5, 0, role)));
        clock.Move(189.1f, () => Everyone(role => Answer(state, 5, 1, role)));
        clock.Move(192.2f, () => Everyone(role => Home(state, role)));

        clock.Move(201f, () => Everyone(role => Group(UcobP2Layout.KnockbackSpot, role)));
        clock.Move(210.8f, () => Everyone(role => Group(UcobP2Layout.Three, role)));

        bool IsDoomed(int round, int place, PartyRole role) => state.Dooms[round][place] == role;
        bool TakesSecondFire(PartyRole role) => state.FireTargets[1] == role;
        bool IsThirdDiver(PartyRole role) => state.Divers[2] == role;
        Vector2 ForThirdFire(PartyRole role) => Group(UcobP2Layout.ClearOfCircle(UnderTheThirdFire, state.Whites[4]), role);
    }
}
