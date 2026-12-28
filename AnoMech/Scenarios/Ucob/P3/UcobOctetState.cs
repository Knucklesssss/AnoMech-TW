using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Party;
using AnoMech.Helpers;
using AnoMech.Scenarios.Ucob.P2;
using static AnoMech.Scenarios.Ucob.UcobRules;

namespace AnoMech.Scenarios.Ucob.P3;

// Grand Octet: the three and the five dragons take the eight points of the compass, and everyone is dived
// at once. Angles are degrees from Bahamut in the direction the party runs: counterclockwise when he is on
// a cardinal, clockwise when he is not.
public sealed class UcobOctetState : UcobTrioState
{
    private const float RunRadius = 20.5f;
    // As far as a player gets in a second out there.
    private const float DegreesPerSecond = 16.8f;
    // The dragons' lanes leave little more than a step to spare at an unhurried run.
    private const float TightGroup = 0.3f;
    private const float TowerDistance = 10.75f;
    private const float TowerRim = 2.2f;
    private const float BaitRadius = 19.5f;

    // Compass points, 0 in the north, clockwise.
    private readonly int[] dragonPoints;
    private readonly int[] bossPoints;
    private readonly int[] towerPoints;
    private readonly int way;

    // Whom each comes for: Nael, the dragons as they stand along the run, Bahamut, Twintania.
    public IReadOnlyList<PartyRole> Divers { get; }
    // As they stand along the run.
    public IReadOnlyList<UcobDragon> Dragons { get; }
    public IReadOnlyList<PartyRole> StackTargets { get; }
    // By tower, clockwise from the north.
    public IReadOnlyList<PartyRole> Soakers { get; }
    public PartyRole Baiter => Divers[7];
    // The other tank, when one of them has Twintania to bait.
    public PartyRole LimitBreaker => Baiter == PartyRole.MainTank ? PartyRole.OffTank : PartyRole.MainTank;

    public UcobOctetState(UcobOverrides overrides, UcobStrat strat = UcobStrat.Minto) : base(strat, 0f)
    {
        var points = Enumerable.Range(0, 8).Shuffle().ToArray();
        dragonPoints = points[..5];
        bossPoints = points[5..];
        way = bossPoints[(int)UcobBoss.Bahamut] % 2 == 0 ? -1 : 1;
        Dragons = Enum.GetValues<UcobDragon>().OrderBy(dragon => AlongTheRun(dragonPoints[(int)dragon])).ToArray();
        var last = overrides.Draw(Everyone, 1)[0];
        Divers = [.. Everyone.Where(role => role != last).Shuffle(), last];
        StackTargets = [.. overrides.Draw(Tanks, 1), .. overrides.Draw(Healers, 1), .. overrides.Draw(Dps, 2)];
        towerPoints = Enumerable.Range(0, 8).Shuffle().Take(4).Order().ToArray();
        // Whoever has no mark and no dive to bait; a marked player fills in for an unmarked baiter.
        Soakers = Everyone.Except([Baiter]).OrderBy(role => StackTargets.Contains(role)).Take(4).Order().ToArray();
    }

    public Vector2 DragonSpot(UcobDragon dragon) => UcobP2Rules.DragonSpot(dragonPoints[(int)dragon]);

    public Vector2 BossSpot(UcobBoss boss) => At(UcobTrio.Edge, bossPoints[(int)boss]);

    public IEnumerable<Vector2> Towers => towerPoints.Select(point => At(TowerDistance, point));

    // Opposite Bahamut, or the next point along when Nael is there.
    public Vector2 RunSpot(float seconds, PartyRole role)
    {
        var start = AlongTheRun(bossPoints[(int)UcobBoss.Nael]) == 4 ? 225f : 180f;
        return UcobMoves.Group(FromBahamut(RunRadius, start + seconds * DegreesPerSecond), role, TightGroup);
    }

    // Counterclockwise of Twintania until her mark shows, then across to her other side.
    public Vector2 BaitSpot(bool marked, bool twister = false)
        => Polar(BaitRadius, Degrees(bossPoints[(int)UcobBoss.Twintania]) + (twister ? 48f : marked ? 30f : -20f));

    // On the outer rim of the tower, then through it as the twisters come.
    public Vector2? TowerSpot(PartyRole role, bool twister = false)
        => Array.IndexOf(Soakers.ToArray(), role) is var tower and >= 0
            ? At(TowerDistance + (twister ? -TowerRim : TowerRim), towerPoints[tower])
            : null;

    private int AlongTheRun(int point) => ((point - bossPoints[(int)UcobBoss.Bahamut]) * way + 8) % 8;

    private Vector2 FromBahamut(float radius, float degrees) => Polar(radius, Degrees(bossPoints[(int)UcobBoss.Bahamut]) + way * degrees);

    private static Vector2 At(float radius, int point) => Polar(radius, Degrees(point));

    private static float Degrees(int point) => 180f + point * 45f;
}
