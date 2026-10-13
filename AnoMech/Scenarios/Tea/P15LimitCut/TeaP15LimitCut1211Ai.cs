using System.Linq;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.Tea.P15LimitCut.TeaP15LimitCutRules;

namespace AnoMech.Scenarios.Tea.P15LimitCut;

public sealed class TeaP15LimitCut1211Ai : IScenarioAi<TeaP15LimitCutState>
{
    public string Name => "1211";

    private TeaP15LimitCutState state = null!;
    private SimWorld world = null!;

    public void Run(TeaP15LimitCutState s, SimWorld w)
    {
        state = s;
        world = w;
        var ai = new AiManager(world);
        float? previous = null;
        foreach (var time in MoveTimes)
        {
            var before = previous;
            ai.Move(time, () => MovesAt(time, before));
            previous = time;
        }
        for (var number = 1; number <= 8; number++)
        {
            var n = number;
            world.Events.Add(BraceTime(n), () => FaceOutwardWithArmsLength(n));
        }
    }

    private IAiMove MovesAt(float time, float? before)
        => AiMove.Create(Enumerable.Range(1, 8).Select(n => MoveAt(state.Pattern, n, time, before)).ToArray())
            .Assignments(state.Order);

    private void FaceOutwardWithArmsLength(int number)
    {
        var role = state.Order[number - 1];
        if (MultiplayerContext.IsHumanControlled((int)role)) return;
        if (world.Party.Get(role) is not SimPartyNpc npc || !npc.IsAlive()) return;
        npc.SetRotation(HandleFacing(state.Pattern, number));
        npc.AddStatus(TeaConstants.StatusId.ArmsLength, 6f);
    }
}
