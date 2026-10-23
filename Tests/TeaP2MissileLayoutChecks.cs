using System.Numerics;
using AnoMech.Core.Game.Party;
using AnoMech.Scenarios.Tea.P2;
using static AnoMech.Scenarios.Tea.P2.TeaP2MissileRules;
using Layout = AnoMech.Scenarios.Tea.P2.TeaP2MissileLayout;

internal static class TeaP2MissileLayoutChecks
{
    private const float AiJitter = 0.3f;
    private const float Margin = 2 * AiJitter;
    private const float RunSpeed = 6f;
    private const float Step = 0.05f;

    private static readonly PartyRole[] Roles = Enum.GetValues<PartyRole>();
    private const PartyRole MT = PartyRole.MainTank, OT = PartyRole.OffTank, H1 = PartyRole.RegenHealer, H2 = PartyRole.ShieldHealer;
    private const PartyRole D1 = PartyRole.MeleeDpsA, D2 = PartyRole.MeleeDpsB, D3 = PartyRole.PhysRangedDps, D4 = PartyRole.CasterDps;

    // Spec tables, role order MT, OT, H1, H2, D1, D2, D3, D4.
    private static readonly Vector2[] SpecStart = [new(-12, -11), new(-4, 10), new(-1, -2), new(0, 2), new(-3, -6), new(4, 10), new(-1, 5), new(-5, 15)];
    private static readonly Vector2[] SpecPre = [new(-13, -10), new(-4, 10), new(0, -2), new(0, 2), new(-2, -7), new(1, 7)];
    private static readonly Vector2[] SpecGroup = [new(0, -3), new(0, 3), new(-1, -6), new(0, 6), new(2, -5), new(2, 3)];
    private static readonly Vector2[] SpecGroupSwapped = [new(0, -3), new(0, 3), new(-1, -6), new(0, 6), new(3, 5), new(2, -4)];
    private static readonly Vector2[] SpecFlare = [new(11, -6), new(-1, 8), new(0, -2), new(0, 2), new(2, -10), new(-4, 10), new(-5, -4), new(-6, 3)];

    private static readonly Dictionary<(PartyRole, PartyRole), Vector2[]> SpecStack = new()
    {
        [(D1, H1)] = [new(8, -12), new(-4, 11), new(0, -2), new(1, 1), new(17, 0), new(5, 13), new(17, -3), new(15, 3)],
        [(D1, H2)] = [new(8, -12), new(-4, 11), new(0, -3), new(1, 0), new(17, 0), new(4, 13), new(17, -3), new(15, 3)],
        [(D3, H1)] = [new(9, -12), new(-4, 10), new(0, -2), new(1, 1), new(13, -2), new(1, 12), new(18, 0), new(15, 3)],
        [(D3, H2)] = [new(8, -12), new(-4, 11), new(0, -2), new(1, 0), new(13, -2), new(3, 13), new(18, 0), new(15, 3)],
        [(D4, H1)] = [new(10, -10), new(-4, 11), new(0, -2), new(1, 1), new(13, -2), new(4, 13), new(16, -3), new(18, 0)],
        [(D4, H2)] = [new(10, -11), new(-4, 11), new(0, -2), new(1, 0), new(13, -2), new(3, 13), new(17, -3), new(18, 0)],
    };

    public static void Run()
    {
        CheckSpecFidelity();
        CheckMinesFollowBaits();
        foreach (var holdersAreDps in new[] { false, true })
        for (var pair = 0; pair < 6; pair++)
        foreach (var ice in new[] { MT, OT })
        foreach (var water in new[] { D1, D3, D4 })
        foreach (var lightning in new[] { H1, H2 })
        {
            var s = new TeaP2MissileState(new TeaP2MissileStateOverrides
            {
                HoldersAreDps = holdersAreDps, EnumerationPair = pair, IceTank = ice, WaterDps = water, LightningHealer = lightning,
            });
            CheckBaits(s);
            CheckEarthAndMinefield(s);
            CheckEnumeration(s);
            CheckIce(s);
            CheckMines(s);
            CheckSecondPasses(s);
            CheckNoStrayContact(s);
            CheckStacks(s);
            CheckFlare(s);
            CheckFlareFollowing(s);
            CheckMoves(s);
        }
        Console.WriteLine("TEA P2 missile layout checks passed.");
    }

    private static void CheckSpecFidelity()
    {
        foreach (var role in Roles)
        {
            Near(Layout.Start(role), SpecStart[(int)role], $"Start {role}");
            Near(Layout.Flare(role), SpecFlare[(int)role], $"Flare {role}");
            foreach (var ((water, lightning), spots) in SpecStack)
                Near(Layout.Stack(water, lightning, role), spots[(int)role], $"Stack {water}/{lightning} {role}");
        }
        PartyRole[] pre = [MT, OT, H1, H2, D1, D2];
        for (var i = 0; i < pre.Length; i++) Near(Layout.Pre(pre[i]), SpecPre[i], $"Pre {pre[i]}");
        PartyRole[] group = [H1, H2, D1, D2, D3, D4];
        for (var i = 0; i < group.Length; i++)
        {
            Near(Layout.Group(group[i], false), SpecGroup[i], $"Group {group[i]}");
            Near(Layout.Group(group[i], true), SpecGroupSwapped[i], $"Swapped group {group[i]}");
        }
        Near(Layout.EarthBait(D3), new(13, 10), "Earth bait D3");
        Near(Layout.EarthBait(D4), new(-2, 19), "Earth bait D4");
        Near(Layout.MineBait(D3), new(10, 13), "Mine bait D3");
        Near(Layout.MineBait(D4), new(4, 18), "Mine bait D4");
        Near(Layout.IceSpot(MT), new(-14, -8), "MT ice spot");
        Near(Layout.IceSpot(OT), new(-15, 9), "OT ice spot");
        Near(Layout.OtherTankSpot(MT), new(-4, 10), "OT while MT has ice");
        Near(Layout.OtherTankSpot(OT), new(-8, -12), "MT while OT has ice");
    }

    // Players bait the mines where they stand; the off-tank has to soak them there, not at the table spot.
    private static void CheckMinesFollowBaits()
    {
        var s = new TeaP2MissileState(new TeaP2MissileStateOverrides { IceTank = OT })
        {
            Mines = (new Vector2(9, 14), new Vector2(3, 19.5f)),
        };
        var soak = Layout.Destination(s, OT, Layout.MineLeave);
        Check(Vector2.Distance(soak, s.Mines.Value.A) <= MineTriggerRadius - Margin && Vector2.Distance(soak, s.Mines.Value.B) <= MineTriggerRadius - Margin,
            "The off-tank soaks the mines where they were baited.");
    }

    private static void CheckBaits(TeaP2MissileState s)
    {
        foreach (var t in new[] { EarthCastStart, MinefieldCastStart })
        {
            var bj = BjAt(t);
            var order = Roles.OrderByDescending(r => Vector2.Distance(At(s, r, t), bj)).ToArray();
            Check(order.Take(2).Order().SequenceEqual([D3, D4]), $"{Describe(s)} D3 and D4 are the farthest from Brute Justice at {t}.");
            Check(Vector2.Distance(At(s, order[1], t), bj) - Vector2.Distance(At(s, order[2], t), bj) >= 1f, $"{Describe(s)} the baits are clear of the third farthest at {t}.");
        }
    }

    private static void CheckEarthAndMinefield(TeaP2MissileState s)
    {
        Vector2[] earth = [Layout.EarthBait(D3), Layout.EarthBait(D4)];
        Vector2[] mines = [Layout.MineBait(D3), Layout.MineBait(D4)];
        foreach (var r in Roles)
        {
            Check(earth.All(e => Vector2.Distance(At(s, r, EarthResolve), e) > EarthRadius + AiJitter), $"{Describe(s)} {r} is out of the earth missiles.");
            Check(mines.All(m => Vector2.Distance(At(s, r, MinefieldResolve), m) > MinefieldRadius + AiJitter), $"{Describe(s)} {r} is out of the minefield.");
        }
        for (var t = EarthResolve; t <= PuddleEnd; t += Step)
            foreach (var r in Roles)
                Check(earth.All(e => Vector2.Distance(At(s, r, t), e) > EarthRadius + AiJitter), $"{Describe(s)} {r} stays off the earth puddles (t={t:F2}).");
    }

    private static void CheckEnumeration(TeaP2MissileState s)
    {
        foreach (var target in new[] { s.Enumeration.First, s.Enumeration.Second })
        {
            var at = At(s, target, EnumerationResolve);
            var distances = Roles.Select(r => Vector2.Distance(At(s, r, EnumerationResolve), at)).ToArray();
            Check(distances.Count(d => d <= EnumerationRadius) == EnumerationSize, $"{Describe(s)} exactly three share {target}'s enumeration.");
            Check(distances.All(d => MathF.Abs(d - EnumerationRadius) >= Margin), $"{Describe(s)} nobody is on the edge of {target}'s enumeration.");
        }
    }

    private static void CheckIce(TeaP2MissileState s)
    {
        var at = At(s, s.IceTank, EnumerationResolve);
        foreach (var r in Roles.Where(r => r != s.IceTank))
            Check(Vector2.Distance(At(s, r, EnumerationResolve), at) > IceRadius + Margin, $"{Describe(s)} {r} is clear of the ice missile.");
        Check(Vector2.Distance(at, FirstTornado) <= IceRadius + TornadoRadius - Margin, $"{Describe(s)} the ice reaches the tornado.");
    }

    private static void CheckMines(TeaP2MissileState s)
    {
        foreach (var mine in new[] { Layout.MineBait(D3), Layout.MineBait(D4) })
        {
            float? triggered = null;
            for (var t = MinefieldResolve; t <= ShrapnelTime; t += Step)
            {
                // A mine is consumed when it goes off, so others only have to avoid it until then.
                foreach (var r in Roles.Where(r => r != OT && triggered == null))
                    Check(Vector2.Distance(At(s, r, t), mine) > MineTriggerRadius + Margin, $"{Describe(s)} {r} keeps off the mine (t={t:F2}).");
                if (triggered == null && Vector2.Distance(At(s, OT, t), mine) <= MineTriggerRadius)
                {
                    triggered = t;
                    foreach (var r in Roles.Where(r => r != OT))
                        Check(Vector2.Distance(At(s, r, t), mine) > MineBlastRadius + Margin, $"{Describe(s)} {r} is clear when the mine goes off.");
                }
            }
            Check(triggered != null, $"{Describe(s)} the off-tank sets the mine off in time.");
            Check(Enumerable.Range(0, 400).Any(i => MinefieldResolve + i * Step <= ShrapnelTime && Vector2.Distance(At(s, OT, MinefieldResolve + i * Step), mine) <= MineTriggerRadius - AiJitter * 2),
                $"{Describe(s)} the off-tank steps well inside the mine.");
        }
    }

    private static void CheckSecondPasses(TeaP2MissileState s)
    {
        var north = s.Swapped ? D4 : D3;
        var south = s.Swapped ? D3 : D4;
        Touch(s, H1, north, Layout.HealerPass + 1f, NisiRemainingPaired);
        Touch(s, H2, south, Layout.HealerPass + 1f, NisiRemainingPaired);
        Touch(s, MT, D1, Layout.MeleePass + 1f, NisiRemainingPaired);
        Touch(s, OT, D2, Layout.OffTankPass + 1f, NisiRemainingOffTankPair);
    }

    private static void CheckNoStrayContact(TeaP2MissileState s)
    {
        for (var t = 0f; t <= SegmentEnd; t += Step)
            foreach (var a in Roles)
            foreach (var b in Roles.Where(b => b > a && b != SecondPassPartner(a, s.Swapped)))
                Check(Vector2.Distance(At(s, a, t), At(s, b, t)) > TeaP2Rules.ContactRadius + Margin, $"{Describe(s)} {a} and {b} never touch (t={t:F2}).");
        foreach (var time in Layout.MoveTimes)
            foreach (var a in Roles)
            foreach (var b in Roles.Where(b => b > a && b != SecondPassPartner(a, s.Swapped)))
                Check(Vector2.Distance(Layout.Destination(s, a, time), Layout.Destination(s, b, time)) > TeaP2Rules.ContactRadius + Margin,
                    $"{Describe(s)} {a} and {b} have destinations clear of jitter (t={time:F2}).");
    }

    private static void CheckStacks(TeaP2MissileState s)
    {
        var positions = Roles.Select(r => (Vector2?)At(s, r, StackResolve)).ToArray();
        var waterResist = new bool[8];
        waterResist[(int)s.WaterResistHealer] = true;
        var lightningResist = new bool[8];
        lightningResist[(int)s.LightningResistDps] = true;
        var water = (int)s.WaterDps;
        var lightning = (int)s.LightningHealer;
        Check(TeaP2Rules.WaterVictims(positions, water, waterResist).Count == 0, $"{Describe(s)} the second water stack kills nobody.");
        Check(TeaP2Rules.LightningVictims(positions, lightning, lightningResist).Count == 0, $"{Describe(s)} the second lightning stack kills nobody.");
        Check(TeaP2Rules.Sharers(positions, water).Count >= 2, $"{Describe(s)} at least two share water.");
        Check(TeaP2Rules.Sharers(positions, lightning).Contains((int)s.WaterResistHealer), $"{Describe(s)} the other healer shares lightning.");
        Check(!TeaP2Rules.Sharers(positions, water).Contains(lightning) && !TeaP2Rules.Sharers(positions, lightning).Contains(water), $"{Describe(s)} the stacks stay apart.");
    }

    private static void CheckFlare(TeaP2MissileState s)
    {
        var order = Roles.OrderBy(r => Vector2.Distance(At(s, r, FlareResolve), BjEast)).ToArray();
        Check(order[0] == MT, $"{Describe(s)} the main tank is closest to Brute Justice.");
        Check(Vector2.Distance(At(s, order[1], FlareResolve), BjEast) - Vector2.Distance(At(s, MT, FlareResolve), BjEast) >= 1f, $"{Describe(s)} the main tank is clearly closest.");
        var tornado = Layout.Stack(s.WaterDps, s.LightningHealer, s.WaterDps);
        foreach (var aim in Jittered(At(s, MT, FlareResolve)))
        {
            Check(InsideFlare(BjEast, aim, tornado), $"{Describe(s)} the flarethrower reaches the second tornado.");
            foreach (var r in Roles.Where(r => r != MT))
                Check(Jittered(At(s, r, FlareResolve)).All(p => !InsideFlare(BjEast, aim, p)), $"{Describe(s)} {r} is out of the flarethrower.");
        }
    }

    // The scenario lets Brute Justice follow the main tank; this replays the engine's follow (6 y/s, stop at
    // BjFollowDistance, 0.5 s pause on arrival, rooted while casting or swinging) to see where it ends up.
    private static void CheckFlareFollowing(TeaP2MissileState s)
    {
        (float From, float To)[] rooted =
        [
            (2.18f, 5.48f), (25.37f, 29.67f), (32.52f, 36.72f),
            (0.21f, 0.81f), (6.29f, 6.89f), (9.32f, 9.92f), (12.36f, 12.96f), (15.40f, 16f), (18.44f, 19.04f), (21.49f, 22.09f), (24.52f, 25.12f), (31.58f, 32.18f),
        ];
        const float frame = 1f / 60f;
        var bj = BjStart;
        var pause = 0f;
        var moving = false;
        for (var t = 0f; t < FlareResolve; t += frame)
        {
            if (rooted.Any(r => t >= r.From && t < r.To)) continue;
            if (pause > 0f) { pause -= frame; continue; }
            var mt = At(s, MT, t);
            if (Vector2.Distance(bj, mt) <= BjFollowDistance) { if (moving) pause = 0.5f; moving = false; }
            else { bj = Advance(bj, mt, frame); moving = true; }
        }
        var positions = Roles.Select(r => (Vector2?)At(s, r, FlareResolve)).ToArray();
        var order = Roles.OrderBy(r => Vector2.Distance(positions[(int)r]!.Value, bj)).ToArray();
        Check(order[0] == MT, $"{Describe(s)} the main tank is closest to the following Brute Justice at ({bj.X:F1},{bj.Y:F1}).");
        Check(Vector2.Distance(positions[(int)order[1]]!.Value, bj) - Vector2.Distance(positions[(int)MT]!.Value, bj) >= 1f, $"{Describe(s)} the main tank is clearly closest to the following Brute Justice.");
        var tornado = Layout.Stack(s.WaterDps, s.LightningHealer, s.WaterDps);
        foreach (var aim in Jittered(positions[(int)MT]!.Value))
        {
            Check(InsideFlare(bj, aim, tornado), $"{Describe(s)} the flarethrower from the following Brute Justice reaches the second tornado.");
            foreach (var r in Roles.Where(r => r != MT))
                Check(Jittered(positions[(int)r]!.Value).All(p => !InsideFlare(bj, aim, p)), $"{Describe(s)} {r} is out of the flarethrower from the following Brute Justice.");
        }
    }

    private static void CheckMoves(TeaP2MissileState s)
    {
        foreach (var role in Roles)
        {
            for (var t = Layout.MoveTimes[0]; t <= SegmentEnd; t += Step)
                if (Layout.Destination(s, role, t) != Layout.Destination(s, role, t - Step))
                    Check(Layout.MoveTimes.Any(m => m > t - Step && m <= t), $"{role} only changes destination at a move time (t={t:F2}).");
            for (var i = 1; i < Layout.MoveTimes.Count; i++)
            {
                var moved = Layout.Destination(s, role, Layout.MoveTimes[i]) != Layout.Destination(s, role, Layout.MoveTimes[i - 1]);
                Check(Layout.MoveAt(s, role, Layout.MoveTimes[i], Layout.MoveTimes[i - 1]).HasValue == moved, $"{role} gets a move order only when its destination changes.");
            }
        }
    }

    private static void Touch(TeaP2MissileState s, PartyRole a, PartyRole b, float t, float deadline)
    {
        Check(t < deadline, $"{a} and {b} pass before the nisi runs out.");
        Check(Vector2.Distance(At(s, a, t), At(s, b, t)) <= TeaP2Rules.ContactRadius, $"{Describe(s)} {a} and {b} touch to pass nisi.");
    }

    private static readonly Dictionary<(TeaP2MissileState, PartyRole), (float Time, Vector2 From, Vector2 Target)[]> Legs = new();

    // Straight runs at full speed between the layout's destinations, starting from the start spot.
    private static Vector2 At(TeaP2MissileState s, PartyRole role, float time)
    {
        if (!Legs.TryGetValue((s, role), out var legs)) Legs[(s, role)] = legs = BuildLegs(s, role);
        var leg = legs.Last(l => l.Time <= time);
        return Advance(leg.From, leg.Target, time - leg.Time);
    }

    private static (float Time, Vector2 From, Vector2 Target)[] BuildLegs(TeaP2MissileState s, PartyRole role)
    {
        var times = Layout.MoveTimes.Where(m => m > 0f).Prepend(0f).ToArray();
        var legs = new (float Time, Vector2 From, Vector2 Target)[times.Length];
        var position = Layout.Start(role);
        for (var i = 0; i < times.Length; i++)
        {
            legs[i] = (times[i], position, Layout.Destination(s, role, times[i]));
            if (i + 1 < times.Length) position = Advance(position, legs[i].Target, times[i + 1] - times[i]);
        }
        return legs;
    }

    private static Vector2 Advance(Vector2 from, Vector2 target, float seconds)
    {
        var offset = target - from;
        var step = seconds * RunSpeed;
        return offset.Length() <= step ? target : from + Vector2.Normalize(offset) * step;
    }

    private static IEnumerable<Vector2> Jittered(Vector2 point)
        => Enumerable.Range(0, 8).Select(i => point + new Vector2(MathF.Sin(i * MathF.PI / 4f), MathF.Cos(i * MathF.PI / 4f)) * AiJitter).Prepend(point);

    private static void Near(Vector2 actual, Vector2 spec, string what)
        => Check(Vector2.Distance(actual, spec) <= 1.5f, $"{what} stays within 1.5 y of the logged median.");

    private static string Describe(TeaP2MissileState s)
        => $"[holders {(s.HoldersAreDps ? "DPS" : "supports")}, enumeration {s.Enumeration.First}+{s.Enumeration.Second}, ice {s.IceTank}, water {s.WaterDps}, lightning {s.LightningHealer}]";

    private static void Check(bool value, string message)
    {
        if (!value) throw new Exception(message);
    }
}
