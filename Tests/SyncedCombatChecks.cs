using AnoMech.Core.Combat;

// Every job in a duty synced to 70, played by mashing whatever is usable for five minutes.
internal static class SyncedCombatChecks
{
    public static void Run()
    {
        var wrong = new List<string>();
        foreach (var entry in JobCombatRegistry.Entries)
            try { Mash(entry.ClassJob); }
            catch (InvalidOperationException ex) { wrong.Add(ex.Message); }
        Check(wrong.Count == 0, string.Join(Environment.NewLine, wrong));
        Tanks();
        Midare();
        Buttons();
        Contracts();
        Check(JobCombatRegistry.Find(21, 80) == null, "Only 70 and 90 are supported.");
        Check(JobCombatRegistry.Find(21, 90)!.CreateRules(2.5) is WarriorCombat, "Level 90 must keep its own rules.");
        Console.WriteLine("PASS: all jobs synced to 70 name only actions they have there, never run out of buttons, and keep their role actions.");
    }

    private static bool Late(uint id)
        => SyncedCombat.Earlier.ContainsKey(id) || SyncedCombat.Later.Contains(id);

    private static void Mash(byte job)
    {
        var entry = JobCombatRegistry.Find(job, 70) ?? throw new InvalidOperationException($"Job {job} has no level 70 rules.");
        Check(entry.Level == 70 && !Late(entry.GcdProbeAction), $"Job {job} reads its GCD off an action it lacks at 70.");
        var model = entry.CreateRules(2.5);
        Check(model.Actions.Contains(entry.GcdProbeAction), $"Job {job} does not list its GCD probe.");
        var random = new Random(job);
        var used = new HashSet<uint>();
        double idle = 0;
        void Named(uint id, string where) => Check(!Late(id), $"Job {job} {where} names {id}, learned after 70.");
        for (double time = 0; time < 300; time += 0.1)
        {
            model.Advance(0.1);
            if (random.Next(30) == 0) model.AutoAttackHit();
            idle += 0.1;
            foreach (var id in model.Actions)
            {
                Named(id, "list");
                Named(model.Adjust(id), $"button {id}");
                Check(model.Supports(id), $"Job {job} lists {id} but turns it into {model.Adjust(id)}, which it does not.");
                model.GetBindingCooldown(id);
            }
            Named(model.ComboAction, "combo");
            foreach (var status in model.Statuses())
                Check(model.StatusIds.Contains(status.Id), $"Job {job} shows status {status.Id} it does not list.");
            if (model.CastingAction != 0)
            {
                idle = 0;
                Named(model.CastingAction, "cast");
                if (random.Next(20) != 0) continue;
                Check(model.CompleteCast(true, true, true, out var landed), $"Job {job} could not finish {model.CastingAction}.");
                if (landed is { } l) Named(l.ActionId, "finished cast");
                continue;
            }
            var ready = model.Actions.Where(id => model.CanUse(id, true, true, true)).ToList();
            if (ready.Any(id => model.GetBindingCooldown(id).Group == 58)) idle = 0;
            Check(idle < 10, $"Job {job} had no weaponskill or spell to press for 10 s: {model.DebugState}");
            if (ready.Count == 0) continue;
            // Mostly follow the glowing buttons, so combos and what they unlock come up too.
            var glowing = random.Next(5) == 0 ? [] : ready.Where(model.IsHighlighted).ToList();
            if (glowing.Count > 0) ready = glowing;
            var pick = ready[random.Next(ready.Count)];
            used.Add(model.Adjust(pick));
            if (model.CastTime(model.Adjust(pick)) > 0) Check(model.BeginCast(pick, true, true, true), $"Job {job} could not begin {pick}.");
            else if (model.TryUse(pick, true, true, true) is { } hit) Named(hit.ActionId, $"hit of {pick}");
            model.TakeMove();
        }
        var never = model.Actions.Where(id => !used.Contains(id)).ToList();
        Console.WriteLine($"  job {job}: {used.Count} of {model.Actions.Count} used; never: {string.Join(' ', never)}");
    }

    private static void Tanks()
    {
        foreach (var job in new byte[] { 19, 21, 32, 37 })
        {
            var tank = JobCombatRegistry.Find(job, 70)!.CreateRules(2.5);
            tank.TryUse(7548, false, false, true);
            Check(tank.Statuses().Any(s => s.Id == 1209), $"Tank {job} must have Arm's Length at 70.");
        }
        var warrior = JobCombatRegistry.Find(21, 70)!.CreateRules(2.5);
        warrior.TryUse(25751, false, false, true);
        Check(warrior.Adjust(25751) == 3551 && warrior.Statuses().Any(s => s is { Id: 735, Remaining: 6 }),
            "Bloodwhetting on a hotbar must be Raw Intuition for 6 s.");
        Check(!warrior.Supports(16464), "Nascent Flash is not learned yet.");
    }

    private static void Midare()
    {
        var samurai = JobCombatRegistry.Find(34, 70)!.CreateRules(2.5);
        foreach (var id in new uint[] { 7477, 7478, 7481, 7477, 7479, 7482, 7477, 7480 })
        {
            Check(samurai.TryUse(id, true, true, true) != null, $"Samurai must land {id} at 70.");
            samurai.Advance(2.5);
        }
        Check(samurai.Adjust(7867) == 7487 && samurai.BeginCast(7867, true, true, true) && samurai.CastingAction == 7487,
            "Three Sen must open Midare Setsugekka.");
    }

    // What a button turns into has to be the level-70 action too, and nothing at all when that comes later.
    private static void Buttons()
    {
        var monk = JobCombatRegistry.Find(20, 70)!.CreateRules(2.5);
        monk.TryUse(36940, false, false, false);
        monk.Advance(1);
        Check(!monk.CanUse(36941, true, true, false) && monk.Adjust(36940) == 36942, "Five chakra before the pull must wait for combat.");
        monk.CanUse(65, false, false, true);
        Check(monk.Adjust(36941) == 25763, "At 70 the area chakra button must turn into Howling Fist.");
        Check(monk.TryUse(36940, true, true, true) is { ActionId: 3547 } && monk.Adjust(36940) == 36942,
            "At 70 the chakra button must land The Forbidden Chakra, then be Meditation again.");
        monk.TryUse(7394, false, false, true);
        Check(monk.Adjust(7394) == 7394, "Earth's Reply is not learned at 70.");
        var dragoon = JobCombatRegistry.Find(22, 70)!.CreateRules(2.5);
        foreach (var (first, then) in new (uint, uint)[] { (92, 7399), (3555, 7400) })
        {
            Check(dragoon.TryUse(first, true, true, true) is { } a && a.ActionId == first, $"Dragoon must land {first} at 70.");
            dragoon.Advance(1);
            Check(dragoon.TryUse(first, true, true, true) is { } b && b.ActionId == then && dragoon.Adjust(first) == first, $"{first} must turn into {then}, once.");
            dragoon.Advance(1);
        }
    }

    private static void Contracts()
    {
        Check(JobCombatRegistry.Find(21, 70)!.CreateRules(2.5).GetBindingCooldown(7386).Charges == 2, "Onslaught has two charges at 70.");
        Check(JobCombatRegistry.Find(23, 70)!.CreateRules(2.5).GetBindingCooldown(7405).Recast == 120, "Troubadour takes 120 s at 70.");
        Check(JobCombatRegistry.Find(34, 70)!.CreateRules(2.5).CastTime(7487) == 1.8, "Iaijutsu takes 1.8 s at 70.");
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}
