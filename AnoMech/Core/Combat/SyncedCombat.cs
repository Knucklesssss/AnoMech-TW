using System;
using System.Collections.Generic;
using System.Linq;

namespace AnoMech.Core.Combat;

// A level-90 rule set played in a duty synced to 70: what was learned later is gone, what replaced an earlier action
// gives that action back, and recasts, charges and status icons are the earlier ones. Outside it only level-70 actions
// are ever named; inside, the level-90 rules keep running on theirs.
// ponytail: traits that only change numbers inside the rules stay at 90 (gauge gains, Foul's instant cast, a proc nobody
// can spend). Exact level-70 rotations would need a level check at each grant in the 21 job files.
public sealed class SyncedCombat : IJobCombat
{
    public const byte Level = 70;

    // Learned after 70 -> what the same button is at 70.
    public static readonly IReadOnlyDictionary<uint, uint> Earlier = new Dictionary<uint, uint>
    {
        [25747] = 29, [25746] = 3542, // Paladin
        [16465] = 3549, [16463] = 3550, [25751] = 3551, // Warrior
        [16470] = 16467, [16469] = 16466, // Dark Knight
        [16165] = 16144, [25758] = 16161, // Gunbreaker
        [25859] = 7431, [16532] = 132, [25860] = 139, // White Mage
        [25865] = 7435, [16540] = 17865, [25866] = 16539, // Scholar
        [25871] = 7442, [16554] = 3608, [25872] = 3615, // Astrologian
        [24312] = 24283, [24313] = 24289, [24314] = 24293, [24315] = 24297, [24316] = 24304, // Sage
        [16495] = 97, [25783] = 106, [16494] = 36974, // Bard
        [25786] = 2870, [16500] = 2872, [16501] = 2864, [16502] = 7415, // Machinist
        [25794] = 147, [25795] = 25793, // Black Mage
        // Summoner: Bahamut comes every time, so a Phoenix trance reads as his.
        [25831] = 7427, [16516] = 7429, [25830] = 3582, [16514] = 25820, [16515] = 25821, [25826] = 16511,
        [25838] = 25805, [25839] = 25806, [25840] = 25807, [25823] = 25817, [25824] = 25818, [25825] = 25819,
        [25832] = 25814, [25833] = 25815, [25834] = 25816,
        [37004] = 7524, [25855] = 7505, [25856] = 7507, // Red Mage
        [25767] = 62, [16474] = 25763, [36943] = 36941, [25768] = 25882, [25769] = 3543, // Monk
        [25771] = 84, [25772] = 88, [16478] = 92, [16479] = 75, [25770] = 86, // Dragoon
        [16491] = 2266, [16492] = 2268, // Ninja
        [25780] = 7483, [36962] = 7498, // Samurai
    };

    // Learned after 70, with nothing in its place.
    public static readonly IReadOnlySet<uint> Later = new HashSet<uint>
    {
        16458, 16459, 25748, 25749, 25750, 16460, 36918, 36919, // Paladin
        25753, 25752, 16464, // Warrior
        25757, 25755, 16472, 25754, // Dark Knight
        25759, 16163, 25760, 16164, // Gunbreaker
        16534, 16535, 16536, 25861, 25862, 28509, // White Mage
        16542, 16543, 16545, 16546, 25867, 25868, // Scholar
        16556, 16557, 16558, 16559, 25873, 25874, 25875, // Astrologian
        24309, 24310, 24311, 24317, 24318, 37032, // Sage
        16496, 25784, 25785, // Bard
        16499, 25788, // Machinist
        16005, 16013, 16014, 25789, 25790, 25791, 25792, // Dancer
        16505, 16507, 25796, 25797, // Black Mage
        25835, 25885, 25836, 25837, // Summoner
        16529, 16528, 25857, 16530, 25858, // Red Mage
        34662, 34663, 34686, 34679, 34680, // Pictomancer
        16476, 25766, // Monk
        16477, 16480, 25773, // Dragoon
        25774, 25777, 25778, 16489, 16493, // Ninja
        16483, 16485, 16486, 25782, 25781, 16481, 16487, // Samurai
        24385, 24387, 24388, 24395, 24396, 24397, 24398, 24393, 24394, 24399, 24400, 24403, 24405, // Reaper
        34626, 34627, 34628, 34629, 34630, 34633, 35921, 34636, 34638, 35922, 34637, 34639, 34647, // Viper
    };

    // Before the trait that shortened the recast or added a charge.
    private static readonly Dictionary<uint, (double Recast, int Charges)> Contracts = new()
    {
        [7386] = (30, 2), [16151] = (60, 1), [7432] = (30, 1), [3585] = (120, 1), [3614] = (40, 1), [24300] = (120, 1),
        [110] = (15, 2), [117] = (15, 2), [7405] = (120, 1), [2874] = (30, 2), [2890] = (30, 2), [2876] = (55, 1),
        [16889] = (120, 1), [16010] = (30, 2), [16012] = (120, 1), [158] = (120, 1), [25799] = (60, 1), [7518] = (55, 1),
        [7519] = (45, 1), [7521] = (120, 1), [35348] = (60, 1), [34674] = (60, 1), [25762] = (30, 2), [83] = (40, 1),
        [36951] = (60, 1), [2262] = (60, 1), [7499] = (55, 1), [24380] = (30, 1), [24381] = (30, 1), [34646] = (30, 2),
    };

    private static readonly Dictionary<uint, double> CastTimes = new() { [7489] = 1.8, [7488] = 1.8, [7487] = 1.8 };

    // Status of the later action -> the earlier one's, and by how many seconds that is shorter.
    private static readonly Dictionary<ushort, (ushort Id, double Shorter)> EarlierStatuses = new()
    {
        [2674] = (1856, 4), [2678] = (735, 2), [2683] = (1840, 1), [3853] = (1232, 0),
    };

    private static readonly HashSet<ushort> LaterStatuses =
    [
        3019, 1902, 3827, 3828, 2675, 2676, // Paladin
        1897, 2624, 2679, 2680, 2681, 1857, // Warrior
        2682, 2686, 2684, 2685, // Dark Knight, Gunbreaker
        1872, 2708, 2709, 1896, 2710, 2711, 2712, 1889, 1892, 2717, 2718, 3003, 2622, // healers
        2692, 2722, 1827, 2697, 2698, 2699, 2700, 3017, 3018, 2696, 1847, // Bard, Dancer
        2724, 2725, 2853, 4403, 2707, 3687, // casters
        2687, 2514, 1863, 2689, 2690, 2723, 1954, 2959, 3852, 4216, // Monk, Dragoon, Ninja, Samurai
        2595, 2592, 2593, 2594, 3905, 2590, 2591, 3670, 3671, // Reaper, Viper
    ];

    private readonly Dictionary<uint, uint> replacedBy;

    // The native gauges read their job's own rules.
    public JobCombatBase Rules { get; }
    public IReadOnlyList<uint> Actions { get; }
    public IReadOnlyList<ushort> StatusIds { get; }

    public SyncedCombat(JobCombatBase rules)
    {
        Rules = rules;
        rules.Unlearned = Later;
        replacedBy = Earlier.Where(e => rules.Actions.Contains(e.Key) && !rules.Actions.Contains(e.Value)).ToDictionary(e => e.Value, e => e.Key);
        Actions = rules.Actions.Where(id => !Later.Contains(id)).Select(Before).Distinct().ToList();
        StatusIds = rules.StatusIds.Where(id => !LaterStatuses.Contains(id)).Select(id => EarlierStatus(id).Id).Distinct().ToList();
        foreach (var (id, (recast, charges)) in Contracts)
            if (rules.Actions.Contains(id)) rules.UseContract(id, recast, charges);
    }

    private static uint Before(uint id) => Earlier.GetValueOrDefault(id, id);
    private static (ushort Id, double Shorter) EarlierStatus(ushort id) => EarlierStatuses.GetValueOrDefault(id, (id, 0));

    // As the rules name it, before and after what is ready right now changes it.
    private uint Listed(uint id) => replacedBy.GetValueOrDefault(id, id);
    private uint Resolve(uint id) => Rules.Current(Listed(id));

    public uint Adjust(uint actionId) => Before(Resolve(actionId));
    public bool Supports(uint actionId) => Actions.Contains(Adjust(actionId));

    public CombatTiming Timing => Rules.Timing;
    public uint ComboAction => Before(Rules.ComboAction);
    public double ComboRemaining => Rules.ComboRemaining;
    public int Mp => Rules.Mp;
    public uint CastingAction => Before(Rules.CastingAction);
    public string DebugState => $"synced={Level} {Rules.DebugState}";
    public bool IsHighlighted(uint actionId) => Rules.IsHighlighted(Listed(actionId));
    public bool IsSelfAction(uint actionId) => Rules.IsSelfAction(Resolve(actionId));
    public bool IsGapCloser(uint actionId) => Rules.IsGapCloser(Resolve(actionId));
    public (int Group, double Recast, int Charges) GetBindingCooldown(uint actionId) => Rules.GetBindingCooldown(Listed(actionId));
    public (int Group, double Recast, int Charges) GetCooldown(uint actionId) => Rules.GetCooldown(Listed(actionId));
    public void OverrideRecast(uint actionId, double seconds) => Rules.OverrideRecast(Listed(actionId), seconds);

    public bool CanUse(uint actionId, bool hasTarget, bool inRange, bool inCombat, bool alive = true, bool bound = false, bool checkTiming = true)
        => Supports(actionId) && Rules.CanUse(Listed(actionId), hasTarget, inRange, inCombat, alive, bound, checkTiming);

    public JobHit? TryUse(uint actionId, bool hasTarget, bool inRange, bool inCombat, bool alive = true, bool bound = false)
        => CanUse(actionId, hasTarget, inRange, inCombat, alive, bound)
           && Rules.TryUse(Listed(actionId), hasTarget, inRange, inCombat, alive, bound) is { } hit ? hit with { ActionId = Before(hit.ActionId) } : null;

    public double CastTime(uint actionId)
    {
        var resolved = Resolve(actionId);
        return CastTimes.GetValueOrDefault(resolved, Rules.CastTime(resolved));
    }

    public bool BeginCast(uint actionId, bool hasTarget, bool inRange, bool inCombat, bool alive = true, bool bound = false)
        => CanUse(actionId, hasTarget, inRange, inCombat, alive, bound)
           && Rules.BeginCast(Listed(actionId), hasTarget, inRange, inCombat, alive, bound);

    public bool CompleteCast(bool hasTarget, bool inRange, bool alive, out JobHit? hit)
    {
        var done = Rules.CompleteCast(hasTarget, inRange, alive, out hit);
        if (hit is { } landed) hit = landed with { ActionId = Before(landed.ActionId) };
        return done;
    }

    public IEnumerable<JobStatus> Statuses()
        => Rules.Statuses().Where(s => !LaterStatuses.Contains(s.Id))
            .Select(s => EarlierStatus(s.Id) is var (id, shorter) ? s with { Id = id, Remaining = Math.Max(0, s.Remaining - shorter) } : s)
            .GroupBy(s => s.Id).Select(same => same.MaxBy(s => s.Remaining));

    public JobMove? TakeMove() => Rules.TakeMove();
    public void Seed(Func<ushort, bool> hasStatus) => Rules.Seed(hasStatus);
    public void CancelCast() => Rules.CancelCast();
    public bool SurviveLethal() => Rules.SurviveLethal();
    public void AutoAttackHit() => Rules.AutoAttackHit();
    public void Advance(double seconds) => Rules.Advance(seconds);
    public void Reset() => Rules.Reset();
}
