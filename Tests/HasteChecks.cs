using AnoMech.Core.Combat;

// Expected seconds are worked out by hand from the TC client's own formula (GetAdjustedRecastTime and GetAdjustedCastTime,
// disassembled 2026-12-29): whole milliseconds rounded down, a recast never under 1.5 s, weaponskills and spells only.
internal static class HasteChecks
{
    private const double None = 0;
    private static readonly List<string> wrong = [];

    public static void Run()
    {
        Permanent();
        Samurai();
        Viper();
        WhiteMage();
        BlackMage();
        Bard();
        Pictomancer();
        if (wrong.Count > 0) throw new InvalidOperationException(string.Join(Environment.NewLine, wrong));
        Console.WriteLine("PASS: haste shortens GCDs and casts from the next action on, by the client's amounts at 70 and 90.");
    }

    // Traits, so there from the first button on. Meditation, mudras and ninjutsu are abilities on the GCD: haste passes them by.
    private static void Permanent()
    {
        foreach (var (level, gcd) in new (byte, double)[] { (70, 2.125), (90, 2.0) })
        {
            var monk = Job(20, level);
            Gcd(monk, 53, gcd);
            Gcd(monk, 36942, 1);
        }
        Gcd(Job(20, 90), 16476, 4);
        Gcd(Job(20, 90, 2.4), 36942, 1); // nor does skill speed touch it

        foreach (var level in new byte[] { 70, 90 })
        {
            var ninja = Job(30, level);
            Gcd(ninja, 2240, 2.125);
            Gcd(ninja, 2259, 0.5, wait: 1);
            Gcd(ninja, 2260, 1.5);
        }
        // 2.36 x 85% is 2.006 to the millisecond, and a hair less in doubles
        Gcd(Job(30, 90, 2.36), 2240, 2.006);
    }

    private static void Samurai()
    {
        foreach (var (level, gcd, cast, plainCast) in new[] { ((byte)70, 2.25, 1.62, 1.8), ((byte)90, 2.175, 1.3, 1.3) })
        {
            var samurai = Job(34, level);
            Gcd(samurai, 7477, 2.5);
            Gcd(samurai, 7480, 2.5);
            Same(CastSeconds(samurai, 7867), plainCast, $"Iaijutsu cast without Fuka at {level}");
            Gcd(samurai, 7477, 2.5);
            Gcd(samurai, 7479, 2.5); // pays for itself before it grants Fuka
            Gcd(samurai, 7477, gcd);
            // From 74 on the client gives iaijutsu a flat 1.3 s.
            Same(CastSeconds(samurai, 7867), cast, $"Iaijutsu cast under Fuka at {level}");
            Cast(samurai, 7867, gcd);
            Same(samurai.GetCooldown(7499).Recast, 55, "Meikyo Shisui under Fuka");
            samurai.Advance(40);
            Gcd(samurai, 7477, 2.5);
        }
        Same(Job(34, 90).CastTime(25781), 1.3, "Ogi Namikiri cast");

        var geared = Job(34, 70, 2.48);
        Gcd(geared, 7477, 2.48);
        Gcd(geared, 7479, 2.48);
        Gcd(geared, 7477, 2.232);
    }

    private static void Viper()
    {
        foreach (var level in new byte[] { 70, 90 })
        {
            var viper = Job(41, level);
            Gcd(viper, 34620, 3);
            Gcd(viper, 34621, 3);
            Gcd(viper, 34622, 3); // grants Swiftscaled
            Gcd(viper, 34606, 2.125);
            viper.Advance(40);
            Gcd(viper, 34606, 2.5);
            Gcd(viper, 34607, 2.5); // the fang that grants Swiftscaled
            Gcd(viper, 34620, 2.55);
            Gcd(viper, 34621, 2.55);
            Same(viper.GetCooldown(34620).Recast, 40, "Vicewinder's own recast under Swiftscaled");
        }

        var reawakened = Job(41, 90);
        Gcd(reawakened, 34606, 2.5);
        Gcd(reawakened, 34607, 2.5);
        Gcd(reawakened, 34647, None);
        Gcd(reawakened, 34626, 1.87);
        Gcd(reawakened, 34606, 1.7);

        // 2 x 2.0/2.5 x 85% = 1.36, under the client's floor
        var fast = Job(41, 90, 2);
        Gcd(fast, 34606, 2);
        Gcd(fast, 34607, 2);
        Gcd(fast, 34647, None);
        fast.TryUse(34626, true, true, true);
        fast.Advance(3);
        Gcd(fast, 34606, 1.5);

        // 2.497 x 85% = 2.12245
        var geared = Job(41, 70, 2.497);
        Gcd(geared, 34606, 2.497);
        Gcd(geared, 34607, 2.497);
        Gcd(geared, 34606, 2.122);
    }

    private static void WhiteMage()
    {
        foreach (var level in new byte[] { 70, 90 })
        {
            var white = Job(24, level);
            Gcd(white, 121, 2.5);
            Gcd(white, 136, None);
            Gcd(white, 121, 2);
            Same(CastSeconds(white, 119), 1.2, $"Stone cast under Presence of Mind at {level}");
            Cast(white, 119, 2);
            white.Advance(15);
            Gcd(white, 121, 2.5);
            Same(CastSeconds(white, 119), 1.5, $"Stone cast after Presence of Mind at {level}");
        }
    }

    // Only inside the circle, where 738 is up as well; the session says where the player stands.
    private static void BlackMage()
    {
        foreach (var level in new byte[] { 70, 90 })
        {
            var black = Job(25, level);
            Gcd(black, 156, 2.5);
            black.AtReturnPoint = true;
            Gcd(black, 3573, None, wait: 1);
            Circle(black, true);
            Same(CastSeconds(black, 142), 1.7, $"Blizzard cast in Ley Lines at {level}");
            Gcd(black, 156, 2.125);
            black.AtReturnPoint = false;
            black.Advance(0.1);
            Circle(black, false);
            Gcd(black, 156, 2.5);
            black.AtReturnPoint = true;
            Gcd(black, 156, 2.5, wait: 0.1); // the roll in progress stays as it began
            Circle(black, true);
            black.Advance(20);
            Circle(black, false);
            Gcd(black, 156, 2.5);
            Gcd(black, 3573, None, wait: 1);
            black.Reset();
            Circle(black, false);
        }

        static void Circle(IJobCombat black, bool up)
        {
            if (black.HasActiveStatus(738) != up) wrong.Add($"The circle's status must be {(up ? "up" : "gone")}. {black.DebugState}");
        }
    }

    // Repertoire comes every 3 s here; 97 procs nothing on this roll.
    private static void Bard()
    {
        foreach (var level in new byte[] { 70, 90 })
        {
            var bard = Job(23, level);
            Rules(bard).Roll = () => 0.5;
            Gcd(bard, 116, None, wait: 3);
            foreach (var gcd in new[] { 2.4, 2.3, 2.2, 2.1, 2.1 }) Gcd(bard, 97, gcd, wait: 3);
            Gcd(bard, 114, None, wait: 1);
            // Trait 286 (level 78): four stacks leave 12% for 10 s after a change of song.
            Gcd(bard, 97, level >= 78 ? 2.2 : 2.5, wait: 9);
            Gcd(bard, 97, 2.5);
        }

        // Played to its end, Paeon leaves the same behind for the next song.
        var ended = Job(23, 90);
        Rules(ended).Roll = () => 0.5;
        Gcd(ended, 116, None, wait: 45);
        Gcd(ended, 97, 2.5);
        Gcd(ended, 3559, None, wait: 1);
        Gcd(ended, 97, 2.2);

        foreach (var (stacks, gcd) in new[] { (0, 2.5), (1, 2.475), (2, 2.45), (3, 2.4), (4, 2.2) })
        {
            var left = Job(23, 90);
            Rules(left).Roll = () => 0.5;
            Gcd(left, 116, None, wait: 1 + 3 * stacks);
            Gcd(left, 114, None, wait: 1);
            if (left.HasActiveStatus(1932) != stacks > 0) wrong.Add($"Army's Muse after {stacks} stacks is wrong.");
            Gcd(left, 97, gcd);
        }
    }

    // Trait 546 (level 82): Starry Muse's five stacks, each spent by one hue, Holy in White or Comet in Black.
    private static void Pictomancer()
    {
        foreach (var (level, hue, hueCast, cyan) in new[] { ((byte)70, 2.5, 1.5, 3.3), ((byte)90, 1.875, 1.125, 2.475) })
        {
            var pictomancer = Job(42, level);
            Cast(pictomancer, 34690, 4);
            Cast(pictomancer, 34691, 4);
            Gcd(pictomancer, 35349, None);
            Gcd(pictomancer, 35348, None);
            if (pictomancer.HasActiveStatus(3688) != level >= 82) wrong.Add($"Hyperphantasia at {level} is wrong.");
            Same(CastSeconds(pictomancer, 34650), hueCast, $"Fire in Red under Starry Muse at {level}");
            Cast(pictomancer, 34650, hue);
            Gcd(pictomancer, 34678, 2.5); // the hammers are not hastened
            Gcd(pictomancer, 34683, None, wait: 1);
            Cast(pictomancer, 34650, cyan);
        }
    }

    private static IJobCombat Job(byte job, byte level, double gcd = 2.5) => JobCombatRegistry.Find(job, level)!.CreateRules(gcd);
    private static JobCombatBase Rules(IJobCombat job) => job is SyncedCombat synced ? synced.Rules : (JobCombatBase)job;

    // As the session asks: for what the button is right now.
    private static double CastSeconds(IJobCombat job, uint id) => job.CastTime(job.Adjust(id));

    // Presses an instant and checks the GCD it starts; the next one is pressed 3 s later unless told otherwise.
    private static void Gcd(IJobCombat job, uint id, double seconds, double wait = 3)
    {
        if (!job.CanUse(id, true, true, true)) wrong.Add($"{id} must be usable. {job.DebugState}");
        job.TryUse(id, true, true, true);
        Same(job.Timing.Remaining(58), seconds, $"GCD of {id} [{job.DebugState}]");
        job.Advance(wait);
    }

    private static void Cast(IJobCombat job, uint id, double seconds)
    {
        if (!job.BeginCast(id, true, true, true)) wrong.Add($"{id} must begin casting. {job.DebugState}");
        Same(job.Timing.Remaining(58), seconds, $"GCD of cast {id} [{job.DebugState}]");
        job.Advance(4);
        if (!job.CompleteCast(true, true, true, out _)) wrong.Add($"{id} must complete its cast. {job.DebugState}");
    }

    private static void Same(double actual, double expected, string what)
    {
        if (Math.Abs(actual - expected) > 1e-9) wrong.Add($"{what}: expected {expected} s, got {actual} s.");
    }
}
