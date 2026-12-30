using System;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.Ucob.UcobMoves;

namespace AnoMech.Scenarios.Ucob.P3;

public sealed class UcobQuickmarchAi(string name) : IScenarioAi<UcobQuickmarchState>
{
    public string Name => name;

    public void Run(UcobQuickmarchState state, SimWorld world)
    {
        var clock = new UcobClock(world, UcobQuickmarchScenario.From);
        var stage = new UcobStage(world);

        clock.Move(0f, () => Everyone(role => Group(Vector2.Zero, role)));
        clock.Move(3.8f, () => Everyone(role => state.SideSpot(role)));
        clock.Move(9f, () => Everyone(role => state.SpreadSpot(role)));
        clock.Move(12.5f, () => Everyone(role => state.OutOfThePuddles(role)));
        clock.Move(14.5f, () => Everyone(state.ShakerSpot));

        clock.Move(15f, () => Everyone(HeadForTheLine), jitter: 0f);
        clock.Move(15.8f, () => Everyone(StepIntoLine), jitter: 0f);
        clock.Move(16.6f, () => Everyone(StepIntoLine), jitter: 0f);
        clock.Move(17.2f, () => Everyone(role => role.IsTank() ? StepIntoLine(role) ?? state.WingSpot(role) : null), jitter: 0.1f);

        clock.Move(18.8f, () => Everyone(state.AfterTheShakers));
        clock.Move(22.4f, () => Everyone(role => role.IsTank() ? null : state.WithTheDps(role)));

        Vector2? HeadForTheLine(PartyRole role) => TakeLine(role, Enum.GetValues<PartyRole>().Select(state.ShakerSpot).ToArray());
        Vector2? StepIntoLine(PartyRole role) => TakeLine(role, stage.Positions());
        Vector2? TakeLine(PartyRole role, Vector2?[] carriers)
            => role.IsTank() && !state.WingHolders.Contains(role) ? state.WingLine(role, carriers) : null;
    }
}
