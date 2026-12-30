using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Party;
using static AnoMech.Scenarios.Ucob.UcobMoves;
using static AnoMech.Scenarios.Ucob.UcobRules;

namespace AnoMech.Scenarios.Ucob.P2;

// minto's, read off the user's guide (P2 images). X is east, Y is south. Moved from the drawing: the third circle
// lies nearer marker 2, clear of the second.
public static class UcobP2Layout
{
    public static readonly Vector2 Three = new(0f, 9.9f);
    public static readonly Vector2 Four = Vector2.Zero;
    public static readonly Vector2 MarkerA = new(0f, -7.7f);
    public static readonly Vector2 MarkerB = new(17.6f, -8.2f);
    public static readonly Vector2 MarkerC = new(-6.8f, 17.7f);
    public static readonly Vector2 BesideTwo = new(7f, -4.8f);
    // Nael's tank stands here; following at 4.5y she stops just south of marker A.
    public static readonly Vector2 TankSpot = new(0f, -8.5f);
    public static readonly Vector2 NaelSpot = new(0f, -4f);

    public static readonly Vector2 KnockbackSpot = new(0f, 9f);
    // Still in the first fire, but a step nearer the way out of the circle on marker 3.
    public static readonly Vector2 EdgeOfThree = new(0f, 7.4f);
    // Out of the circle on marker 4, towards marker 3.
    public static readonly Vector2 OffFour = new(0f, 6.8f);
    // Alone with the third fire, or the second.
    public static readonly Vector2 AwayFromFire = new(-8f, 3f);

    // The second diver's first hypernova; the next falls on the way to marker C.
    public static readonly Vector2 SouthNova = new(0f, 13.9f);
    private static readonly Vector2 WestOfMarkerC = new(-8.8f, 16.6f);

    private const float ChariotDistance = 10f;
    private const float DynamoDistance = 2.5f;

    // Distance from the pillar and degrees clockwise from south.
    private static readonly (float Radius, float Degrees)[] ConeGaps =
        [(9f, 22.5f), (9f, -22.5f), (18f, 22.5f), (18f, -22.5f), (9f, 67.5f), (9f, -67.5f), (18f, 67.5f), (18f, -67.5f)];

    // Three by three around Nael.
    private static readonly Vector2[] RavenSpread =
        [new(0f, 1f), new(0f, -9f), new(-5f, 1f), new(5f, 1f), new(-5.1f, -4f), new(5.1f, -4f), new(-5f, -9f), new(5f, -9f)];

    // Out of the third round's first circle, back with the party before the last one drops; from a circle
    // left where a chariot was dodged it is too far, and they wait there.
    public static bool InReachOfTheParty(UcobP2State state) => Vector2.Distance(state.Whites[2], Four) < 4f;

    // The party gathers clear of a white circle that dropped on someone out of place.
    public static Vector2 ClearOfCircle(Vector2 center, Vector2 circle) => ClearOf(center, circle, 5.3f);

    public static Vector2 ConeSpread(int wave, PartyRole role)
    {
        var (radius, degrees) = ConeGaps[(int)role];
        return Polar(radius, degrees - wave * 22.5f);
    }

    public static Vector2 Home(UcobP2State state, PartyRole role)
        => role == state.CurrentTank ? TankSpot : Group(Four, role);

    // Where the second dive's line is fixed. With a dragon due south among the first two, their dive passes over marker C.
    public static Vector2 SecondBait(UcobP2State state) => state.Dragons[1].Spot == 4 ? WestOfMarkerC : MarkerC;

    // Where the third round's second circle is dropped: south-east when the first one fell on marker A, on Nael's tank.
    public static Vector2 ThirdRoundStack(UcobP2State state) => Vector2.Distance(state.Whites[2], MarkerA) < 5.3f ? new Vector2(8f, 3f) : MarkerA;

    // Where the two lightning players of a round go, west one first; null for the rest.
    public static Vector2? Lightning(UcobP2State state, int round, PartyRole role)
    {
        var pair = state.Lightning[round];
        if (!pair.Contains(role)) return null;
        var west = pair[0] == role;
        switch (round)
        {
            // The first two rounds have Nael's lines around them, so her tank keeps her where she is.
            case 0 when role != state.CurrentTank: return new Vector2(west ? -5.3f : 5.3f, -5.6f);
            case 1 when role != state.CurrentTank: return new Vector2(west ? -9f : 9f, 2f);
            case 0 or 1: return TankSpot;
            // Whoever still needs a circle waits by it: on marker A, or beside one that fell in the south.
            case 2 when role == state.Dooms[1][1]: return state.Whites[3];
            case 2 when role == state.Dooms[1][2] && state.Whites[4].Y > 3f: return new Vector2(8f, 8f);
            case 2: return west && !pair.Contains(state.Dooms[1][1]) ? new Vector2(4.5f, -14f) : new Vector2(13.5f, -1f);
            default: return west ? new Vector2(-7.5f, 7f) : new Vector2(8f, 3f);
        }
    }

    // Where to be for one move of a line; the raven dive decides where Nael stands for the next.
    public static Vector2 Answer(UcobP2State state, int quote, int step, PartyRole role)
    {
        var moves = state.Quotes[quote].Moves;
        var toward = Vector2.Distance(state.Nael, Four) < 0.5f ? Three : Four;
        return moves[step] switch
        {
            UcobNaelMove.RavenDive => RavenSpread[(int)role],
            UcobNaelMove.IronChariot => Group(Toward(state.Nael, toward, ChariotDistance), role),
            // Marker 4 is inside the ring while her tank holds her in place.
            UcobNaelMove.LunarDynamo when Vector2.Distance(state.Nael, NaelSpot) < 0.8f => Home(state, role),
            UcobNaelMove.LunarDynamo => Group(Toward(state.Nael, toward, DynamoDistance), role),
            _ => Group(Four, role),
        };
    }
}
