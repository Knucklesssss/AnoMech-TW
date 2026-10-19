using System.Numerics;
using AnoMech.Core.Game.Party;
using AnoMech.Scenarios.Tea.P2;
using static AnoMech.Scenarios.Tea.P2.TeaP2Rules;

internal static class TeaP2LayoutChecks
{
    private const float AiJitter = 0.3f;
    private const float RunSpeed = 6f;
    private const float Step = 0.05f;

    private static readonly PartyRole[] Roles = Enum.GetValues<PartyRole>();
    private static readonly PartyRole[] Healers = [PartyRole.RegenHealer, PartyRole.ShieldHealer];
    private static readonly PartyRole[] Dps = [PartyRole.MeleeDpsA, PartyRole.MeleeDpsB, PartyRole.PhysRangedDps, PartyRole.CasterDps];

    // Spec tables, role order MT, OT, H1, H2, D1, D2, D3, D4.
    private static readonly Vector2[] SpecRing = [new(0, -3), new(0, 3), new(-3, 0), new(3, 0), new(2, -2), new(-2, 3), new(-3, -3), new(3, 3)];

    private static readonly Dictionary<ChakramAxis, Vector2[]> SpecBait = new()
    {
        [ChakramAxis.EastWest] = [new(0, -18), new(0, 18), new(-13, 13), new(14, -11), new(4, -16), new(-4, 16), new(-9, -15), new(11, 15)],
        [ChakramAxis.NorthSouth] = [new(10, -14), new(10, 15), new(-18, 0), new(18, -1), new(13, -10), new(-8, 14), new(-14, -12), new(17, 9)],
        [ChakramAxis.NortheastSouthwest] = [new(-4, -17), new(5, 17), new(-18, -2), new(18, 0), new(1, -17), new(-1, 18), new(-12, -14), new(15, 11)],
        [ChakramAxis.NorthwestSoutheast] = [new(5, -17), new(0, 18), new(-17, 6), new(18, -3), new(9, -14), new(-6, 16), new(-2, -18), new(18, 5)],
    };

    private static readonly Dictionary<(PartyRole, PartyRole), Vector2[]> SpecStack = new()
    {
        [(PartyRole.RegenHealer, PartyRole.MeleeDpsA)] = [new(-10, -11), new(-5, 10), new(-14, 0), new(1, 0), new(2, -2), new(1, 10), new(-15, 3), new(-12, 4)],
        [(PartyRole.RegenHealer, PartyRole.MeleeDpsB)] = [new(-10, -11), new(-4, 11), new(-14, 0), new(1, 2), new(-11, -3), new(1, 5), new(-15, 4), new(-12, 4)],
        [(PartyRole.RegenHealer, PartyRole.PhysRangedDps)] = [new(-11, -11), new(-4, 10), new(-14, 0), new(2, 0), new(-11, -3), new(4, 10), new(0, -1), new(-14, 4)],
        [(PartyRole.RegenHealer, PartyRole.CasterDps)] = [new(-11, -12), new(-4, 10), new(-14, 0), new(1, 0), new(-11, -3), new(4, 11), new(-14, 4), new(3, -1)],
        [(PartyRole.ShieldHealer, PartyRole.MeleeDpsA)] = [new(-11, -10), new(-4, 10), new(1, 0), new(-13, 0), new(1, -1), new(3, 10), new(-15, 4), new(-11, 5)],
        [(PartyRole.ShieldHealer, PartyRole.MeleeDpsB)] = [new(-10, -11), new(-4, 10), new(-1, 0), new(-14, 1), new(-11, -3), new(0, 3), new(-15, 3), new(-12, 5)],
        [(PartyRole.ShieldHealer, PartyRole.PhysRangedDps)] = [new(-10, -11), new(-4, 11), new(-2, 0), new(-13, 0), new(-11, -3), new(1, 10), new(1, -1), new(-13, 5)],
        [(PartyRole.ShieldHealer, PartyRole.CasterDps)] = [new(-10, -11), new(-4, 10), new(0, 0), new(-14, 1), new(-11, -2), new(3, 10), new(-15, 4), new(2, -2)],
    };

    public static void Run()
    {
        CheckSpecFidelity();
        foreach (var water in Healers)
        foreach (var lightning in Dps)
        for (var spot = 0; spot < 8; spot++)
        {
            var state = new TeaP2State(new TeaP2StateOverrides { WaterHealer = water, LightningDps = lightning, ChakramSpot = spot });
            CheckChakramMisses(state);
            CheckHawkClears(state);
            CheckBaitArrival(state);
            CheckSpinClears(state);
            CheckStacks(state);
            CheckFirstPasses(state);
            CheckNoStrayContact(state);
            CheckMoves(state);
        }
        Console.WriteLine("TEA P2 layout checks passed.");
    }

    private static void CheckSpecFidelity()
    {
        foreach (var role in Roles)
        {
            Check(Vector2.Distance(TeaP2Layout.Ring(role), SpecRing[(int)role]) <= 1.5f, $"Ring {role} stays within 1.5 y of the logged median.");
            foreach (var (axis, spots) in SpecBait)
                Check(Vector2.Distance(TeaP2Layout.Bait(axis, role), spots[(int)role]) <= 1.5f, $"Bait {axis} {role} stays within 1.5 y of the logged median.");
            foreach (var ((water, lightning), spots) in SpecStack)
                Check(Vector2.Distance(TeaP2Layout.Stack(water, lightning, role), spots[(int)role]) <= 1.5f, $"Stack {water}/{lightning} {role} stays within 1.5 y of the logged median.");
        }
    }

    private static void CheckChakramMisses(TeaP2State s)
    {
        var origin = ChakramPosition(s.ChakramSpot);
        foreach (var target in Roles)
        {
            var aim = TeaP2Layout.Destination(s, target, ChakramSpawn);
            var rotation = MathF.Atan2(aim.X - origin.X, aim.Y - origin.Y);
            foreach (var role in Roles)
                Check(Clear(p => InsideChakram(origin, rotation, p), Travelled(s, role, ChakramResolve)),
                    $"{Describe(s)} chakram aimed at {target} misses {role}.");
        }
    }

    private static void CheckHawkClears(TeaP2State s)
    {
        var centers = Roles.Select(r => Travelled(s, r, HawkSnapshot)).ToArray();
        foreach (var role in Roles)
            Check(Clear(p => centers.Any(c => InsideHawk(c, p)), Travelled(s, role, HawkResolve)), $"{Describe(s)} {role} is out of every hawk blaster.");
    }

    private static void CheckBaitArrival(TeaP2State s)
    {
        foreach (var role in Roles)
            Check(Vector2.Distance(Travelled(s, role, HawkSnapshot), TeaP2Layout.Bait(AxisOf(s.ChakramSpot), role)) <= 0.05f, $"{Describe(s)} {role} reaches the bait spot in time.");
    }

    private static void CheckSpinClears(TeaP2State s)
    {
        foreach (var role in Roles)
            Check(Clear(p => InsideSpin(ChaserSpinPosition, ChaserSpinRotation, p), Travelled(s, role, SpinResolve)), $"{Describe(s)} {role} is out of the spin crusher.");
    }

    private static void CheckStacks(TeaP2State s)
    {
        var positions = Roles.Select(r => (Vector2?)Travelled(s, r, StackResolve)).ToArray();
        var none = new bool[8];
        var water = (int)s.WaterHealer;
        var lightning = (int)s.LightningDps;
        Check(WaterVictims(positions, water, none).Count == 0, $"{Describe(s)} the water stack has enough people.");
        Check(LightningVictims(positions, lightning, none).Count == 0, $"{Describe(s)} the lightning stack has a partner.");
        Check(Sharers(positions, water).Count >= 2, $"{Describe(s)} at least two share water.");
        var idleHealer = s.WaterHealer == PartyRole.RegenHealer ? PartyRole.ShieldHealer : PartyRole.RegenHealer;
        Check(Sharers(positions, lightning).Contains((int)idleHealer), $"{Describe(s)} the idle healer shares lightning.");
        Check(!Sharers(positions, water).Contains(lightning) && !Sharers(positions, lightning).Contains(water), $"{Describe(s)} the two stacks stay apart.");
    }

    private static void CheckFirstPasses(TeaP2State s)
    {
        foreach (var role in new[] { PartyRole.MainTank, PartyRole.RegenHealer, PartyRole.ShieldHealer })
            Check(Vector2.Distance(Travelled(s, role, TeaP2Layout.FirstPass + 1f), Travelled(s, PartnerOf(role), TeaP2Layout.FirstPass + 1f)) <= ContactRadius,
                $"{Describe(s)} {role} touches its partner after photon.");
        Check(Vector2.Distance(Travelled(s, PartyRole.OffTank, SpinCastStart + 1f), Travelled(s, PartyRole.MeleeDpsB, SpinCastStart + 1f)) <= ContactRadius,
            $"{Describe(s)} the off-tank and D2 touch during spin crusher.");
        Check(Vector2.Distance(Travelled(s, PartyRole.OffTank, SpinCastStart - 1f), Travelled(s, PartyRole.MeleeDpsB, SpinCastStart - 1f)) > ContactRadius,
            $"{Describe(s)} the off-tank and D2 wait for spin crusher before touching.");
    }

    private static void CheckNoStrayContact(TeaP2State s)
    {
        for (var t = NisiApplied; t <= SegmentEnd; t += Step)
            foreach (var a in Roles)
            foreach (var b in Roles.Where(b => b > a && b != PartnerOf(a)))
                Check(Vector2.Distance(Travelled(s, a, t), Travelled(s, b, t)) > ContactRadius + 2 * AiJitter, $"{Describe(s)} {a} and {b} never touch, even with jitter (t={t:F2}).");
        foreach (var time in TeaP2Layout.MoveTimes.Where(m => m >= NisiApplied - 1f))
            foreach (var a in Roles)
            foreach (var b in Roles.Where(b => b > a && b != PartnerOf(a)))
                Check(Vector2.Distance(TeaP2Layout.Destination(s, a, time), TeaP2Layout.Destination(s, b, time)) > ContactRadius + 2 * AiJitter,
                    $"{Describe(s)} {a} and {b} have destinations clear of jitter (t={time:F2}).");
    }

    private static void CheckMoves(TeaP2State s)
    {
        foreach (var role in Roles)
        {
            for (var t = TeaP2Layout.MoveTimes[0]; t <= SegmentEnd; t += Step)
                if (TeaP2Layout.Destination(s, role, t) != TeaP2Layout.Destination(s, role, t - Step))
                    Check(TeaP2Layout.MoveTimes.Any(m => m > t - Step && m <= t), $"{role} only changes destination at a move time.");
            for (var i = 1; i < TeaP2Layout.MoveTimes.Count; i++)
            {
                var moved = TeaP2Layout.Destination(s, role, TeaP2Layout.MoveTimes[i]) != TeaP2Layout.Destination(s, role, TeaP2Layout.MoveTimes[i - 1]);
                Check(TeaP2Layout.MoveAt(s, role, TeaP2Layout.MoveTimes[i], TeaP2Layout.MoveTimes[i - 1]).HasValue == moved, $"{role} gets a move order only when its destination changes.");
            }
        }
    }

    private static Vector2 Travelled(TeaP2State s, PartyRole role, float time)
    {
        var times = TeaP2Layout.MoveTimes;
        var position = TeaP2Layout.Destination(s, role, times[0]);
        for (var i = 1; i < times.Count && times[i] <= time; i++)
        {
            var until = i + 1 < times.Count ? MathF.Min(times[i + 1], time) : time;
            var target = TeaP2Layout.Destination(s, role, times[i]);
            var offset = target - position;
            var step = (until - times[i]) * RunSpeed;
            position = offset.Length() <= step ? target : position + Vector2.Normalize(offset) * step;
        }
        return position;
    }

    private static bool Clear(Func<Vector2, bool> inside, Vector2 point)
        => !inside(point) && Enumerable.Range(0, 8).All(i => !inside(point + new Vector2(MathF.Sin(i * MathF.PI / 4f), MathF.Cos(i * MathF.PI / 4f)) * AiJitter));

    private static string Describe(TeaP2State s) => $"[water {s.WaterHealer}, lightning {s.LightningDps}, chakram {s.ChakramSpot}]";

    private static void Check(bool value, string message)
    {
        if (!value) throw new Exception(message);
    }
}
