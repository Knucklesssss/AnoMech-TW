using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Party;
using AnoMech.Helpers;
using static AnoMech.Scenarios.Ucob.UcobRules;

namespace AnoMech.Scenarios.Ucob.P3;

// Fellruin: a boss on each neurolink, Nael's taken as the south. Spots are read off the guides (minto's P3a
// images 39 to 48).
public sealed class UcobFellruinState : UcobTrioState
{
    private const float TankAhead = 3.5f;

    // Wide enough for the meteors, and what the guide draws for a raven dive that comes second.
    private static readonly Vector2[] Wide =
        [new(-4.5f, -3f), new(3.7f, -2.7f), new(0f, 9.5f), new(0f, 3.9f), new(-7.7f, 3.9f), new(6.7f, 4f), new(-7.6f, 14.5f), new(7f, 14.9f)];

    // For a raven dive that comes first: near enough that everyone still reaches Nael for the dynamo.
    private static readonly Vector2[] Close =
        [new(-3f, 1.5f), new(3f, 1.5f), new(0f, 9.9f), new(0f, 5.5f), new(-5f, 5.5f), new(5f, 5.5f), new(-4.5f, 10f), new(4.5f, 10f)];

    // tuuf's, for either raven dive and for the meteors, but for the tanks.
    private static readonly Vector2[] TuufDive =
        [default, default, new(0f, 8.8f), new(0.3f, 1.6f), new(-5.9f, 6.9f), new(6.4f, 7f), new(-3.5f, 13.2f), new(3.7f, 13.4f)];
    private static readonly Vector2[] TuufMeteors =
        [default, default, new(0.6f, 8.5f), new(0.2f, 1.1f), new(-6.9f, 4.1f), new(8.3f, 4f), new(-6.8f, 12.1f), new(8.3f, 11.7f)];

    // By neurolink, in the order the markers are numbered.
    private readonly UcobBoss[] bosses;

    public UcobQuote Quote { get; }
    public IReadOnlyList<PartyRole> DiveOrder { get; }
    public IReadOnlyList<PartyRole> WingTargets { get; }

    public bool DynamoFirst => Quote.Moves[0] == UcobNaelMove.LunarDynamo;

    public UcobFellruinState(UcobOverrides overrides, UcobStrat strat = UcobStrat.Minto)
        : this(overrides, strat, Enum.GetValues<UcobBoss>().Shuffle().ToArray()) { }

    private UcobFellruinState(UcobOverrides overrides, UcobStrat strat, UcobBoss[] bosses) : base(strat, DegreesTo(LinkOf(bosses, UcobBoss.Nael)))
    {
        this.bosses = bosses;
        Quote = UcobQuote.StarsLast[SimRandom.Current.Next(UcobQuote.StarsLast.Length)];
        DiveOrder = overrides.Draw(Everyone, 8);
        WingTargets = overrides.Draw(Healers.Concat(Dps), 2);
    }

    public Vector2 Link(UcobBoss boss) => LinkOf(bosses, boss);

    // minto: the main tank takes the neurolink on the west, as seen with Nael in the south. tuuf: Bahamut's.
    public Vector2 TankLink(PartyRole tank)
    {
        if (Tuuf) return Link(tank == PartyRole.MainTank ? UcobBoss.Bahamut : UcobBoss.Twintania);
        var free = UcobTrio.Neurolinks.Where(link => link != Link(UcobBoss.Nael)).OrderBy(link => Turn(link, -North).X);
        return tank == PartyRole.MainTank ? free.First() : free.Last();
    }

    // At Nael's feet, with the tanks on the side the lines come from, each a step towards their own neurolink.
    public Vector2 WithNael(Vector2 nael, PartyRole role)
    {
        if (!role.IsTank()) return UcobMoves.Group(nael, role);
        var ahead = Toward(nael, Link(UcobBoss.Bahamut), TankAhead);
        var aside = Turn(Vector2.Normalize(ahead - nael), 90f);
        return Vector2.Dot(aside, TankLink(role)) < 0f ? ahead - aside : ahead + aside;
    }

    // Before a dive that comes second the tanks are off with their lines. tuuf draws them level with H2 until it lands,
    // who then stands between Bahamut and one of them.
    public Vector2 ForTheDive(PartyRole role)
    {
        if (role.IsTank() && DynamoFirst) return TankLink(role);
        if (!Tuuf) return OnField((DynamoFirst ? Wide : Close)[(int)role]);
        return OnField(role.IsTank() ? new Vector2(MathF.Sign(Turn(TankLink(role), -North).X) * 5.6f, 1.3f) : TuufDive[(int)role]);
    }

    public Vector2 ForTheMeteors(PartyRole role) => role.IsTank() ? TankLink(role) : OnField((Tuuf ? TuufMeteors : Wide)[(int)role]);

    public Vector2 HomeLink(PartyRole role) => role.IsTank() ? TankLink(role) : UcobMoves.Group(Link(UcobBoss.Nael), role);

    // Onto a line no tank holds yet; the main tank goes for the first of two. While the dynamo keeps the tanks at Nael's
    // feet that is in front of its holder, otherwise in front of Bahamut, where nobody comes between.
    public Vector2? WingLine(PartyRole tank, Vector2?[] at, bool atNaelsFeet)
    {
        var loose = WingHolders.Where(holder => holder is { } role && !role.IsTank()).ToArray();
        if (WingHolders.Contains(tank) || loose.Length == 0) return null;
        var holder = tank == PartyRole.MainTank ? loose[0]!.Value : loose[^1]!.Value;
        if (at[(int)holder] is not { } end) return null;
        return atNaelsFeet ? Toward(end, Link(UcobBoss.Bahamut), TankAhead) : Toward(Link(UcobBoss.Bahamut), end, TankAhead);
    }

    // In front of Bahamut on the side of the middle; his tank then turns him to the fence.
    public Vector2 BesideBahamut(PartyRole role)
        => UcobMoves.Group(Toward(Link(UcobBoss.Bahamut), Vector2.Zero, 4.5f), role);

    public Vector2 TankSpot => Toward(Link(UcobBoss.Bahamut), Link(UcobBoss.Bahamut) * 2f, 5f);

    private static Vector2 LinkOf(UcobBoss[] bosses, UcobBoss boss) => UcobTrio.Neurolinks[Array.IndexOf(bosses, boss)];

    private static float DegreesTo(Vector2 link) => MathF.Atan2(-link.X, link.Y) * 180f / MathF.PI;
}
