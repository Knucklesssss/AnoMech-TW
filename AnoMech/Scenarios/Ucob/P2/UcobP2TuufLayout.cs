using System;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Party;
using static AnoMech.Scenarios.Ucob.UcobMoves;
using static AnoMech.Scenarios.Ucob.UcobRules;

namespace AnoMech.Scenarios.Ucob.P2;

// tuuf's, read off the pictures of the guide. X is east, Y is south. Moved from the drawings: the dive baits, to hold
// for every set of dragons, and the northern lightning, whose way back would lead over the last circle.
public static class UcobP2TuufLayout
{
    // Nael's tank stands here; following at 4.5y she stops just north of the middle.
    public static readonly Vector2 TankSpot = new(0f, -7.2f);
    public static readonly Vector2 NaelSpot = new(0f, -2.7f);
    // In the dynamo's ring and in the beam; out of the chariot is in the south.
    public static readonly Vector2 Middle = new(0f, 1.6f);
    private static readonly Vector2 South = new(0f, 9.8f);
    public static readonly Vector2 Northwest = new(-4.8f, -5.6f);
    public static readonly Vector2 Northeast = new(4.9f, -5.6f);

    public static readonly Vector2 AloneWithTheSecondFire = new(8.7f, 0.5f);
    public static readonly Vector2 AwayFromTheThirdFire = new(-4f, -7f);
    public static readonly Vector2 UnderTheThirdFire = new(0.5f, 1.4f);
    public static readonly Vector2 UnderTheFourthFire = new(0.2f, -1.2f);

    // Out of the first two dives, all of them together.
    public static readonly Vector2 BetweenTheDives = new(-2f, -1f);
    public static readonly Vector2 ThirdBait = new(-18f, 6f);
    private static readonly Vector2 InTheDives = new(-0.3f, -0.8f);
    private static readonly Vector2 AsideWithNael = new(3.5f, -6.4f);

    // Distance from the pillar and degrees clockwise from south; the second wave turns everyone away from south.
    private static readonly (float Radius, float Degrees)[] ConeGaps =
        [(9f, 112.5f), (9f, -157.5f), (18f, 22.5f), (18f, -22.5f), (9f, 67.5f), (9f, -67.5f), (18f, 67.5f), (18f, -67.5f)];

    // The off tank takes the lunar dive in the north.
    private static readonly Vector2[] ClearOfTheLunarDive =
    [
        new(-5.8f, -2.5f), new(0f, -8.7f), new(-4.8f, 0.9f), new(3.8f, 2.5f),
        new(-5.8f, -0.4f), new(5.2f, -0.8f), new(-7.3f, -1.3f), new(6.7f, 0.5f),
    ];

    private static readonly Vector2[] RavenSpread =
    [
        new(-2.2f, -7.2f), new(3.3f, -7.2f), new(-9.5f, -2.4f), new(9.5f, -2.1f),
        new(-4.2f, -0.2f), new(4.8f, 0.4f), new(-6.8f, 5.7f), new(7.5f, 6.6f),
    ];

    private static readonly Vector2[] StreamSpread =
    [
        new(10.5f, -4f), new(5.2f, -7.6f), new(1.8f, 0.2f), new(-1f, 4.4f),
        new(-6f, 4f), new(-1f, -7.3f), new(6.6f, -0.9f), new(-5.4f, -1.1f),
    ];

    public static Vector2 ConeSpread(int wave, PartyRole role)
    {
        var (radius, degrees) = ConeGaps[(int)role];
        return Polar(radius, degrees + MathF.Sign(degrees) * wave * 22.5f);
    }

    public static Vector2 AsideFromTheLunarDive(PartyRole role) => ClearOfTheLunarDive[(int)role];

    public static Vector2 Home(UcobP2State state, PartyRole role)
        => role == state.CurrentTank ? TankSpot : Group(Middle, role);

    // Nael comes after her tank; back at the tank spot they leave her in the middle, facing north.
    public static Vector2 BringNaelIn(UcobP2State state, PartyRole role)
        => role == state.CurrentTank ? new Vector2(0f, 3f) : Group(Middle, role);

    // The first round's circles fall one after another along this way, from wherever her line left the party.
    public static Vector2 OnTheWayRound(UcobP2State state, int step)
        => (step + (state.Quotes[0].Moves[1] == UcobNaelMove.IronChariot ? 0 : 1)) switch { 0 => South, 1 => Middle, 2 => Northwest, _ => Northeast };

    // Where the two lightning players of the first three rounds go, west one first; null for the rest.
    public static Vector2? Lightning(UcobP2State state, int round, PartyRole role)
    {
        var pair = state.Lightning[round];
        if (!pair.Contains(role)) return null;
        var west = pair[0] == role;
        switch (round)
        {
            case 0: return state.Nael + new Vector2(west ? -4.4f : 4.4f, -2.55f);
            case 1 when role == state.CurrentTank: return TankSpot;
            case 1: return west ? new Vector2(-9.5f, 3.9f) : new Vector2(5.2f, 8.7f);
            // Whoever still needs a circle waits by it: on the second one, or beside one that fell in the south.
            case 2 when role == state.Dooms[1][1]: return state.Whites[3];
            case 2 when role == state.Dooms[1][2] && state.Whites[4].Y > 3f: return new Vector2(-9f, 9.5f);
            case 2 when role == state.Dooms[1][0] && !UcobP2Layout.InReachOfTheParty(state): return new Vector2(9f, 9.5f);
            default: return west && !pair.Contains(state.Dooms[1][1]) ? new Vector2(2.5f, -13.5f) : new Vector2(11.9f, -4.1f);
        }
    }

    // Where to be for one move of a line. After a raven dive everyone keeps to their own side of her.
    public static Vector2 Answer(UcobP2State state, int quote, int step, PartyRole role)
    {
        var moves = state.Quotes[quote].Moves;
        var afterRavenDive = moves[0] == UcobNaelMove.RavenDive;
        return moves[step] switch
        {
            UcobNaelMove.RavenDive => RavenSpread[(int)role],
            UcobNaelMove.IronChariot when afterRavenDive => OwnSide(state.Nael, role),
            UcobNaelMove.IronChariot => Group(Toward(state.Nael, South, 12.5f), role),
            UcobNaelMove.LunarDynamo => Group(Toward(state.Nael, Middle, afterRavenDive ? 2.5f : 4.3f), role),
            _ => Group(Middle, role),
        };
    }

    // Whoever she landed on runs outward.
    private static Vector2 OwnSide(Vector2 nael, PartyRole role)
    {
        var spot = RavenSpread[(int)role];
        return Vector2.Distance(spot, nael) < 1f ? Toward(nael, nael * 2f, 9.5f) : ClearOf(spot, nael, 9.5f);
    }

    // Once the fourth fire has hit, the party steps out of the circle on Nael's side and the lightning far out on the others.
    public static Vector2 PastTheCircle(UcobP2State state) => Toward(state.Whites[5], state.Nael, 6.6f);

    public static Vector2? LastLightning(UcobP2State state, PartyRole role)
    {
        if (!state.Lightning[3].Contains(role)) return null;
        var toNael = Toward(Vector2.Zero, state.Nael - state.Whites[5], 11f);
        var (one, other) = (state.Whites[5] + Turn(toNael, 110f), state.Whites[5] + Turn(toNael, -110f));
        return state.Lightning[3][0] == role == one.X < other.X ? one : other;
    }

    // The party stays where it is unless a circle drops on it, then steps aside, keeping off the one still needed.
    public static Vector2 OutOfTheCircle(Vector2 stack, Vector2 dropped, Vector2 needed)
        => Vector2.Distance(stack, dropped) >= 5.3f ? stack
            : Enumerable.Range(0, 24).Select(i => dropped + Polar(6.2f, i * 15f))
                .Where(spot => Vector2.Distance(spot, needed) >= 4.5f)
                .MinBy(spot => Vector2.Distance(spot, Middle));

    public static Vector2 BeforeTheDives(UcobP2State state, PartyRole role)
        => role == state.CurrentTank ? new Vector2(0f, -4.3f) : Group(new Vector2(-0.2f, 4.2f), role);

    // Two hypernovas, then the dive: north-east, further north with a dragon due south among the first two.
    public static Vector2 FirstBait(UcobP2State state, int step)
        => (state.Dragons.Take(2).Any(dragon => dragon.Spot == 4), step) switch
        {
            (true, 0) => new(8.9f, -16.8f), (true, 1) => new(13.4f, -13.5f), (true, _) => new(15.7f, -10.9f),
            (_, 0) => new(16.6f, -9.2f), (_, 1) => new(13.2f, -13.7f), _ => new(10.6f, -15.8f),
        };

    // Along the southern edge to the east, or to the west with the second dragon due south.
    public static Vector2 SecondBait(UcobP2State state, int step)
        => (state.Dragons[1].Spot == 4, step) switch
        {
            (true, 0) => new(0.9f, 19.3f), (true, 1) => new(-5f, 18.7f), (true, _) => new(-10.5f, 16.3f),
            (_, 0) => new(-5.9f, 18.4f), (_, 1) => new(-0.2f, 19.3f), _ => new(5.5f, 18.5f),
        };

    public static Vector2 DuringTheDives(UcobP2State state, int step, PartyRole role)
        => state.Quotes[3].Moves[step] switch
        {
            UcobNaelMove.MeteorStream => StreamSpread[(int)PlaceInTheStream(state, role)],
            UcobNaelMove.DalamudDive when role == state.CurrentTank => AsideWithNael,
            _ => Group(InTheDives, role),
        };

    // The second diver only makes it back to the southernmost place.
    private static PartyRole PlaceInTheStream(UcobP2State state, PartyRole role)
        => role == state.Divers[1] ? PartyRole.ShieldHealer : role == PartyRole.ShieldHealer ? state.Divers[1] : role;
}
