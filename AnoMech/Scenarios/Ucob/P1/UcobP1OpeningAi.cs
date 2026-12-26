using AnoMech.Core.Game.Ai;
using AnoMech.Core.SimObjects;

namespace AnoMech.Scenarios.Ucob.P1;

public sealed class UcobP1OpeningAi : IScenarioAi<UcobP1State>
{
    public string Name => "攻略";

    public void Run(UcobP1State state, SimWorld world)
    {
        var ai = new AiManager(world);
        ai.Move(UcobP1OpeningLayout.StackAt, () => UcobP1Moves.Everyone(role => UcobP1OpeningLayout.AfterTwister(state, role)));
        ai.Move(UcobP1OpeningLayout.ReturnAt, () => UcobP1Moves.Everyone(role => UcobP1OpeningLayout.Home(role)));
    }
}
