using System.Numerics;
using AnoMech.Core.Game.Party;
using AnoMech.Core.SimObjects;
using AnoMech.Scenarios;
using AnoMech.Scenarios.Ucob;
using AnoMech.Scenarios.Ucob.P1;
using static AnoMech.Scenarios.Ucob.P1.UcobP1Arena;
using static AnoMech.Scenarios.Ucob.P1.UcobP1Rules;

internal static class UcobP1Checks
{
    private const float ArenaRadius = 22f;
    private static readonly PartyRole[] Roles = Enum.GetValues<PartyRole>();
    private static readonly PartyRole[] NonTanks = Roles.Where(r => !r.IsTank()).ToArray();
    private static readonly PartyRole[] Dps = [PartyRole.MeleeDpsA, PartyRole.MeleeDpsB, PartyRole.PhysRangedDps];

    public static void Run()
    {
        CheckPlummet();
        CheckFireball();
        CheckSitOut();
        CheckTwisters();
        CheckLiquidHell();
        CheckOrbs();
        CheckState();
        CheckUnattended();
        // Every pick at 20 fps, where a step is longest; UCOB_REPEATS soaks the bots' random offsets at 60 as well.
        var repeats = int.TryParse(Environment.GetEnvironmentVariable("UCOB_REPEATS"), out var n) ? n : 0;
        CheckEveryPick(20f);
        for (var i = 0; i < repeats; i++) CheckEveryPick(i % 2 == 0 ? 60f : 20f);
        Console.WriteLine("UCOB P1 checks passed.");
    }

    private static void CheckEveryPick(float fps)
    {
        foreach (var baiter in NonTanks)
        {
            foreach (var fireball in NonTanks) CheckOpening(baiter, fireball, fps);
            foreach (var orb in Dps)
            {
                CheckSecond(baiter, orb, fps);
                foreach (var fireball in NonTanks)
                    foreach (var hell in Roles.Skip(1)) CheckThird(baiter, orb, fireball, hell, fps);
            }
        }
    }

    private static void CheckPlummet()
    {
        var at = Positions((0, new Vector2(0, -5)), (1, new Vector2(1, -5)), (4, new Vector2(2, -6)), (5, new Vector2(0, 5)), (6, new Vector2(0, -13)));
        Check(PlummetVictims(at, Vector2.Zero, at[0]!.Value, new bool[8]).SequenceEqual([4]), "Plummet kills only non-tanks inside its cone.");
        var vulnerable = new bool[8];
        vulnerable[1] = true;
        Check(PlummetVictims(at, Vector2.Zero, at[0]!.Value, vulnerable).SequenceEqual([1, 4]), "Plummet kills a tank still carrying the slashing debuff.");
    }

    private static void CheckFireball()
    {
        var four = Positions((2, Vector2.Zero), (3, new Vector2(3.9f, 0)), (4, new Vector2(0, 3.9f)), (5, new Vector2(1, 0)), (6, new Vector2(4.1f, 0)));
        Check(FireballVictims(four, 2).Count == 0, "Four sharers survive the fireball.");
        four[5] = null;
        Check(FireballVictims(four, 2).SequenceEqual([2, 3, 4]), "Three sharers die, and nobody outside does.");
        Check(FireballVictims(four, 5).Count == 0, "A dead target means no fireball.");
    }

    private static void CheckSitOut()
    {
        Check(FireballSitOut(PartyRole.ShieldHealer, PartyRole.MeleeDpsA) == PartyRole.ShieldHealer, "The baiter sits out.");
        Check(FireballSitOut(PartyRole.ShieldHealer, PartyRole.ShieldHealer) == PartyRole.PhysRangedDps, "D3 sits out for a marked baiter.");
        Check(FireballSitOut(PartyRole.PhysRangedDps, PartyRole.PhysRangedDps) == PartyRole.ShieldHealer, "H2 sits out for D3 when D3 baits and is marked.");
    }

    private static void CheckTwisters()
    {
        var at = Positions((0, Vector2.Zero), (2, new Vector2(7, 0)), (3, new Vector2(9, 0)), (7, new Vector2(30, 0)));
        Check(TwisterTargets([5, 7, 1, 0, 3, 2, 4, 6], at).SequenceEqual([7, 0, 3, 2]), "Twisters take the first four living players of the draw.");
        Check(TwisterTrigger(at, new Vector2(1.2f, 0)) == 0, "Standing in a twister sets it off.");
        Check(TwisterTrigger(at, new Vector2(1.3f, 0)) == -1, "Standing beside a twister does not.");
        Check(TwisterBlown(at, Vector2.Zero, 0).SequenceEqual([2]), "Everyone else within 8 yalms is thrown.");
    }

    private static void CheckLiquidHell()
    {
        var at = Positions((0, new Vector2(0, -5)), (2, new Vector2(14, 0)), (3, new Vector2(0, 15)));
        Check(FarthestFrom(at, Vector2.Zero) == 3, "Liquid Hell is baited by whoever stands farthest from the boss.");
        Check(FarthestFrom(new Vector2?[8], Vector2.Zero) == -1, "Nobody left means no shot.");
        Check(HellVictims(at, new Vector2(0, 9.1f)).SequenceEqual([3]), "A puddle burns within 6 yalms.");
    }

    private static void CheckOrbs()
    {
        var at = Positions((4, Marker1 + new Vector2(1.9f, 0)), (5, Marker1 + new Vector2(0, 7)), (6, Marker1 + new Vector2(0, 11)));
        Check(OrbTouchedBy(at, Marker1 + new Vector2(3, 0)) == 4 && OrbTouchedBy(at, Marker1 + new Vector2(3.5f, 0)) == -1, "An orb bursts on contact.");
        Check(InNeurolink(at[4]!.Value, [Marker2, Marker1]) && !InNeurolink(at[5]!.Value, [Marker2, Marker1]), "Only the disc of a neurolink contains an orb.");
        Check(OrbVictims(at, Marker1, 4, false).SequenceEqual([5]), "The carrier survives; anyone else within 8 yalms dies.");
        Check(OrbVictims(at, Marker1, 4, true).SequenceEqual([4, 5]), "A carrier still hypersensitive dies as well.");
    }

    private static void CheckState()
    {
        var plain = new UcobP1State(new UcobP1StateOverrides());
        Check(plain.FarBaiter == PartyRole.ShieldHealer, "The far baiter defaults to H2.");
        Check(plain.TwisterOrder.Order().SequenceEqual(Enumerable.Range(0, 8)), "The twister draw holds every slot once.");
        for (var i = 0; i < 200; i++)
        {
            var drawn = new UcobP1State(new UcobP1StateOverrides(), orbs: 2);
            Check(!drawn.FireballTarget.IsTank(), "The fireball never marks a tank.");
            Check(drawn.FirstOrbs.Concat(drawn.SecondOrbs).All(Dps.Contains) && drawn.FirstOrbs.Distinct().Count() == 2 && drawn.SecondOrbs.Distinct().Count() == 2,
                "Orbs mark two different players out of D1, D2 and D3, never H3.");
            Check(drawn.HellTarget != PartyRole.MainTank && !drawn.FirstOrbs.Contains(drawn.HellTarget), "The fire follows neither the boss's tank nor an orb target.");
            var picked = new UcobP1State(new UcobP1StateOverrides { OrbTarget = PartyRole.MeleeDpsB, HellTarget = PartyRole.MeleeDpsA }, orbs: 2);
            Check(picked.FirstOrbs.Contains(PartyRole.MeleeDpsB) && picked.SecondOrbs.Contains(PartyRole.MeleeDpsB) && picked.HellTarget == PartyRole.MeleeDpsA,
                "A chosen orb target takes one in both rounds, and the draw leaves a chosen fire target free.");
        }
        var set = new UcobP1State(new UcobP1StateOverrides { FarBaiter = PartyRole.PhysRangedDps, FireballTarget = PartyRole.CasterDps });
        Check(set is { FarBaiter: PartyRole.PhysRangedDps, FireballTarget: PartyRole.CasterDps }, "Overrides are honoured.");
        var bad = new UcobP1State(new UcobP1StateOverrides { FarBaiter = PartyRole.MainTank, FireballTarget = PartyRole.OffTank, OrbTarget = PartyRole.CasterDps }, orbs: 1);
        Check(bad.FarBaiter == PartyRole.ShieldHealer && !bad.FireballTarget.IsTank() && Dps.Contains(bad.FirstOrbs[0]), "Roles that cannot take a mechanic are rejected.");
        var shared = AnoMech.Core.Game.MultiplayerOverrides.Deserialize<UcobP1StateOverrides>(AnoMech.Core.Game.MultiplayerOverrides.Serialize(
            new UcobP1StateOverrides { FarBaiter = PartyRole.MeleeDpsA, OrbTarget = PartyRole.MeleeDpsB }));
        Check(shared is { FarBaiter: PartyRole.MeleeDpsA, OrbTarget: PartyRole.MeleeDpsB, FireballTarget: null }, "Overrides survive the multiplayer round trip.");
    }

    // With nobody moving, each part must fail on its own mechanic; otherwise the runs below prove nothing.
    private static void CheckUnattended()
    {
        Choose(PartyRole.ShieldHealer);
        Check(Play(new UcobP1OpeningScenario(), 16f, 60f, ai: null).Deaths.Contains("踩到旋風"), "Standing still is caught by the twisters.");
        Check(Play(new UcobP1SecondScenario(), 40f, 60f, ai: null).Deaths.Contains("黑球在拘束裝置外爆炸"), "Standing still wipes to the orb.");
        Check(Play(new UcobP1ThirdScenario(), 12f, 60f, ai: null).Deaths.Contains("站在液體地獄的火圈裡"), "Standing still burns in Liquid Hell.");
    }

    private static void CheckOpening(PartyRole baiter, PartyRole fireball, float fps)
    {
        var name = $"opening, baiter {baiter}, fireball {fireball}, {fps} fps";
        Choose(baiter, fireball);
        PartyRole[] sharers = [];
        Play(new UcobP1OpeningScenario(), 30f, fps, 0, name, (15.8f, world => sharers = Around(world, fireball)));
        Check(sharers.Length == 5 && !sharers.Contains(FireballSitOut(baiter, fireball)), $"{name}: the tanks and the sit-out stay out of the fireball.");
    }

    private static void CheckSecond(PartyRole baiter, PartyRole orb, float fps)
    {
        var name = $"74%, baiter {baiter}, orb {orb}, {fps} fps";
        Choose(baiter, orb: orb);
        var run = Play(new UcobP1SecondScenario(), 52f, fps, 0, name, (8f, world => BossOn(world, Marker2, name)), (47f, world => BossOn(world, Marker2, name)));
        Check(run.Count(UcobConstants.ActionId.Hatch) == 2, $"{name}: both orbs burst.");
        Check(run.Hell.Count == 10 && run.Hell.All(OnTheFence), $"{name}: ten puddles, all baited along the fence.");
    }

    private static void CheckThird(PartyRole baiter, PartyRole orb, PartyRole fireball, PartyRole hell, float fps)
    {
        var name = $"44%, baiter {baiter}, orb {orb}, fireball {fireball}, fire on {hell}, {fps} fps";
        Choose(baiter, fireball, orb, hell);
        PartyRole[] sharers = [];
        var run = Play(new UcobP1ThirdScenario(), 58f, fps, 0, name,
            (8f, world => BossOn(world, Marker3, name)), (27.4f, world => sharers = Around(world, fireball)), (53f, world => BossOn(world, Marker3, name)));
        Check(run.Count(UcobConstants.ActionId.Hatch) == 4, $"{name}: all four orbs burst.");
        Check(run.Hell.Count == 10 && run.Hell.Take(5).All(OnTheFence), $"{name}: the baited puddles stay on the fence.");
        Check(sharers.Count(r => !r.IsTank()) is 5 or 6, $"{name}: {sharers.Length} share the fireball.");
    }

    private static void Choose(PartyRole baiter, PartyRole? fireball = null, PartyRole? orb = null, PartyRole? hell = null)
    {
        var overrides = UcobP1SettingsWindow.Shared.Overrides;
        (overrides.FarBaiter, overrides.FireballTarget, overrides.OrbTarget, overrides.HellTarget) = (baiter, fireball, orb, hell);
    }

    private static PartyRole[] Around(SimWorld world, PartyRole target)
        => Roles.Where(r => Vector3.Distance(world.Party.Get(r)!.Position, world.Party.Get(target)!.Position) <= FireballRadius).ToArray();

    private static bool OnTheFence(Vector2 puddle) => puddle.Length() is > 17.5f and < ArenaRadius;

    private static void BossOn(SimWorld world, Vector2 marker, string name)
    {
        var off = Vector2.Distance(Flat(world.Enemies[0].Position), marker);
        Check(off < 1.5f, $"{name}: the boss is {off:F1} yalms off its marker at {world.Elapsed:F1}.");
    }

    private sealed record Played(SimWorld World, string[] Deaths)
    {
        public int Count(uint action) => World.Casts.Count(c => c.ActionId == action);
        public List<Vector2> Hell => World.EventObjects.Where(o => o.EObjId == UcobConstants.EObjId.LiquidHell).Select(o => Flat(o.Position)).ToList();
    }

    // Runs the shipped scenario from start to end. Given a name, nobody may die or leave the arena.
    private static Played Play(IScenario scenario, float end, float fps, int? ai, string? name = null, params (float At, Action<SimWorld> Look)[] looks)
    {
        var world = new SimWorld { ArenaRadius = ArenaRadius };
        foreach (var member in world.Party.ActiveMembers()) member.SimulateMovement = true;
        scenario.Run(world, ai);
        foreach (var (at, look) in looks) world.Events.Add(at, () => look(world));
        var dt = 1f / fps;
        while (world.Elapsed < end)
        {
            world.Tick(dt);
            scenario.Tick(dt, world.Elapsed);
            if (name == null) continue;
            foreach (var role in Roles)
            {
                var member = world.Party.Get(role)!;
                Check(member.IsAlive(), $"{name}: {role} died at {world.Elapsed:F2}: {member.DeathCause} at {Flat(member.Position)}");
                Check(Flat(member.Position).Length() < ArenaRadius - 0.4f, $"{name}: {role} left the arena at {world.Elapsed:F2}.");
            }
        }
        return new Played(world, Roles.Select(r => world.Party.Get(r)!.DeathCause).OfType<string>().ToArray());
    }

    private static Vector2 Flat(Vector3 v) => new(v.X, v.Z);

    private static Vector2?[] Positions(params (int Role, Vector2 At)[] alive)
    {
        var positions = new Vector2?[8];
        foreach (var (role, at) in alive) positions[role] = at;
        return positions;
    }

    private static void Check(bool value, string message)
    {
        if (!value) throw new Exception(message);
    }
}
