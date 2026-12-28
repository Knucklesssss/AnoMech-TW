using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Party;
using AnoMech.Helpers;
using static AnoMech.Scenarios.Ucob.UcobRules;

namespace AnoMech.Scenarios.Ucob.P3;

// Tenstrike: laid out on the neurolinks, so north is the map's. Spots are read off the guides (minto's P3b
// images 17 to 31).
public sealed class UcobTenstrikeState : UcobTrioState
{
    private const int NorthWest = 0;
    private const int NorthEast = 1;
    private const int South = 2;

    private const float OutsideRadius = 17f;
    private const float PastTheLinkRadius = 19f;

    // The arms of the V, from the north.
    private static readonly PartyRole[] West = [PartyRole.RegenHealer, PartyRole.MainTank, PartyRole.OffTank, PartyRole.ShieldHealer];
    private static readonly PartyRole[] East = [PartyRole.MeleeDpsA, PartyRole.MeleeDpsB, PartyRole.PhysRangedDps, PartyRole.CasterDps];

    private static readonly Vector2[] V =
        [new(-5.1f, 2.8f), new(-3.3f, 6f), new(-6.9f, -0.5f), new(-1.5f, 9.2f), new(7.2f, -0.2f), new(5.5f, 2.5f), new(4.4f, 5.7f), new(2.4f, 9.2f)];

    // Round the arena from the west, through the south; the order a round of earth shakers is told off in.
    private static readonly PartyRole[] AroundTheV = [.. West, .. Enumerable.Reverse(East)];
    private static readonly Vector2[] FirstShakerSpots = [new(-20.2f, 3.5f), new(-14.1f, -14.5f), new(20.2f, 3.5f), new(14.1f, -14.5f)];
    private static readonly Vector2[] SecondShakerSpots = [new(-20.2f, -3.3f), new(-14.3f, 14.5f), new(14.3f, 14.5f), new(20.2f, -3.3f)];
    // Where the second four wait round marker 3, in the shape they will leave it in.
    private static readonly Vector2[] Square = [new(-1.5f, 8.4f), new(-1.5f, 11.4f), new(1.5f, 11.4f), new(1.5f, 8.4f)];

    // tuuf's line, from the west; everything goes by it. The first marked takes the north-west, the next the south,
    // the last the north-east, and of the others the first two and the last step in after them.
    private static readonly PartyRole[] Line =
        [PartyRole.PhysRangedDps, PartyRole.RegenHealer, PartyRole.MeleeDpsA, PartyRole.MainTank,
         PartyRole.OffTank, PartyRole.MeleeDpsB, PartyRole.ShieldHealer, PartyRole.CasterDps];
    private static readonly Vector2[] TuufAside = [new(-17.2f, -1.3f), new(-11.7f, 10.6f), new(10.5f, 16.2f), new(16.3f, 10f), new(16.4f, 1.4f)];
    private static readonly Vector2[] TuufFirstShakerSpots = [new(-18.4f, 4.8f), new(-10.9f, -15.8f), new(10.9f, -15.8f), new(18.4f, 4.8f)];
    private static readonly Vector2[] TuufSecondShakerSpots = [new(-12.4f, 2.8f), new(-7.1f, -10.5f), new(7.1f, -10.5f), new(12.4f, 2.8f)];
    private static readonly Vector2[] TuufSquare = [new(-1.4f, 11.3f), new(-1.4f, 8.5f), new(1.4f, 8.5f), new(1.4f, 11.3f)];

    private readonly Dictionary<PartyRole, int> firstLinks = [];
    private readonly Dictionary<PartyRole, int> secondLinks = [];

    public IReadOnlyList<PartyRole> OrbTargets { get; }
    public IReadOnlyList<PartyRole> StreamOrder { get; }
    public IReadOnlyList<PartyRole> FirstShakers { get; }
    public IReadOnlyList<PartyRole> SecondShakers { get; }

    public UcobTenstrikeState(UcobOverrides overrides, UcobStrat strat = UcobStrat.Minto) : base(strat, 0f)
    {
        OrbTargets = overrides.Draw(Everyone, 3);
        StreamOrder = [.. Dps.Shuffle(), .. Healers.Shuffle(), .. Tanks.Shuffle()];
        FirstShakers = overrides.Draw(Everyone, 4);
        SecondShakers = Everyone.Except(FirstShakers).ToArray();
        if (Tuuf)
        {
            var others = Line.Except(OrbTargets).ToArray();
            foreach (var (role, link) in Line.Where(OrbTargets.Contains).Zip([NorthWest, South, NorthEast])) firstLinks[role] = link;
            foreach (var (role, link) in new[] { others[0], others[1], others[^1] }.Zip([NorthWest, South, NorthEast])) secondLinks[role] = link;
            return;
        }
        TellOffLinks(West, NorthWest, NorthEast);
        TellOffLinks(East, NorthEast, NorthWest);
    }

    // Alone on a side: its northern neurolink. Two: the nearer one each. Three: the middle one crosses over.
    // The second orbs come for the same three, so as many others from the same side step in; where a side had
    // three, its last player covers the north and the two ends of the other side the rest.
    private void TellOffLinks(PartyRole[] side, int near, int far)
    {
        var marked = side.Where(OrbTargets.Contains).ToArray();
        var others = side.Except(marked).ToArray();
        int[] first = marked.Length == 3 ? [near, far, South] : [near, South];
        foreach (var (role, link) in marked.Zip(first)) firstLinks[role] = link;
        PartyRole[] steppingIn = marked.Length == 0 ? [others[0], others[^1]] : marked.Length == 2 ? [others[0], others[1]] : [others[0]];
        foreach (var (role, link) in steppingIn.Zip([near, South])) secondLinks[role] = link;
    }

    // minto's V, tuuf's line.
    public Vector2 StartSpot(PartyRole role) => Tuuf ? new Vector2(-11.1f + 3.17f * Array.IndexOf(Line, role), 0f) : V[(int)role];

    // The marked go to their neurolink. The rest spread outside, off the lines the orbs take, each
    // beside the neurolink they will step into.
    public Vector2 AfterMarks(PartyRole role)
    {
        if (firstLinks.TryGetValue(role, out var link)) return UcobTrio.Neurolinks[link];
        if (Tuuf) return TuufAside[Array.IndexOf(Line.Except(OrbTargets).ToArray(), role)];
        var side = West.Contains(role) ? 1f : -1f;
        if (secondLinks.TryGetValue(role, out var next))
            return Polar(OutsideRadius, next switch { NorthWest => 93f, NorthEast => -93f, _ => side * 35f });
        var idle = (side > 0f ? West : East).Where(r => !firstLinks.ContainsKey(r) && !secondLinks.ContainsKey(r)).ToArray();
        return Polar(OutsideRadius, side * (idle[0] == role ? 145f : 62f));
    }

    // Straight out, so the orb that follows still passes over the neurolink.
    public Vector2? RunPastTheLink(PartyRole role)
        => firstLinks.TryGetValue(role, out var link) ? Toward(Vector2.Zero, UcobTrio.Neurolinks[link], PastTheLinkRadius) : null;

    public Vector2? StepIntoLink(PartyRole role) => secondLinks.TryGetValue(role, out var link) ? UcobTrio.Neurolinks[link] : null;

    public Vector2? FirstShakerSpot(PartyRole role) => FirstShakers.Contains(role)
        ? (Tuuf ? TuufFirstShakerSpots : FirstShakerSpots)[Place(FirstShakers, role)]
        : (Tuuf ? TuufSquare : Square)[Place(SecondShakers, role)];

    // Whoever is done waits at the other end: marker A for minto, the southern neurolink for tuuf.
    public Vector2? SecondShakerSpot(PartyRole role) => SecondShakers.Contains(role)
        ? (Tuuf ? TuufSecondShakerSpots : SecondShakerSpots)[Place(SecondShakers, role)]
        : UcobMoves.Group(new Vector2(0f, Tuuf ? 8.8f : -7.7f), role);

    private int Place(IReadOnlyList<PartyRole> four, PartyRole role)
        => Array.IndexOf((Tuuf ? Line : AroundTheV).Where(four.Contains).ToArray(), role);
}
