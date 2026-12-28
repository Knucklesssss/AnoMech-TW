using System;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Party;

namespace AnoMech.Scenarios.Ucob.P5;

// Read off the guides (minto's P5 images 13 to 18, tuuf's golden_bahamut_01 to 07). The exaflares are dodged together,
// from beside the first pair into the ground it has burned. X is east, Y is south.
public static class UcobP5Layout
{
    // Along a lane this is halfway between its first two bursts, where the fire bulges least to the side.
    private const float Along = -16f;
    private const float Aside = 6f;
    private const float Tight = 0.5f;

    public static Vector2 Gather(PartyRole role) => UcobMoves.Group(Vector2.Zero, role);

    // minto's tanks take every Akh Morn in the north, off marker 4. tuuf's take the first in the south, and the later
    // ones where the last exaflares were dodged: the party stays at the edge, the tank goes towards the middle.
    public static Vector2 Buster(UcobP5State state, int round, PartyRole role, params PartyRole[] takers)
    {
        var takes = takers.Contains(role);
        if (state.Tuuf && round > 0)
            return UcobMoves.Group(state.Flares[round - 1].Spot(Way(state, round - 1).Lane, takes ? -6.5f : Along), role, Tight);
        var (party, tanks) = state.Tuuf ? (new Vector2(0.5f, -4.7f), new Vector2(0.5f, 5.7f)) : (new Vector2(0f, 3f), new Vector2(0f, -6f));
        return takes ? UcobMoves.Group(tanks, role, Tight) : UcobMoves.Group(party, role);
    }

    public static Vector2 SecondStack(UcobP5State state, PartyRole role) => state.Tuuf ? Buster(state, 1, role) : Gather(role);

    // With so many pairs of arrows up; until theirs is, at the edge everything starts from.
    public static Vector2 BesideLane(UcobP5State state, int round, int pairsUp, PartyRole role)
    {
        var way = Way(state, round);
        return UcobMoves.Group(state.Flares[round].Spot(way.Pair < pairsUp ? way.Beside : 0f, Along), role, Tight);
    }

    // With so many pairs past their second burst. No other lane reaches the middle of one.
    public static Vector2 IntoLane(UcobP5State state, int round, int pairsPast, PartyRole role)
    {
        var way = Way(state, round);
        return UcobMoves.Group(state.Flares[round].Spot(way.Pair < pairsPast ? way.Lane : way.Beside, Along), role, Tight);
    }

    // Down the burned lane, to take him back to the middle.
    public static Vector2 FollowFire(UcobP5State state, int round, PartyRole role)
        => UcobMoves.Group(state.Flares[round].Spot(Way(state, round).Lane, -6f), role);

    // The pair to follow, the lane of it to step into, and where beside that to wait.
    private static (int Pair, float Lane, float Beside) Way(UcobP5State state, int round)
    {
        var set = state.Flares[round];
        // tuuf's three into one: wait on a lane of the last pair, if one lies next to the first.
        if (state.Tuuf)
            foreach (var first in set.Pair(0).Where(OnTheFloor))
                foreach (var last in set.Pair(2).Where(OnTheFloor))
                    if (MathF.Abs(first - last) < 9f) return (0, first, first + Aside * MathF.Sign(last - first));

        // The outermost two barely touch the floor: if they are first, follow the second pair.
        var pair = set.Pair(0).Any(OnTheFloor) ? 0 : 1;
        var lane = set.Pair(pair).MinBy(MathF.Abs);
        // On the inner side, unless the lane there goes up with it.
        var bothInner = set.Pair(pair).All(l => MathF.Abs(l) < 12f);
        return (pair, lane, lane + (bothInner ? Aside : -Aside) * MathF.Sign(lane));

        static bool OnTheFloor(float lane) => MathF.Abs(lane) <= 12f;
    }
}
