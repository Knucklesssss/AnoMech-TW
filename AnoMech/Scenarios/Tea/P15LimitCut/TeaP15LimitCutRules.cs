using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace AnoMech.Scenarios.Tea.P15LimitCut;

// Named after the side the first 1211 group takes. The user's TW group always takes the NW..E half
// (every TEA pull in their April-May ACT logs); BossMod's W..NE differs on the E/W axis.
public enum HawkPattern { North, NorthEast, East, NorthWest }

// Geometry from BossMod TEA (P2Intermission/LimitCut), times from cactbot's timeline,
// shifted so the limit cut icons land at t=3. The scenario timeline repeats these
// times as literals; keep both in step.
public static class TeaP15LimitCutRules
{
    public const float HawkOffset = 14f;
    public const float HawkRadius = 10f;
    public const float OddRadius = 18.5f;
    // Inside the chaser's landing spot (OddRadius - ChaserBehindDistance) so the charge
    // runs inward, and past 12.75 so the next diagonal pair misses by the AI jitter.
    public const float EvenRadius = 13f;
    // TEA log 2026-04-14 (pull 13, clear): the chaser warps in 1.2 s before each alpha sword,
    // landing 2.0 y behind the target along the target's facing at that moment.
    public const float ChaserBehindDistance = 2f;
    public const float TeleportLead = 1.2f;
    public const float AlphaSwordHalfAngle = MathF.PI / 4f;
    public const float AlphaSwordLength = 30f;
    public const float BlasstyHalfWidth = 5f;
    public const float BlasstyLength = 55f;
    public const float AlphaSwordKnockback = 5f;
    public const float BlasstyKnockback = 20f;
    public const float BraceLead = 1.5f;
    // Leaning toward the first blast lets the stack reach it before the second one lands beside the path.
    public const float OpeningLean = 3f;
    // Players run in once they see the blast go off. Past 0.5 the opening run to step 0
    // is still on its way when the second blast lands beside it.
    public const float ReactionDelay = 0.5f;

    public static readonly float[] HawkTimes = [5.1f, 7.3f, 9.5f, 11.7f, 13.9f, 16.1f, 18.3f, 20.6f, 22.8f, 25.0f];
    public static readonly float[] HitTimes = [12.5f, 14.0f, 17.2f, 18.7f, 21.9f, 23.4f, 26.5f, 28.0f];

    // Step k is hit by shot k for the first four steps; the middle blast (shot 5) shifts the rest by one.
    private static readonly (float Time, int Step)[] GroupMoves =
        [(0.5f, -1), .. Enumerable.Range(0, 7).Select(step => (HawkTimes[step < 4 ? step : step + 1] + ReactionDelay, step))];

    public static IReadOnlyList<float> MoveTimes { get; } = GroupMoves.Select(m => m.Time)
        .Concat(Enumerable.Range(1, 8).Select(RejoinTime))
        .Distinct()
        .Order()
        .ToArray();

    public static float StartAngle(HawkPattern pattern) => pattern switch
    {
        HawkPattern.North => MathF.PI,
        HawkPattern.NorthEast => MathF.PI * 3f / 4f,
        HawkPattern.East => MathF.PI / 2f,
        HawkPattern.NorthWest => -MathF.PI * 3f / 4f,
        _ => throw new ArgumentOutOfRangeException(nameof(pattern)),
    };

    public static float StepAngle(HawkPattern pattern, int step) => StartAngle(pattern) - step * MathF.PI / 4f;

    public static Vector2 OnRing(float angle, float radius) => new(MathF.Sin(angle) * radius, MathF.Cos(angle) * radius);

    public static Vector2 StepCenter(HawkPattern pattern, int step) => OnRing(StepAngle(pattern, step), HawkOffset);

    // Shots 6-9 repeat the axes of 1-4; a diagonal pair makes that the same as continuing clockwise.
    public static IReadOnlyList<Vector2> HawkCenters(HawkPattern pattern, int shot)
    {
        if (shot is 4 or 9) return [Vector2.Zero];
        var center = StepCenter(pattern, shot < 4 ? shot : shot - 1);
        return [center, -center];
    }

    public static bool IsHitByHawk(HawkPattern pattern, int shot, Vector2 position)
        => HawkCenters(pattern, shot).Any(c => Vector2.Distance(c, position) < HawkRadius);

    public static int HandleStep(int number) => number switch
    {
        1 or 2 => 1,
        3 or 4 => 3,
        5 or 6 => 4,
        7 or 8 => 5,
        _ => throw new ArgumentOutOfRangeException(nameof(number)),
    };

    public static bool IsOdd(int number) => number % 2 == 1;

    public static float HitTime(int number) => HitTimes[number - 1];

    public static float BraceTime(int number) => HitTime(number) - BraceLead;

    public static float HandleFacing(HawkPattern pattern, int number) => StepAngle(pattern, HandleStep(number));

    public static Vector2 HandleSpot(HawkPattern pattern, int number)
        => OnRing(HandleFacing(pattern, number), IsOdd(number) ? OddRadius : EvenRadius);

    // Odd numbers stand where the stack arrives; even numbers wait until the stack moves on,
    // because the next diagonal pair still clips EvenRadius before it fires.
    public static float PeelOffTime(int number)
    {
        var step = HandleStep(number) + (IsOdd(number) ? 0 : 1);
        return GroupMoves.First(m => m.Step == step).Time;
    }

    // A pair rejoins together after the charge, so the odd number never walks across it.
    // The step-4 pair waits for #8: the way back to the stack crosses the middle blast at 25.0
    // and then the #8 charge, while its own spot is clear of both.
    public static float RejoinTime(int number)
        => HandleStep(number) == 4 ? HitTime(8) + 0.1f : HitTime(IsOdd(number) ? number + 1 : number) + 0.1f;

    public static Vector2 GroupSpot(HawkPattern pattern, float time)
    {
        var step = -1;
        foreach (var move in GroupMoves)
            if (move.Time <= time) step = move.Step;
        return step < 0 ? OnRing(StartAngle(pattern), OpeningLean) : StepCenter(pattern, step);
    }

    public static Vector2 Destination(HawkPattern pattern, int number, float time)
        => time >= PeelOffTime(number) && time < RejoinTime(number)
            ? HandleSpot(pattern, number)
            : GroupSpot(pattern, time);

    // Re-issuing an unchanged destination would re-face the doppel toward its travel direction.
    public static Vector2? MoveAt(HawkPattern pattern, int number, float time, float? previousTime)
    {
        var destination = Destination(pattern, number, time);
        return previousTime is { } before && Destination(pattern, number, before) == destination ? null : destination;
    }

    public static Vector2 ChaserTeleport(Vector2 targetPosition, float targetRotation)
        => targetPosition - Forward(targetRotation) * ChaserBehindDistance;

    public static float FaceToward(Vector2 from, Vector2 to) => MathF.Atan2(to.X - from.X, to.Y - from.Y);

    public static bool InsideAlphaSword(Vector2 apex, float rotation, Vector2 point)
    {
        var offset = point - apex;
        var length = offset.Length();
        if (length > AlphaSwordLength) return false;
        if (length < 1e-4f) return true;
        return Vector2.Dot(offset / length, Forward(rotation)) >= MathF.Cos(AlphaSwordHalfAngle);
    }

    public static bool InsideBlassty(Vector2 origin, float rotation, Vector2 point)
    {
        var offset = point - origin;
        var forward = Forward(rotation);
        var along = Vector2.Dot(offset, forward);
        var across = Vector2.Dot(offset, new Vector2(forward.Y, -forward.X));
        return along is >= 0f and <= BlasstyLength && MathF.Abs(across) <= BlasstyHalfWidth;
    }

    private static Vector2 Forward(float rotation) => new(MathF.Sin(rotation), MathF.Cos(rotation));
}
