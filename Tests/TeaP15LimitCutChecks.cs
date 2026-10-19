using System.Numerics;
using AnoMech.Core.Combat;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Party;
using AnoMech.Scenarios.Tea.P15LimitCut;
using static AnoMech.Scenarios.Tea.P15LimitCut.TeaP15LimitCutRules;

internal static class TeaP15LimitCutChecks
{
    private const float AiJitter = 0.3f;
    private const float RunSpeed = 6f;
    private const float ArenaRadius = 20f;

    public static void Run()
    {
        CheckHandleSteps();
        CheckHawkGeometry();
        CheckForgottenArmsLength();
        CheckFirstGroupSideMatchesTheLogs();
        CheckChaserMatchesTheLog();
        foreach (var pattern in Enum.GetValues<HawkPattern>())
        {
            CheckHawkSafety(pattern);
            CheckCleaves(pattern);
            CheckWrongFacing(pattern);
            CheckEvenStayingInStack(pattern);
            CheckArrivals(pattern);
            CheckInsideArena(pattern);
            CheckMoves(pattern);
            CheckTravelledPositions(pattern);
            CheckStackWaitsForTheBlast(pattern);
        }
        CheckState();
        CheckArmsLengthIsVisibleToScenario();
        Console.WriteLine("TEA P1.5 checks passed.");
    }

    private static void CheckHandleSteps()
    {
        var steps = Enumerable.Range(1, 8).Select(HandleStep).ToArray();
        Check(steps.SequenceEqual([1, 1, 3, 3, 4, 4, 5, 5]), "1211 handle steps are 1,1,3,3,4,4,5,5.");
        int[] gaps = [steps[0], steps[2] - steps[0], steps[4] - steps[2], steps[6] - steps[4]];
        Check(gaps.SequenceEqual([1, 2, 1, 1]), "Gaps between pairs read 1-2-1-1.");
    }

    private static void CheckHawkGeometry()
    {
        Check(Near(StepCenter(HawkPattern.North, 0), new Vector2(0, -HawkOffset)), "North pattern starts due north.");
        foreach (var p in Enum.GetValues<HawkPattern>())
        for (var step = 0; step < 4; step++)
        {
            var a = StepCenter(p, step);
            var b = StepCenter(p, step + 1);
            Check(a.X * b.Y - a.Y * b.X > 0, "Each step turns clockwise on a north-up map.");
            Check(Near(StepCenter(p, step + 4), -a), "Step k+4 is the diagonal partner of step k.");
        }
        Check(HawkCenters(HawkPattern.East, 4).SequenceEqual([Vector2.Zero]) && HawkCenters(HawkPattern.East, 9).SequenceEqual([Vector2.Zero]),
            "Shots 5 and 10 hit the middle.");
    }

    private static void CheckChaserMatchesTheLog()
    {
        Check(TeleportLead == 1.2f && ChaserBehindDistance == 2f, "The chaser lands 2 y behind its target 1.2 s before the hit, as in the April TEA log.");
    }

    // Every TEA pull in the user's April-May logs: the group takes the NW..E half of the first axis.
    private static void CheckFirstGroupSideMatchesTheLogs()
    {
        Check(Near(StepCenter(HawkPattern.North, 0), new Vector2(0, -HawkOffset)), "N/S axis: the group starts north.");
        Check(Near(StepCenter(HawkPattern.NorthEast, 0), OnRing(MathF.PI * 3f / 4f, HawkOffset)), "NE/SW axis: the group starts north-east.");
        Check(Near(StepCenter(HawkPattern.East, 0), new Vector2(HawkOffset, 0)), "E/W axis: the group starts east, then south-east.");
        Check(Near(StepCenter(HawkPattern.East, 1), OnRing(MathF.PI / 4f, HawkOffset)), "E/W axis: step 1 is south-east.");
        Check(Near(StepCenter(HawkPattern.NorthWest, 0), OnRing(-MathF.PI * 3f / 4f, HawkOffset)), "NW/SE axis: the group starts north-west.");
    }

    private static void CheckForgottenArmsLength()
        => Check(OddRadius + AlphaSwordKnockback > ArenaRadius, "An odd number without arm's length is knocked out of the arena.");

    private static void CheckHawkSafety(HawkPattern p)
    {
        for (var shot = 0; shot < HawkTimes.Length; shot++)
        for (var n = 1; n <= 8; n++)
        {
            var spot = Destination(p, n, HawkTimes[shot]);
            foreach (var c in HawkCenters(p, shot))
                Check(Vector2.Distance(spot, c) >= HawkRadius + AiJitter, $"{p} #{n} clears hawk blaster {shot + 1} by the AI jitter.");
        }
    }

    private static void CheckCleaves(HawkPattern p)
    {
        for (var n = 1; n <= 8; n += 2)
        {
            var facing = HandleFacing(p, n);
            var chaser = ChaserTeleport(HandleSpot(p, n), facing);
            var alpha = HitTime(n);
            Check(InsideAlphaSword(chaser, facing, Destination(p, n, alpha)), $"{p} alpha sword hits #{n}.");
            for (var m = 1; m <= 8; m++)
                if (m != n) Check(!InsideAlphaSword(chaser, facing, Destination(p, m, alpha)), $"{p} alpha sword on #{n} misses #{m}.");

            var charge = HitTime(n + 1);
            var target = Destination(p, n + 1, charge);
            var rotation = FaceToward(chaser, target);
            Check(InsideBlassty(chaser, rotation, target), $"{p} charge hits #{n + 1}.");
            for (var m = 1; m <= 8; m++)
                if (m != n + 1) Check(!InsideBlassty(chaser, rotation, Destination(p, m, charge)), $"{p} charge on #{n + 1} misses #{m}.");
        }
    }

    private static void CheckWrongFacing(HawkPattern p)
    {
        for (var n = 1; n <= 8; n += 2)
        {
            var inward = HandleFacing(p, n) + MathF.PI;
            var chaser = ChaserTeleport(HandleSpot(p, n), inward);
            Check(InsideAlphaSword(chaser, inward, Destination(p, n + 1, HitTime(n))), $"{p} #{n} facing inward drags the cleave onto #{n + 1}.");
        }
    }

    private static void CheckEvenStayingInStack(HawkPattern p)
    {
        for (var n = 2; n <= 8; n += 2)
        {
            var charge = HitTime(n);
            var chaser = ChaserTeleport(HandleSpot(p, n - 1), HandleFacing(p, n - 1));
            var stack = GroupSpot(p, charge);
            Check(InsideBlassty(chaser, FaceToward(chaser, stack), stack), $"{p} #{n} staying in the stack pulls the charge through it.");
        }
    }

    private static void CheckArrivals(HawkPattern p)
    {
        for (var n = 1; n <= 8; n++)
        {
            var peel = PeelOffTime(n);
            var from = Destination(p, n, peel - 0.01f);
            Check(peel + Vector2.Distance(from, HandleSpot(p, n)) / RunSpeed <= BraceTime(n), $"{p} #{n} reaches the handle spot before bracing.");
            Check(BraceTime(n) < HitTime(n) - TeleportLead, $"#{n} braces before the chaser teleports.");
        }
    }

    private static void CheckInsideArena(HawkPattern p)
    {
        for (var n = 1; n <= 8; n++)
        for (var t = 0f; t <= 30f; t += 0.05f)
            Check(Destination(p, n, t).Length() <= ArenaRadius - 0.5f, $"{p} #{n} stays inside the arena.");
    }

    private static void CheckMoves(HawkPattern p)
    {
        for (var n = 1; n <= 8; n++)
        {
            Check(MoveAt(p, n, MoveTimes[0], null) == OnRing(StartAngle(p), OpeningLean), "Everyone starts stacked near the middle, leaning toward the first blast.");
            for (var t = 0.5f; t <= 30f; t += 0.05f)
                if (Destination(p, n, t) != Destination(p, n, t - 0.05f))
                    Check(MoveTimes.Any(m => m > t - 0.05f && m <= t), $"{p} #{n} only changes destination at a scheduled move time.");
            for (var i = 1; i < MoveTimes.Count; i++)
            {
                var moved = Destination(p, n, MoveTimes[i]) != Destination(p, n, MoveTimes[i - 1]);
                Check(MoveAt(p, n, MoveTimes[i], MoveTimes[i - 1]).HasValue == moved, $"{p} #{n} gets a move order only when its destination changes.");
            }
        }
    }

    private static void CheckState()
    {
        foreach (var role in Enum.GetValues<PartyRole>())
        for (var number = 1; number <= 8; number++)
        {
            var state = new TeaP15LimitCutState(new TeaP15LimitCutStateOverrides { PlayerNumber = number, Pattern = HawkPattern.East }, role);
            Check(state.Order.Distinct().Count() == 8, "Every role holds exactly one number.");
            Check(state.Order[number - 1] == role && state.NumberOf(role) == number, "The player's chosen number sticks.");
            Check(state.Pattern == HawkPattern.East, "The chosen hawk pattern sticks.");
        }

        foreach (var bad in new int?[] { null, 0, 9, -3 })
        {
            var state = new TeaP15LimitCutState(new TeaP15LimitCutStateOverrides { PlayerNumber = bad }, PartyRole.CasterDps);
            Check(Enum.IsDefined(state.Pattern) && state.NumberOf(PartyRole.CasterDps) is >= 1 and <= 8 && state.Order.Distinct().Count() == 8,
                "Unset or out-of-range overrides still produce a valid run.");
        }

        var shared = MultiplayerOverrides.Sanitize(new TeaP15LimitCutStateOverrides { PlayerNumber = 3, Pattern = HawkPattern.NorthEast });
        Check(shared.PlayerNumber == null && shared.Pattern == HawkPattern.NorthEast, "The host's own number is not sent to clients; the hawk pattern is.");
    }

    private static void CheckTravelledPositions(HawkPattern p)
    {
        for (var shot = 0; shot < HawkTimes.Length; shot++)
        for (var n = 1; n <= 8; n++)
        {
            var at = Travelled(p, n, HawkTimes[shot]);
            foreach (var c in HawkCenters(p, shot))
                Check(Vector2.Distance(at, c) >= HawkRadius + AiJitter, $"{p} #{n} running between spots clears hawk blaster {shot + 1}.");
        }
        for (var n = 1; n <= 8; n += 2)
        {
            var facing = HandleFacing(p, n);
            var chaser = ChaserTeleport(Travelled(p, n, HitTime(n) - TeleportLead), facing);
            var alpha = HitTime(n);
            for (var m = 1; m <= 8; m++)
                if (m != n) Check(ClearOf(q => InsideAlphaSword(chaser, facing, q), Travelled(p, m, alpha)), $"{p} alpha sword on #{n} misses #{m} on the move.");
            var charge = HitTime(n + 1);
            var rotation = FaceToward(chaser, Travelled(p, n + 1, charge));
            for (var m = 1; m <= 8; m++)
                if (m != n + 1) Check(ClearOf(q => InsideBlassty(chaser, rotation, q), Travelled(p, m, charge)), $"{p} charge on #{n + 1} misses #{m} on the move.");
        }
    }

    private static void CheckStackWaitsForTheBlast(HawkPattern p)
    {
        for (var step = 0; step <= 6; step++)
        {
            var blast = HawkTimes[step < 4 ? step : step + 1];
            Check(GroupSpot(p, blast + ReactionDelay - 0.05f) != StepCenter(p, step), $"{p} the stack waits for step {step}'s blast before moving in.");
            Check(GroupSpot(p, blast + ReactionDelay) == StepCenter(p, step), $"{p} the stack moves into step {step} once it has seen the blast.");
        }
    }

    private static Vector2 Travelled(HawkPattern p, int n, float time)
    {
        var position = Destination(p, n, MoveTimes[0]);
        for (var i = 1; i < MoveTimes.Count && MoveTimes[i] <= time; i++)
        {
            var until = i + 1 < MoveTimes.Count ? MathF.Min(MoveTimes[i + 1], time) : time;
            position = Toward(position, Destination(p, n, MoveTimes[i]), (until - MoveTimes[i]) * RunSpeed);
        }
        return position;
    }

    private static Vector2 Toward(Vector2 from, Vector2 to, float step)
    {
        var offset = to - from;
        var length = offset.Length();
        return length <= step ? to : from + offset / length * step;
    }

    private static bool ClearOf(Func<Vector2, bool> inside, Vector2 point)
        => !inside(point) && Enumerable.Range(0, 8).All(i => !inside(point + OnRing(i * MathF.PI / 4f, AiJitter)));

    private static void CheckArmsLengthIsVisibleToScenario()
    {
        var dragoon = new DragoonCombat();
        Check(!dragoon.HasActiveStatus(1209), "No arm's length before pressing it.");
        dragoon.TryUse(7548, false, false, true);
        Check(dragoon.HasActiveStatus(1209), "The player's own arm's length shows up as an active job status.");
        dragoon.Advance(6.1);
        Check(!dragoon.HasActiveStatus(1209), "Arm's length stops counting once it runs out.");
    }

    private static bool Near(Vector2 a, Vector2 b) => Vector2.Distance(a, b) < 1e-3f;

    private static void Check(bool value, string message)
    {
        if (!value) throw new Exception(message);
    }
}
