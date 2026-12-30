using System.Numerics;
using AnoMech.Core;
using AnoMech.Core.Game.Geometry;
using AnoMech.Core.Game.Party;
using AnoMech.Core.SimObjects;
using AnoMech.Scenarios;
using AnoMech.Scenarios.Ucob;
using AnoMech.Scenarios.Ucob.P1;
using static AnoMech.Scenarios.Ucob.P1.UcobP1Arena;
using static AnoMech.Scenarios.Ucob.P1.UcobP1Rules;
using static AnoMech.Scenarios.Ucob.UcobConstants;
using static UcobSim;

internal static class UcobP1Checks
{
    private static readonly PartyRole[] NonTanks = Roles.Where(r => !r.IsTank()).ToArray();
    private static readonly PartyRole[] Dps = [PartyRole.MeleeDpsA, PartyRole.MeleeDpsB, PartyRole.PhysRangedDps];

    public static void Run()
    {
        CheckPlummet();
        CheckFireball();
        CheckSitOut();
        CheckTwisters();
        CheckLiquidHell();
        CheckTimeToLeave();
        CheckOrbs();
        CheckState();
        CheckUnattended();
        CheckTimelines();
        foreach (var strat in Strats)
        {
            CheckTwisterTimes(new UcobP1OpeningScenario(), 30f, strat, "P1 opening", UcobConstants.ActionId.Twister, shows: 1.9f);
            CheckTwisterTimes(new UcobP1SecondScenario(), 52f, strat, "P1 74%", UcobConstants.ActionId.Twister, shows: 1.9f);
            CheckTwisterTimes(new UcobP1ThirdScenario(), 58f, strat, "P1 44%", UcobConstants.ActionId.Twister, shows: 1.9f);
        }
        // Every pick at 20 fps, where a step is longest; UCOB_REPEATS soaks the bots' random offsets at 60 as well.
        var repeats = int.TryParse(Environment.GetEnvironmentVariable("UCOB_REPEATS"), out var n) ? n : 0;
        CheckEveryPick(20f);
        for (var i = 0; i < repeats; i++) CheckEveryPick(i % 2 == 0 ? 60f : 20f);
        Console.WriteLine("UCOB P1 checks passed.");
    }

    private static void CheckEveryPick(float fps)
    {
        foreach (var strat in Strats)
            foreach (var baiter in NonTanks)
            {
                foreach (var fireball in NonTanks) CheckOpening(strat, baiter, fireball, fps);
                foreach (var orb in Dps)
                {
                    CheckSecond(strat, baiter, orb, fps);
                    foreach (var fireball in NonTanks)
                        foreach (var hell in Roles.Skip(1)) CheckThird(strat, baiter, orb, fireball, hell, fps);
                }
            }
    }

    private static void CheckPlummet()
    {
        var at = Positions((0, new Vector2(0, -5)), (1, new Vector2(1, -5)), (4, new Vector2(2, -6)), (5, new Vector2(0, 5)), (6, new Vector2(0, -13)));
        Check(PlummetVictims(at, Vector2.Zero, at[0]!.Value).SequenceEqual([4]), "Plummet is for the tanks; anyone else inside its cone is caught by it.");

        // In the group's own logs it took 61 to 103% of the health of the 52 it caught, and none of them fell to the hit itself.
        foreach (var (spot, caught) in new[] { (new Vector2(2, -6), true), (new Vector2(0, 5), false) })
        {
            var world = new SimWorld { Party = new SimParty { PlayerRole = PartyRole.MeleeDpsA } };
            var fight = new UcobP1Fight(world, new UcobP1State(new UcobP1StateOverrides()));
            fight.Begin(Vector2.Zero, role => role == PartyRole.MeleeDpsA ? spot : new Vector2(0, role.IsTank() ? -5 : 10));
            ChatOutput.Lines.Clear();
            fight.Plummet();
            Check(Roles.All(role => world.Party.Get(role).IsAlive()), "Plummet by itself kills nobody.");
            Check(ChatOutput.Lines.Count == (caught ? 1 : 0), $"A player {(caught ? "in" : "out of")} Plummet is told {ChatOutput.Lines.Count} times.");
        }
    }

    private static void CheckTimelines()
    {
        Choose(PartyRole.ShieldHealer);
        CheckTimeline(new UcobP1OpeningScenario(), 0f, 30f, "P1 opening",
            ([ActionId.Plummet], [6.5f, 27.11f]), ([LockonId.Fireball], [10.57f]), ([ActionId.Twister], [10.66f]),
            ([ActionId.Fireball], [15.83f]), ([ActionId.DeathSentence], [19.93f]));
        CheckTimeline(new UcobP1SecondScenario(), 0f, 52f, "P1 74%",
            ([ActionId.LiquidHell], [8.5f, 9.66f, 10.82f, 11.98f, 13.15f, 20.71f, 21.87f, 23.03f, 24.2f, 25.36f]),
            ([ActionId.Generate], [14.35f, 36.71f]), ([ActionId.DeathSentence], [28.58f]), ([ActionId.Twister], [40.87f]), ([ActionId.Plummet], [48.03f]));
        CheckTimeline(new UcobP1ThirdScenario(), 0f, 58f, "P1 44%",
            ([ActionId.LiquidHell], [8.4f, 9.56f, 10.72f, 11.89f, 13.05f, 20.6f, 21.77f, 22.93f, 24.09f, 25.25f]),
            ([ActionId.Generate], [14.26f, 43.99f]), ([LockonId.Fireball], [20.38f]), ([ActionId.Fireball], [27.6f]),
            ([ActionId.DeathSentence], [32.74f]), ([ActionId.Plummet], [39.88f, 55.27f]), ([ActionId.Twister], [48.13f]));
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
        Check(FireballSitOut(PartyRole.PhysRangedDps, PartyRole.PhysRangedDps, UcobStrat.Tuuf) == PartyRole.CasterDps, "tuuf sends D4 out, whom H3 stands in for.");
    }

    private static void CheckTwisters()
    {
        var at = Positions((0, Vector2.Zero), (2, new Vector2(7, 0)), (3, new Vector2(9, 0)), (7, new Vector2(30, 0)));
        Check(TwisterTargets([5, 7, 1, 0, 3, 2, 4, 6], at).SequenceEqual([7, 0, 3, 2]), "Twisters take the first four living players of the draw.");
        Check(TwisterTrigger(at, new Vector2(1.2f, 0)) == 0, "Standing in a twister sets it off.");
        Check(TwisterTrigger(at, new Vector2(1.3f, 0)) == -1, "Standing beside a twister does not.");
        Check(TwisterBlown(at, Vector2.Zero, 0).SequenceEqual([2]), "Everyone else within 8 yalms is thrown.");
        var underfoot = new ObstacleField();
        underfoot.Add(new CircleObstacle(Vector2.Zero, TwisterAvoidRadius));
        foreach (var way in new[] { Vector2.UnitX, Vector2.UnitY, -Vector2.UnitX, -Vector2.UnitY })
            Check(Vector2.Distance(underfoot.Steer(Vector2.Zero, way, 5f), way) < 0.01f, $"A twister that shows underfoot is left straight ahead, not by way of {underfoot.Steer(Vector2.Zero, way, 5f)}.");
    }

    private static void CheckLiquidHell()
    {
        var at = Positions((0, new Vector2(0, -5)), (2, new Vector2(18.5f, 0)), (3, new Vector2(0, 19)), (4, new Vector2(17.5f, 0)));
        Check(FarHellTarget([4, 2, 3, 0], at, Vector2.Zero) == 2 && FarHellTarget([3, 4, 2, 0], at, Vector2.Zero) == 3,
            "Liquid Hell comes for anyone who stands far enough from the boss, not for the farthest.");
        (at[2], at[3]) = (null, null);
        Check(FarHellTarget([7, 0, 4], at, Vector2.Zero) == 0, "With nobody far off it comes for anyone at all.");
        Check(FarHellTarget([0, 1, 2], new Vector2?[8], Vector2.Zero) == -1, "Nobody left means no shot.");
        Check(UcobRules.Within(Positions((3, new Vector2(0, 15))), new Vector2(0, 9.1f), UcobPuddleKind.LiquidHell.Radius).SequenceEqual([3]), "A puddle burns within 6 yalms.");
    }

    // As in the group's own log: whoever leaves a fresh puddle or twister at once is unhurt, whoever stays is not.
    private static void CheckTimeToLeave()
    {
        foreach (var (kind, unhurt, burnt) in new[] { (UcobPuddleKind.LiquidHell, 3f, 3.2f), (UcobPuddleKind.Hypernova, 3.1f, 3.3f), (UcobPuddleKind.EarthShaker, 3f, 3.2f) })
        {
            Check(!DiesWithin(unhurt, Puddle), $"{kind.Cause}: nobody is hurt {unhurt} seconds after the hit.");
            Check(DiesWithin(burnt, Puddle), $"{kind.Cause}: {burnt} seconds after the hit it burns.");

            Action<float, Vector2?[]> Puddle(UcobStage stage)
            {
                var puddles = new UcobPuddles(stage, kind);
                puddles.Drop(Vector2.Zero);
                return puddles.Tick;
            }
        }
        Check(!DiesWithin(0.45f, Twister), "A twister that only just showed can still be left.");
        Check(DiesWithin(0.6f, Twister), "Staying in a twister sets it off.");

        static Action<float, Vector2?[]> Twister(UcobStage stage)
        {
            var twisters = new UcobTwisters(stage);
            twisters.Spawn([Vector2.Zero]);
            return twisters.Tick;
        }

        static bool DiesWithin(float seconds, Func<UcobStage, Action<float, Vector2?[]>> hazard)
        {
            var stage = new UcobStage(new SimWorld());
            var tick = hazard(stage);
            for (var i = 0; i < seconds * 100f; i++) tick(0.01f, stage.Positions());
            return stage.Positions().Contains(null);
        }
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
        Check(plain.FarBaiter == PartyRole.ShieldHealer && new UcobP1State(new UcobP1StateOverrides(), strat: UcobStrat.Tuuf).FarBaiter == PartyRole.PhysRangedDps,
            "The far baiter is H2 for minto and D3 for tuuf unless someone is chosen.");
        Check(plain.TwisterOrder.Order().SequenceEqual(Enumerable.Range(0, 8)), "The twister draw holds every slot once.");
        for (var i = 0; i < 200; i++)
        {
            var drawn = new UcobP1State(new UcobP1StateOverrides(), orbs: 2);
            Check(!drawn.FireballTarget.IsTank(), "The fireball never marks a tank.");
            Check(drawn.FirstOrbs.Concat(drawn.SecondOrbs).All(Dps.Contains) && drawn.FirstOrbs.Distinct().Count() == 2 && drawn.SecondOrbs.Distinct().Count() == 2,
                "Orbs mark two different players out of D1, D2 and D3, never H3.");
            Check(drawn.HellTarget != PartyRole.MainTank, "The fire never follows the boss's tank.");
            var picked = new UcobP1State(new UcobP1StateOverrides { OrbTarget = PartyRole.MeleeDpsB, HellTarget = PartyRole.MeleeDpsA }, orbs: 2);
            Check(picked.FirstOrbs.Contains(PartyRole.MeleeDpsB) && picked.SecondOrbs.Contains(PartyRole.MeleeDpsB) && picked.HellTarget == PartyRole.MeleeDpsA,
                "A chosen orb target takes one in both rounds, and a chosen fire target gets the fire.");
        }
        Check(new UcobP1State(new UcobP1StateOverrides { OrbTarget = PartyRole.MeleeDpsA, HellTarget = PartyRole.MeleeDpsA }, orbs: 2) is { HellTarget: PartyRole.MeleeDpsA } both
            && both.FirstOrbs.Contains(PartyRole.MeleeDpsA), "The fire may follow someone with an orb.");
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
        // Some draws have the fire burn everybody before there is an orb.
        Check(Enumerable.Range(0, 50).Any(_ => Play(new UcobP1SecondScenario(), 40f, 60f, ai: null).Deaths.Contains("黑球在拘束裝置外爆炸")),
            "Standing still wipes to the orb.");
        Check(Play(new UcobP1ThirdScenario(), 12f, 60f, ai: null).Deaths.Contains("站在液體地獄的火圈裡"), "Standing still burns in Liquid Hell.");
    }

    private static void CheckOpening(UcobStrat strat, PartyRole baiter, PartyRole fireball, float fps)
    {
        var name = $"{strat} opening, baiter {baiter}, fireball {fireball}, {fps} fps";
        Choose(baiter, fireball);
        PartyRole[] sharers = [];
        Play(new UcobP1OpeningScenario(), 30f, fps, (int)strat, name, (15.8f, world => sharers = Around(world, fireball)));
        Check(sharers.Length == 5 && !sharers.Contains(FireballSitOut(baiter, fireball, strat)), $"{name}: the tanks and the sit-out stay out of the fireball.");
    }

    private static void CheckSecond(UcobStrat strat, PartyRole baiter, PartyRole orb, float fps)
    {
        var name = $"{strat} 74%, baiter {baiter}, orb {orb}, {fps} fps";
        Choose(baiter, orb: orb);
        var run = Play(new UcobP1SecondScenario(), 52f, fps, (int)strat, name, (8f, world => BossOn(world, Marker2, name)), (47f, world => BossOn(world, Marker2, name)));
        Check(run.Count(UcobConstants.ActionId.Hatch) == 2, $"{name}: both orbs burst.");
        Check(run.Hell.Count == 10 && run.Hell.All(OnTheFence), $"{name}: ten puddles, all baited along the fence.");
    }

    private static void CheckThird(UcobStrat strat, PartyRole baiter, PartyRole orb, PartyRole fireball, PartyRole hell, float fps)
    {
        var name = $"{strat} 44%, baiter {baiter}, orb {orb}, fireball {fireball}, fire on {hell}, {fps} fps";
        Choose(baiter, fireball, orb, hell);
        PartyRole[] sharers = [];
        var run = Play(new UcobP1ThirdScenario(), 58f, fps, (int)strat, name,
            (8f, world => BossOn(world, Marker3, name)), (27.6f, world => sharers = Around(world, fireball)), (53f, world => BossOn(world, Marker3, name)));
        Check(run.Count(UcobConstants.ActionId.Hatch) == 4, $"{name}: all four orbs burst.");
        Check(run.Hell.Count == 10 && run.Hell.Take(5).All(OnTheFence), $"{name}: the baited puddles stay on the fence.");
        Check(strat == UcobStrat.Tuuf ? sharers.Length >= 6 && sharers.Contains(hell) == (hell == fireball) : sharers.Count(r => !r.IsTank()) is 5 or 6,
            $"{name}: {string.Join(", ", sharers)} share the fireball.");
    }

    private static void Choose(PartyRole baiter, PartyRole? fireball = null, PartyRole? orb = null, PartyRole? hell = null)
    {
        var overrides = UcobP1SettingsWindow.Shared.Overrides;
        (overrides.FarBaiter, overrides.FireballTarget, overrides.OrbTarget, overrides.HellTarget) = (baiter, fireball, orb, hell);
    }

    private static PartyRole[] Around(SimWorld world, PartyRole target)
        => Roles.Where(r => Vector3.Distance(world.Party.Get(r)!.Position, world.Party.Get(target)!.Position) <= FireballRadius).ToArray();

    private static bool OnTheFence(Vector2 puddle) => puddle.Length() is > 17.5f and < UcobSim.ArenaRadius;

    private static void BossOn(SimWorld world, Vector2 marker, string name)
    {
        var off = Vector2.Distance(Flat(world.Enemies.First(e => e.BNpcBaseId == UcobConstants.BNpcBaseId.Twintania).Position), marker);
        Check(off < 1.5f, $"{name}: the boss is {off:F1} yalms off its marker at {world.Elapsed:F1}.");
    }
}
