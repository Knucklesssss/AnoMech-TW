using System.Linq;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.SimObjects;

namespace AnoMech.Scenarios.Tea.P2;

public sealed class TeaP2MissileSepAi : IScenarioAi<TeaP2MissileState>
{
    public string Name => "sep改";

    public void Run(TeaP2MissileState state, SimWorld world)
    {
        var ai = new AiManager(world);
        float? previous = null;
        foreach (var time in TeaP2MissileLayout.MoveTimes)
        {
            var before = previous;
            ai.Move(time, () => MovesAt(state, time, before));
            previous = time;
        }
    }

    private static IAiMove MovesAt(TeaP2MissileState state, float time, float? before)
        => AiMove.Create(Enumerable.Range(0, 8).Select(i => TeaP2MissileLayout.MoveAt(state, (PartyRole)i, time, before)).ToArray())
            .NaturalOrder();
}
