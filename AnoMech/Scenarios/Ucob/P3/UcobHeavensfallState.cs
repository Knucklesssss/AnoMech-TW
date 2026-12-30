using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Party;
using AnoMech.Helpers;
using static AnoMech.Scenarios.Ucob.UcobRules;

namespace AnoMech.Scenarios.Ucob.P3;

// Heavensfall: the three come up side by side, the middle one in the north. Spots are read off the guides
// (minto's P3b images 2 to 16).
public sealed class UcobHeavensfallState : UcobTrioState
{
    public const int Bursts = 8;

    private const float SideRadius = 21f;
    private const float TowerDistance = 22f;
    // The knockback carries everyone 11y, to the near side of their tower.
    private const float RingRadius = 9f;
    private const float InTheTower = 20.5f;
    // Far enough to leave one's own twister behind, short of the next player's.
    private const float StepAside = 16f;

    private static readonly Vector2[] NaelInMiddle =
        [new(-0.91f, -0.2f), new(-0.9f, 0.19f), new(0.16f, -0.87f), new(-0.16f, -0.87f), new(0.91f, 0.22f), new(0.2f, 0.87f), new(-0.18f, 0.87f), new(0.91f, -0.17f)];
    private static readonly Vector2[] NaelInEast =
        [new(-0.89f, -0.18f), new(-0.89f, 0.12f), new(0.78f, -0.48f), new(0.56f, -0.69f), new(0.92f, 0.15f), new(-0.55f, 0.69f), new(-0.78f, 0.43f), new(0.92f, -0.15f)];
    private static readonly Vector2[] NaelInWest =
        [new(-0.88f, -0.16f), new(-0.88f, 0.15f), new(-0.56f, -0.69f), new(-0.77f, -0.46f), new(0.89f, 0.14f), new(0.76f, 0.44f), new(0.52f, 0.7f), new(0.88f, -0.15f)];

    // tuuf's, with Nael in the middle. When she is not, the pairs before and opposite her turn with her.
    private static readonly Vector2[] TuufSideSpots =
        [new(-1.6f, -18f), new(2.1f, -18f), new(-18.6f, -2.4f), new(18.6f, -2.4f), new(-18.6f, 1.3f), new(18.6f, 1.3f), new(-1.6f, 18.4f), new(2.2f, 18.2f)];
    // Each of a pair steps away from the other; clockwise is positive.
    private static readonly float[] TuufStepAside = [-16f, 16f, 16f, -16f, -16f, 16f, 16f, -16f];

    // Clockwise from Nael on all three drawings. The tower at her feet belongs to the first of them.
    private static readonly PartyRole[] ClockwiseFromNael =
        [PartyRole.RegenHealer, PartyRole.CasterDps, PartyRole.MeleeDpsA, PartyRole.MeleeDpsB,
         PartyRole.PhysRangedDps, PartyRole.OffTank, PartyRole.MainTank, PartyRole.ShieldHealer];
    private static readonly PartyRole[] TuufClockwiseFromNael =
        [PartyRole.OffTank, PartyRole.ShieldHealer, PartyRole.MeleeDpsB, PartyRole.CasterDps,
         PartyRole.PhysRangedDps, PartyRole.MeleeDpsA, PartyRole.RegenHealer, PartyRole.MainTank];

    // West, middle, east.
    private readonly UcobBoss[] bosses;
    // Degrees clockwise from south, in the order the party takes them.
    private readonly float[] towers;

    public PartyRole BahamutTarget { get; }
    public PartyRole TwintaniaTarget { get; }
    public IReadOnlyList<PartyRole> PuddleTargets { get; }
    public IReadOnlyList<PartyRole> NovaTargets { get; }
    public PartyRole FireballTarget { get; }
    // Degrees clockwise from south; the bursts then turn an eighth of a quarter at a time, either way round.
    public float FirstBurst { get; }
    public int BurstTurn { get; }

    public UcobHeavensfallState(UcobOverrides overrides, UcobStrat strat = UcobStrat.Minto) : base(strat, AnyCompassPoint())
    {
        bosses = Enum.GetValues<UcobBoss>().Shuffle().ToArray();
        var dives = overrides.Draw(Everyone, 2);
        (BahamutTarget, TwintaniaTarget) = (dives[0], dives[1]);
        PuddleTargets = overrides.Draw(Everyone, 4);
        NovaTargets = overrides.Draw(Everyone, 3);
        FireballTarget = overrides.Draw(Everyone, 1)[0];
        FirstBurst = SimRandom.Current.Next(Bursts) * 22.5f;
        BurstTurn = SimRandom.Current.Next(2) == 0 ? 1 : -1;
        var nael = DegreesOf(BossSpot(UcobBoss.Nael));
        // Eight of the sixteen points of the compass, at random.
        towers = Enumerable.Range(0, 16).Shuffle().Take(8).Order().Select(point => nael + point * 22.5f).ToArray();
    }

    public Vector2 BossSpot(UcobBoss boss)
        => OnField(Turn(new Vector2(0f, -UcobTrio.Edge), (Array.IndexOf(bosses, boss) - 1) * 45f));

    public IEnumerable<Vector2> Towers => towers.Select(degrees => Polar(TowerDistance, degrees));

    public float Burst(int wave) => FirstBurst + BurstTurn * wave * 22.5f;

    public Vector2 SideSpot(PartyRole role)
    {
        var nael = Array.IndexOf(bosses, UcobBoss.Nael);
        if (!Tuuf) return OnField((nael switch { 0 => NaelInWest, 1 => NaelInMiddle, _ => NaelInEast })[(int)role] * SideRadius);
        var turnsWithHer = role.IsTank() || role is PartyRole.PhysRangedDps or PartyRole.CasterDps;
        return OnField(Turn(TuufSideSpots[(int)role], turnsWithHer ? (nael - 1) * 45f : 0f));
    }

    // Along the fence, out of the twister.
    public Vector2 SideStep(PartyRole role) => Turn(SideSpot(role), Tuuf ? TuufStepAside[(int)role] : StepAside);

    public Vector2 KnockbackSpot(PartyRole role) => Polar(RingRadius, TowerOf(role));

    public Vector2 TowerSpot(PartyRole role) => Polar(InTheTower, TowerOf(role));

    // The bursts reach everywhere once. Two groups wait beside the first, step in behind it, and follow the rest round.
    public Vector2 BesideFirstBurst(PartyRole role) => Beside(role, radius: 17f, degrees: 26f);

    public Vector2 CloserIn(PartyRole role) => Beside(role, radius: 10f, degrees: 50f);

    public Vector2 BehindFirstBurst(PartyRole role) => Beside(role, radius: 10f, degrees: 0f);

    public Vector2 FollowTheBursts(PartyRole role)
        => Polar(3.5f, NearerEnd(role).Degrees + BurstTurn * 30f) + Polar(0.5f, (int)role * 45f);

    private Vector2 Beside(PartyRole role, float radius, float degrees)
    {
        var (end, side) = NearerEnd(role);
        return UcobMoves.Group(Polar(radius, end + side * degrees), role);
    }

    // The end of the first burst nearest to a player's tower, and the side of it they are on.
    private (float Degrees, int Side) NearerEnd(PartyRole role)
    {
        var offset = MathF.IEEERemainder(TowerOf(role) - FirstBurst, 180f);
        return (TowerOf(role) - offset, offset < 0f ? -1 : 1);
    }

    private float TowerOf(PartyRole role) => towers[Array.IndexOf(Tuuf ? TuufClockwiseFromNael : ClockwiseFromNael, role)];

    private static float DegreesOf(Vector2 at) => MathF.Atan2(-at.X, at.Y) * 180f / MathF.PI;
}
