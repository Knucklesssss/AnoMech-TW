using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.Ucob.UcobMoves;

namespace AnoMech.Scenarios.Ucob.P3;

public sealed class UcobFellruinAi(string name) : IScenarioAi<UcobFellruinState>
{
    public string Name => name;

    public void Run(UcobFellruinState state, SimWorld world)
    {
        var clock = new UcobClock(world, UcobFellruinScenario.From);
        var stage = new UcobStage(world);

        clock.Move(0f, () => Everyone(role => Group(Vector2.Zero, role)));
        clock.Move(3.5f, () => Everyone(role => state.WithNael(state.Link(UcobBoss.Nael), role)));

        if (state.DynamoFirst)
        {
            clock.Move(9.35f, () => Everyone(role => StepIntoLine(role, atNaelsFeet: true)), jitter: 0f);
            clock.Move(9.6f, () => Everyone(role => StepIntoLine(role) ?? state.ForTheDive(role)), jitter: 0.1f);
        }
        else
        {
            clock.Move(5f, () => Everyone(role => state.ForTheDive(role)));
            clock.Move(9.6f, () => Everyone(role => state.WithNael(state.Nael, role)));
        }

        for (var time = 9.9f; time < 12.6f; time += 0.3f) clock.Move(time, () => Everyone(HoldLineForNow), jitter: 0f);
        clock.Move(12.65f, () => Everyone(role => role.IsTank() ? null : state.HomeLink(role)));
        for (var time = 12.7f; time < 15f; time += 0.3f) clock.Move(time, () => Everyone(TakeLineHome), jitter: 0f);

        clock.Move(16.7f, () => Everyone(role => role.IsTank() ? null : state.ForTheMeteors(role)));
        clock.Move(19.8f, () => Everyone(role => state.BesideBahamut(role)));
        clock.Move(25.5f, () => Only(PartyRole.MainTank, state.TankSpot));

        Vector2? StepIntoLine(PartyRole role, bool atNaelsFeet = false) => role.IsTank() ? state.WingLine(role, stage.Positions(), atNaelsFeet) : null;
        Vector2? HoldLineForNow(PartyRole role) => state.DynamoFirst || !role.IsTank()
            ? TakeLineHome(role)
            : StepIntoLine(role, atNaelsFeet: true) ?? state.WithNael(state.Nael, role);
        Vector2? TakeLineHome(PartyRole role) => role.IsTank() ? StepIntoLine(role, atNaelsFeet: !state.DynamoFirst) ?? state.TankLink(role) : null;
    }
}
