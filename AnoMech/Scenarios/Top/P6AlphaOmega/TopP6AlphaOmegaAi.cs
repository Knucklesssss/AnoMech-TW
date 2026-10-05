using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.Top.P6AlphaOmega.TopP6AlphaOmegaScenario;

namespace AnoMech.Scenarios.Top.P6AlphaOmega;

public sealed class TopP6AlphaOmegaAi(bool moogle = false) : IScenarioAi<bool>
{
    public string Name => moogle ? "B站莫古力" : "兩點集合／雙坦分離";
    public string? Group => moogle ? "陸服" : "原有";

    public void Run(bool inFirst, SimWorld world)
    {
        var ai = new AiManager(world);
        // Original P6 safe-square timing, shifted by 12.5s; everyone uses NE.
        ai.Move(14.5f, () => Northeast(inFirst ? 6f : 9f), jitter: 0f);
        ai.Move(23f, () => Northeast(inFirst ? 4f : 11f), jitter: 0f);
        if (inFirst)
        {
            ai.Move(27f, () => Northeast(11f), jitter: 0f);
            ai.Move(33f, () => AiMove.Create(null, null,
                new(9f, -9f), new(9f, -9f), new(9f, -9f), new(9f, -9f), new(9f, -9f), new(9f, -9f)).NaturalOrder(), jitter: 0f);
        }
        else
        {
            ai.Move(27f, () => Northeast(9f), jitter: 0f);
            ai.Move(29f, () => Northeast(11f), jitter: 0f);
            ai.Move(31f, () => Northeast(9f), jitter: 0f);
        }

        // Leave after the 32.41s strips: tanks cross inward before the next pulse,
        // are the two nearest at 35.189s, and bait separate 8y circles at 37.592s.
        ai.Move(32.7f, () => AiMove.Create(new(-6f, -6f), new(6f, 6f)).NaturalOrder(), jitter: 0f);
        // Restore first-enmity / farthest tank separation for the two later autos.
        ai.Move(37.8f, () => AiMove.Create(new(0f, -8f), new(0f, 16f),
            new(0f, 6f), new(0f, 6f), new(0f, 6f), new(0f, 6f), new(0f, 6f), new(0f, 6f)).NaturalOrder(), jitter: 0f);
        // Last auto hits at 48.253s. Gather during Unlimited's 48.562–53.555s cast.
        ai.Move(48.3f, () => AiMove.All(Vector2.Zero), jitter: 0f);
    }

    internal static void RunUnlimited(float startAngle, bool clockwise, SimWorld world, bool moogle = false)
    {
        var ai = new AiManager(world);
        // The source is any of the eight waymarks.
        var path = TopP6ClockSpots.UnlimitedBaitPath(startAngle, clockwise);
        for (var step = 0; step < path.Length; step++)
        {
            var destination = path[step];
            ai.Move(FirstPuddleAt + step * PuddleInterval + 0.05f,
                () => AiMove.All(destination), jitter: 0f);
        }
        // Sixth snapshot: immediately head inward toward each clock direction.
        // The short turns leave bait five nearby, so use a deep inner approach
        // rather than cutting through that still-pending circle on the way back.
        ai.Move(LastPuddleAt + 0.05f, () => TopP6ClockSpots.Clock(2f, moogle), jitter: 0f);
        ai.Move(LastPuddleAt + PuddleDelay + 0.05f, () => TopP6ClockSpots.Clock(13.63f, moogle), jitter: 0f);
        // Two proteans are finished; both tanks stand boss-side of the stack.
        ai.Move(SecondProteanAt + 0.05f, () => TopP6ClockSpots.Stack(moogle), jitter: 0f);
    }

    internal static void RunSecondArrow(bool inFirst, SimWorld world)
    {
        var ai = new AiManager(world);
        // Wild Charge has resolved. Separate MT / farthest ST for both autos.
        ai.Move(0.05f, () => AiMove.Create(new(0f, -8f), new(0f, 16f),
            new(0f, 6f), new(0f, 6f), new(0f, 6f), new(0f, 6f), new(0f, 6f), new(0f, 6f)).NaturalOrder(), jitter: 0f);
        // Last auto hits at +8.2s; reuse the opening's NE safe-square route
        // without its Cosmo Dive tank split. This segment ends after the arrows.
        ai.Move(SecondArrowDelay + 2f, () => Northeast(inFirst ? 6f : 9f), jitter: 0f);
        ai.Move(SecondArrowDelay + 10.5f, () => Northeast(inFirst ? 4f : 11f), jitter: 0f);
        if (inFirst)
        {
            ai.Move(SecondArrowDelay + 14.5f, () => Northeast(11f), jitter: 0f);
            ai.Move(SecondArrowDelay + 20.5f, () => Northeast(9f), jitter: 0f);
        }
        else
        {
            ai.Move(SecondArrowDelay + 14.5f, () => Northeast(9f), jitter: 0f);
            ai.Move(SecondArrowDelay + 16.5f, () => Northeast(11f), jitter: 0f);
            ai.Move(SecondArrowDelay + 18.5f, () => Northeast(9f), jitter: 0f);
        }
    }


    private static IAiMove Northeast(float distance) => AiMove.All(new(distance, -distance));
}
