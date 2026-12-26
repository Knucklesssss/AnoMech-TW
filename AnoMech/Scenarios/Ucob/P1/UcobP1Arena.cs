using System;
using System.Numerics;
using AnoMech.Core.Game.Party;

namespace AnoMech.Scenarios.Ucob.P1;

// Spots every part of P1 is laid out from. X is east, Y is south.
public static class UcobP1Arena
{
    // The guide drops a neurolink on 1, then 2, and finishes the boss on 3.
    public static readonly Vector2 Marker1 = new(-8.4f, -4.5f);
    public static readonly Vector2 Marker2 = new(8.8f, -4.4f);
    public static readonly Vector2 Marker3 = new(0f, 9.9f);

    // Liquid Hell is baited along the fence; its puddles then stay clear of the neurolinks.
    private const float EdgeRadius = 18.5f;
    // How far the baiter still runs after the fifth shot: 7y, out of its puddle.
    private const float LastStretch = 21.7f;
    private const float WaitOutside = 4f;

    // Degrees run clockwise from south: 90 is west, 180 north.
    public static Vector2 Edge(float degrees)
    {
        var angle = degrees * MathF.PI / 180f;
        return new Vector2(-MathF.Sin(angle), MathF.Cos(angle)) * EdgeRadius;
    }

    // Where the baiter stands for shot 0-4 of a run from one fence spot to another; 5 is the end.
    public static Vector2 HellBait(float from, float to, int shot)
        => Edge(shot == 5 ? to : from + (to - from - LastStretch) * shot / 4f);

    // Outside the neurolink on the side away from the boss, so the twister drops clear of it.
    public static Vector2 WaitForTwister(Vector2 neurolink, Vector2 boss)
        => neurolink + Vector2.Normalize(neurolink - boss) * WaitOutside;

    // Tanks leave their twister without changing their distance, or the boss would follow them.
    public static Vector2 CircleBoss(Vector2 from, Vector2 boss, float radians)
        => boss + Vector2.Transform(from - boss, Matrix3x2.CreateRotation(radians));

    // H2 baits by default. When someone else does, H2 takes that player's place in the party.
    public static PartyRole PlaceOf(PartyRole role, PartyRole baiter)
        => role == PartyRole.ShieldHealer ? baiter : role;
}
