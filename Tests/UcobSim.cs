using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Party;
using AnoMech.Core.SimObjects;
using AnoMech.Scenarios;
using AnoMech.Scenarios.Ucob;
using static AnoMech.Scenarios.Ucob.UcobConstants;

// Plays shipped UCOB scenarios against the stub world.
internal static class UcobSim
{
    internal const float ArenaRadius = 22f;
    internal static readonly PartyRole[] Roles = Enum.GetValues<PartyRole>();

    // Both strategies, or the one UCOB_STRAT names by its index in the menu.
    internal static readonly UcobStrat[] Strats =
        Enum.TryParse<UcobStrat>(Environment.GetEnvironmentVariable("UCOB_STRAT"), out var one) ? [one] : Enum.GetValues<UcobStrat>();

    // What a caster without a model of its own can show. The other actions look their effect up under the caster's
    // skeleton ("mon_sp/[SKL_ID]/..." in the sheet) and show nothing from an invisible one.
    private static readonly uint[] HelperActions =
    [
        ActionId.TwisterHit, ActionId.HeavensfallHit, ActionId.ThermalBurst, ActionId.ChainLightningHit, ActionId.SeventhUmbralEra,
        ActionId.CalamitousFlame, ActionId.CalamitousBlaze, ActionId.TempestWingHit, ActionId.EarthShakerHit, ActionId.MegaflareSpread,
        ActionId.MegaflarePuddle, ActionId.MegaflareStack, ActionId.MegaflareTower, ActionId.MegaflareTowerFail, ActionId.ExaflareFirst,
        ActionId.ExaflareRest,
    ];

    // These end on a "hide" timeline: their caster stays out of sight until it plays one that brings it back.
    private static readonly uint[] HidingActions = [ActionId.TwistingDive, ActionId.MeteorStream, ActionId.LunarDive, ActionId.MegaflareDive];

    internal sealed record Played(SimWorld World, string[] Deaths, IReadOnlyList<(float Time, uint Icon)> Marks)
    {
        public int Count(uint action) => World.Casts.Count(c => c.ActionId == action);
        public List<Vector2> Hell => World.EventObjects.Where(o => o.EObjId == UcobConstants.EObjId.LiquidHell).Select(o => Flat(o.Position)).ToList();
    }

    // Runs the shipped scenario from start to end. Given a name, nobody may die or leave the arena.
    internal static Played Play(IScenario scenario, float end, float fps, int? ai, string? name = null, params (float At, Action<SimWorld> Look)[] looks)
    {
        // Every failure names its seed; UCOB_SEED rolls that fight again.
        var seed = ulong.TryParse(Environment.GetEnvironmentVariable("UCOB_SEED"), out var given) ? given : (ulong)Random.Shared.Next();
        // UCOB_TRACE prints the runs whose name it is part of: everyone's spot and statuses twice a second, who holds a line, where the bosses are, and whatever appears.
        var traced = name != null && Environment.GetEnvironmentVariable("UCOB_TRACE") is { } part && name.Contains(part);
        if (name != null) name += $" (seed {seed})";
        if (traced) Console.WriteLine($"== {name}");
        SimRandom.Reseed(seed, 0);
        // Nobody at the keyboard to press a tank's buttons.
        var world = new SimWorld { ArenaRadius = ArenaRadius, Party = new SimParty { PlayerRole = PartyRole.MeleeDpsA } };
        foreach (var member in world.Party.ActiveMembers()) member.SimulateMovement = true;
        scenario.Run(world, ai);
        foreach (var (at, look) in looks) world.Events.Add(at, () => look(world));
        var dt = 1f / fps;
        var seen = 0;
        var hidden = new Dictionary<SimEnemy, int>();
        var shown = 0;
        var marks = new List<(float, uint)>();
        while (world.Elapsed < end)
        {
            world.Tick(dt);
            scenario.Tick(dt, world.Elapsed);
            foreach (var cast in world.Casts.Skip(seen))
            {
                Check(cast.Caster.BNpcBaseId != BNpcBaseId.Helper || HelperActions.Contains(cast.ActionId),
                    $"{name}: {cast.ActionId} at {cast.Time:F2} shows nothing from an invisible helper.");
                Check(!Hidden(cast.Caster), $"{name}: {cast.Caster.BNpcBaseId:X} casts {cast.ActionId} at {cast.Time:F2} while out of sight.");
                Check(cast.CastSeconds == 0f || MathF.Abs(cast.FireDelay - 0.3f) < 0.01f, $"{name}: the bar of {cast.ActionId} at {cast.Time:F2} is full {cast.FireDelay}s before it takes effect, not 0.3s.");
                if (HidingActions.Contains(cast.ActionId) && cast.Caster.Visible) hidden[cast.Caster] = cast.Caster.Timelines.Count;
            }
            seen = world.Casts.Count;
            foreach (var member in Roles.Select(r => world.Party.Get(r)!))
            {
                marks.AddRange(member.Lockons.Select(icon => (world.Elapsed, icon)));
                member.Lockons.Clear();
            }
            foreach (var enemy in hidden.Keys)
                Check(!enemy.Targetable || enemy.Despawned || !Hidden(enemy), $"{name}: {enemy.BNpcBaseId:X} is back at {world.Elapsed:F2} but out of sight.");
            if (traced && (int)(world.Elapsed * 2) != (int)((world.Elapsed - dt) * 2))
                Console.WriteLine($"{world.Elapsed:F1} " + string.Join(" ", Roles.Select(r => world.Party.Get(r)!).Select(m => $"{m.Position.X:F1},{m.Position.Z:F1}[{string.Join(",", m.Statuses)}]"))
                    + string.Concat(world.Enemies.Where(e => e.Targetable && !e.Despawned).Select(e => $" {e.BNpcBaseId:X}@{e.Position.X:F1},{e.Position.Z:F1}"))
                    + string.Concat(world.Tethers.Where(t => t.IsActive).Select(t => $" >{Roles.FirstOrDefault(r => world.Party.Get(r) == (t.A ?? t.B))}")));
            for (; traced && shown < world.EventObjects.Count; shown++)
                Console.WriteLine($"{world.Elapsed:F1} {world.EventObjects[shown].EObjId:X} at {Flat(world.EventObjects[shown].Position):F1}");
            if (name == null) continue;
            foreach (var role in Roles)
            {
                var member = world.Party.Get(role)!;
                Check(member.IsAlive(), $"{name}: {role} died at {world.Elapsed:F2}: {member.DeathCause} at {Flat(member.Position)}");
                Check(Flat(member.Position).Length() < ArenaRadius - 0.4f, $"{name}: {role} left the arena at {world.Elapsed:F2}.");
            }
        }
        SimRandom.Disable();
        Check(world.UnseenCasts.Count == 0, $"{name}: cast before the caster's model was there: {string.Join(", ", world.UnseenCasts.Take(5))}");
        return new Played(world, Roles.Select(r => world.Party.Get(r)!.DeathCause).OfType<string>().ToArray(), marks);

        bool Hidden(SimEnemy enemy) => hidden.TryGetValue(enemy, out var played) && enemy.Timelines.Count == played;
    }

    // Against the group's own logs: when each of these casts starts or icon shows, medians over two nights in the phase's own
    // seconds. A list of ids counts as one, and nothing is asked past the last the logs have.
    internal static void CheckTimeline(IScenario scenario, float from, float end, string name, params (uint[] Ids, float[] Log)[] lines)
    {
        name = $"{name} timeline";
        var run = Play(scenario, end, 60f, (int)Strats[0], name);
        var moments = run.World.Casts.Select(c => (c.Time, Id: c.ActionId)).Concat(run.Marks.Select(m => (m.Time, Id: m.Icon))).ToList();
        foreach (var (ids, log) in lines)
        {
            var sim = moments.Where(m => ids.Contains(m.Id)).Select(m => m.Time + from).Distinct().Order().TakeWhile(at => at < log[^1] + 0.5f).ToList();
            Check(sim.Count == log.Length && sim.Zip(log).All(pair => MathF.Abs(pair.First - pair.Second) < 0.1f),
                $"{name}: {string.Join("/", ids)} at {string.Join(" ", sim.Select(at => at.ToString("F2")))}, in the logs at {string.Join(" ", log.Select(at => at.ToString("F2")))}.");
        }
    }

    // As in the group's own logs: a set shows at somebody's feet, after the bar has filled, and stands for another 7s.
    internal static void CheckTwisterTimes(IScenario scenario, float end, UcobStrat strat, string name, uint action, float shows)
    {
        name = $"{strat} {name}";
        var sets = new List<(float Shown, float Last, float Apart)>();
        var standing = 0;
        var run = Play(scenario, end, 60f, (int)strat, $"{name} twisters",
            Enumerable.Range(0, (int)(end * 20f)).Select(i => (i / 20f, (Action<SimWorld>)Look)).ToArray());
        var casts = run.World.Casts.Where(c => c.ActionId == action).ToList();
        Check(casts.Count > 0 && sets.Count == casts.Count, $"{name}: {casts.Count} casts leave {sets.Count} sets of twisters.");
        foreach (var (cast, set) in casts.Zip(sets))
        {
            var shown = set.Shown - cast.Time;
            Check(MathF.Abs(shown - shows) < 0.12f, $"{name}: the twisters show {shown:F2}s into the cast at {cast.Time:F1}, not {shows}.");
            Check(shown > cast.CastSeconds, $"{name}: the twisters show {shown:F2}s into a bar of {cast.CastSeconds}s.");
            Check(set.Apart < 0.5f, $"{name}: a twister shows {set.Apart:F1}y from the nearest player.");
            Check(MathF.Abs(set.Last - set.Shown - 7f) < 0.25f, $"{name}: the twisters stand for {set.Last - set.Shown:F2}s.");
        }

        void Look(SimWorld world)
        {
            var up = world.EventObjects.Where(o => o.EObjId == EObjId.Twister && !o.Despawned).Select(o => Flat(o.Position)).ToList();
            if (up.Count > 0 && standing == 0)
                sets.Add((world.Elapsed, 0f, up.Max(at => Roles.Min(role => Vector2.Distance(at, Flat(world.Party.Get(role)!.Position))))));
            if (up.Count > 0) sets[^1] = sets[^1] with { Last = world.Elapsed };
            standing = up.Count;
        }
    }

    internal static Vector2 Flat(Vector3 v) => new(v.X, v.Z);

    internal static Vector2?[] Positions(params (int Role, Vector2 At)[] alive)
    {
        var positions = new Vector2?[8];
        foreach (var (role, at) in alive) positions[role] = at;
        return positions;
    }

    internal static void Check(bool value, string message)
    {
        if (!value) throw new Exception(message);
    }
}
