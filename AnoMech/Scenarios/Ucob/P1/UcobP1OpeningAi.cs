using AnoMech.Core.Game.Ai;
using AnoMech.Core.SimObjects;

namespace AnoMech.Scenarios.Ucob.P1;

public sealed class UcobP1OpeningAi(string name) : IScenarioAi<UcobP1State>
{
    public string Name => name;

    public void Run(UcobP1State state, SimWorld world)
    {
        var ai = new AiManager(world);
        ai.Move(UcobP1OpeningLayout.StackAt, () => UcobMoves.Everyone(role => UcobP1OpeningLayout.AfterTwister(state, role)));
        ai.Move(UcobP1OpeningLayout.ReturnAt, () => UcobMoves.Everyone(role => UcobP1OpeningLayout.Home(state, role)));
    }
}
