using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Party;
using static AnoMech.Scenarios.Ucob.UcobRules;

namespace AnoMech.Scenarios.Ucob.P3;

// Blackfire: Nael in the north, at Bahamut's right hand and Twintania's left. Spots are read off minto's guide
// (P3a images 26 to 37); tuuf's differs in who goes where. The towers are where the group's own logs have them:
// minto draws the southern two 6y too near.
public sealed class UcobBlackfireState : UcobTrioState
{
    private const float BesidesTheColumn = 0.6f;
    private static readonly float[] Column = [0f, -4.8f, -9.4f, -14f, -19.8f];

    // North-west, south-west, north-east, south-east.
    private static readonly Vector2[] TowerSpots = [new(-9.9f, -9.9f), new(-9.9f, 9.9f), new(9.9f, -9.9f), new(9.9f, 9.9f)];

    // tuuf's H2, once H3 is marked: from the west to the south-east tower, between the fire and the stack.
    private static readonly Vector2[] RoundTheFire = [new(-7.3f, 3f), new(-3.5f, 7.6f), new(4f, 7.6f)];

    public PartyRole DiveTarget { get; }
    public IReadOnlyList<PartyRole> HellTargets { get; }
    public IReadOnlyList<PartyRole> BeamOrder { get; }
    // A tank, a healer and two DPS.
    public IReadOnlyList<PartyRole> StackTargets { get; }
    // Whoever is not marked, by tower. minto: healers west with H1 before H2 before H3 from the north, then DPS, tank.
    // tuuf: tank and healer west, DPS north-east; the south-east, the fourth DPS's, takes the healer left over.
    public IReadOnlyList<PartyRole> Soakers { get; }
    public IReadOnlyList<PartyRole> NovaTargets { get; }

    public UcobBlackfireState(UcobOverrides overrides, UcobStrat strat = UcobStrat.Minto) : base(strat, AnyCompassPoint())
    {
        DiveTarget = overrides.Draw(Everyone, 1)[0];
        HellTargets = [.. overrides.Draw(Everyone, 5)];
        BeamOrder = overrides.Draw(Everyone, 8);
        StackTargets = [.. overrides.Draw(Tanks, 1), .. overrides.Draw(Healers, 1), .. overrides.Draw(Dps, 2)];
        var (healers, dps, tank) = (Healers.Except(StackTargets).ToArray(), Dps.Except(StackTargets).Single(), Tanks.Except(StackTargets).Single());
        Soakers = Tuuf ? [tank, healers[0], dps, healers[1]] : [.. healers, dps, tank];
        // UNVERIFIED: who the hypernovas follow. The guide's drawing has two outside the towers, one on the
        // stack and one on somebody leaving a tower.
        var soakers = overrides.Draw(Soakers, 3);
        NovaTargets = [soakers[0], soakers[1], overrides.Draw(StackTargets, 1)[0], soakers[2]];
    }

    public Vector2 BossSpot(UcobBoss boss) => OnField(boss switch
    {
        UcobBoss.Nael => new Vector2(0f, -UcobTrio.Edge),
        UcobBoss.Twintania => new Vector2(UcobTrio.Edge, 0f),
        _ => Polar(UcobTrio.Edge, 45f),
    });

    public IEnumerable<Vector2> Towers => TowerSpots.Select(OnField);

    // The way to Nael, one step for each liquid hell.
    public Vector2 InColumn(int step, PartyRole role) => OnField(new Vector2(Side(role) * BesidesTheColumn, Column[step]));

    public Vector2 OffTheColumn(PartyRole role) => OnField(new Vector2(Side(role) * 7.5f, -19.8f));

    public Vector2 DownTheSide(PartyRole role) => UcobMoves.Group(OnField(new Vector2(Side(role) * 8.5f, -3f)), role);

    public Vector2 WaitSpot(PartyRole role) => Tower(role) switch
    {
        0 => OnField(new Vector2(-17f, -9f)),
        1 => OnField(new Vector2(-17f, 6.5f)),
        2 => OnField(new Vector2(17f, -9f)),
        3 => OnField(new Vector2(17f, 6.5f)),
        // tuuf's leave room for whoever crosses over.
        _ => UcobMoves.Group(OnField(Tuuf ? new Vector2(-1.2f, 12.3f) : new Vector2(0f, 8.8f)), role),
    };

    public Vector2? CrossOver(PartyRole role, int leg) => Tower(role) == 3 && Side(role) < 0f ? OnField(RoundTheFire[leg]) : null;

    public Vector2? TowerSpot(PartyRole role) => Tower(role) is var tower and >= 0 ? OnField(TowerSpots[tower]) : null;

    public Vector2? BetweenTowers(PartyRole role)
        => Tower(role) is var tower and >= 0 ? OnField(new Vector2(MathF.Sign(TowerSpots[tower].X) * 12.5f, 0f)) : null;

    public Vector2 BehindBahamut(PartyRole role) => UcobMoves.Group(OnField(Tuuf ? new Vector2(-3.4f, -0.6f) : new Vector2(3f, 1.2f)), role);

    public Vector2 TankSpot => OnField(Tuuf ? new Vector2(5.1f, -0.5f) : new Vector2(0f, -4.5f));

    public bool IsSoaker(PartyRole role) => Soakers.Contains(role);

    private int Tower(PartyRole role) => Array.IndexOf(Soakers.ToArray(), role);

    // West of the fire or east of it. minto: healers and the rest. tuuf: tanks and healers, and the DPS with H3 for the fourth.
    private float Side(PartyRole role) => (Tuuf ? role <= PartyRole.ShieldHealer : Healers.Contains(role)) ? -1f : 1f;
}
