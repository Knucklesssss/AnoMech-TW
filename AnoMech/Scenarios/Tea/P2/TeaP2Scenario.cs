using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.Tea.TeaConstants;
using Rules = AnoMech.Scenarios.Tea.P2.TeaP2Rules;

namespace AnoMech.Scenarios.Tea.P2;

public sealed class TeaP2Scenario : IScenario
{
    public string Name => "Opening";
    public IPhase Phase => TeaZone.P2;
    public IReadOnlyList<IScenarioAi> AiStrats => [new TeaP2SepAi()];
    public void DrawSettings() => settingsWindow.Draw();

    private static readonly NisiColor[] Colors = Enum.GetValues<NisiColor>();

    private readonly TeaP2SettingsWindow settingsWindow = new();

    private SimWorld world = null!;
    private SimParty party = null!;
    private TeaP2State state = null!;
    private SimEnemy? bruteJustice;
    private SimEnemy? cruiseChaser;
    private SimEnemy? chakram;
    private float chakramRotation;
    private readonly List<SimEnemy> helpers = [];
    private readonly List<Vector2> hawkCenters = [];
    private readonly HashSet<(int, int)> touchingPairs = [];
    private PartyRole waterHolder;
    private PartyRole lightningHolder;
    private Vector2 waterStackSpot;
    private PartyRole? nextWater;
    private PartyRole? nextLightning;
    private float nextTrace;

    public void Run(SimWorld worldParam, int? selectedAi)
    {
        world = worldParam;
        party = worldParam.Party;
        bruteJustice = null;
        cruiseChaser = null;
        chakram = null;
        helpers.Clear();
        hawkCenters.Clear();
        touchingPairs.Clear();
        nextWater = null;
        nextLightning = null;
        state = new TeaP2State(MultiplayerOverrides.Resolve(settingsWindow.Overrides));
        waterHolder = state.WaterHealer;
        lightningHolder = state.LightningDps;
        ScenarioAiRunner.Run(AiStrats, selectedAi, state, world);
        nextTrace = 0f;
        Plugin.Log.Info($"[TeaP2] start ai={selectedAi} water={state.WaterHealer} lightning={state.LightningDps} chakram={state.ChakramSpot}->{state.ChakramTarget} nisi={string.Join(",", state.InitialNisi.Select(kv => $"{kv.Key}:{kv.Value}"))}");

        world.Events.Add(0.5f, SpawnBosses);
        world.Events.Add(1.37f, () => bruteJustice?.SetVisible(true));
        world.Events.Add(1.69f, () => bruteJustice?.Cast(ActionId.JKick, castSeconds: 0f));
        world.Events.Add(1.69f, () => cruiseChaser?.PlayActionTimeline(TimelineId.ChaserWarpIn));
        world.Events.Add(1.88f, () => cruiseChaser?.SetVisible(true));
        world.Events.Add(4.72f, () => bruteJustice?.SetTargetable(true));
        world.Events.Add(4.77f, () => cruiseChaser?.SetTargetable(true));
        world.Events.Add(5.0f, () => bruteJustice?.MoveTo(new Vector3(-0.7f, 0f, 0.05f)));
        world.Events.Add(5.0f, () => cruiseChaser?.MoveTo(new Vector3(0.57f, 0f, 0.05f)));
        world.Events.Add(9.73f, () => bruteJustice?.Cast(ActionId.BruteJusticeAuto, castSeconds: 0f, targetId: party.Get(PartyRole.MainTank)?.GameObjectId));
        world.Events.Add(9.77f, () => cruiseChaser?.Cast(ActionId.CruiseChaserAuto, castSeconds: 0f, targetId: party.Get(PartyRole.OffTank)?.GameObjectId));
        world.Events.Add(9.86f, () => cruiseChaser?.Cast(ActionId.Whirlwind, castSeconds: 3.7f));
        world.Events.Add(12.77f, () => bruteJustice?.Cast(ActionId.BruteJusticeAuto, castSeconds: 0f, targetId: party.Get(PartyRole.MainTank)?.GameObjectId));
        world.Events.Add(12.86f, () => bruteJustice?.Cast(ActionId.JudgmentNisi, castSeconds: 3.7f));
        world.Events.Add(16.83f, () => cruiseChaser?.Cast(ActionId.CruiseChaserAuto, castSeconds: 0f, targetId: party.Get(PartyRole.OffTank)?.GameObjectId));
        world.Events.Add(17.64f, ApplyInitialNisi);
        world.Events.Add(19.82f, () => bruteJustice?.Cast(ActionId.BruteJusticeAuto, castSeconds: 0f, targetId: party.Get(PartyRole.MainTank)?.GameObjectId));
        world.Events.Add(19.87f, () => cruiseChaser?.Cast(ActionId.CruiseChaserAuto, castSeconds: 0f, targetId: party.Get(PartyRole.OffTank)?.GameObjectId));
        world.Events.Add(20.00f, () => bruteJustice?.Cast(ActionId.LinkUp, castSeconds: 2.7f));
        world.Events.Add(22.90f, () => cruiseChaser?.Cast(ActionId.CruiseChaserAuto, castSeconds: 0f, targetId: party.Get(PartyRole.OffTank)?.GameObjectId));
        world.Events.Add(23.57f, SpawnChakram);
        world.Events.Add(23.80f, ApplyCompressed);
        world.Events.Add(24.48f, () => chakram?.SetVisible(true));
        world.Events.Add(25.2f, () => cruiseChaser?.MoveTo(Flat3(Rules.ChaserSpinPosition), finalRotation: Rules.ChaserSpinRotation));
        world.Events.Add(25.90f, () => chakram?.Cast(ActionId.EyeOfTheChakram, castSeconds: 5.7f));
        world.Events.Add(25.90f, () => bruteJustice?.Cast(ActionId.BruteJusticeAuto, castSeconds: 0f, targetId: party.Get(PartyRole.MainTank)?.GameObjectId));
        world.Events.Add(25.94f, () => cruiseChaser?.Cast(ActionId.CruiseChaserAuto, castSeconds: 0f, targetId: party.Get(PartyRole.OffTank)?.GameObjectId));
        world.Events.Add(26.8f, () => bruteJustice?.MoveTo(new Vector3(2.9f, 0f, -9.4f)));
        world.Events.Add(28.94f, () => bruteJustice?.Cast(ActionId.BruteJusticeAuto, castSeconds: 0f, targetId: party.Get(PartyRole.MainTank)?.GameObjectId));
        world.Events.Add(29.03f, () => cruiseChaser?.Cast(ActionId.OpticalSight, castSeconds: 1.7f));
        world.Events.Add(30.67f, SpawnHawkBlasters);
        world.Events.Add(31.22f, CastHawkBlasters);
        world.Events.Add(31.60f, ResolveChakram);
        world.Events.Add(31.98f, () => bruteJustice?.Cast(ActionId.BruteJusticeAuto, castSeconds: 0f, targetId: party.Get(PartyRole.MainTank)?.GameObjectId));
        world.Events.Add(32.51f, () => chakram?.SetVisible(false));
        world.Events.Add(33.74f, () => chakram?.Despawn());
        world.Events.Add(35.15f, () => cruiseChaser?.Cast(ActionId.Photon, castSeconds: 2.7f));
        world.Events.Add(35.92f, ResolveHawkBlasters);
        world.Events.Add(38.50f, PhotonHits);
        world.Events.Add(43.1f, () => bruteJustice?.MoveTo(new Vector3(-8.6f, 0f, -6.7f)));
        world.Events.Add(45.25f, () => cruiseChaser?.Cast(ActionId.CruiseChaserAuto, castSeconds: 0f, targetId: party.Get(PartyRole.OffTank)?.GameObjectId));
        world.Events.Add(45.34f, () => cruiseChaser?.Cast(ActionId.SpinCrusher, castSeconds: 2.7f));
        world.Events.Add(46.10f, () => bruteJustice?.Cast(ActionId.BruteJusticeAuto, castSeconds: 0f, targetId: party.Get(PartyRole.MainTank)?.GameObjectId));
        world.Events.Add(48.04f, ResolveSpinCrusher);
        world.Events.Add(49.14f, () => bruteJustice?.Cast(ActionId.BruteJusticeAuto, castSeconds: 0f, targetId: party.Get(PartyRole.MainTank)?.GameObjectId));
        world.Events.Add(51.33f, () => cruiseChaser?.Cast(ActionId.CruiseChaserAuto, castSeconds: 0f, targetId: party.Get(PartyRole.OffTank)?.GameObjectId));
        world.Events.Add(52.18f, () => bruteJustice?.Cast(ActionId.BruteJusticeAuto, castSeconds: 0f, targetId: party.Get(PartyRole.MainTank)?.GameObjectId));
        world.Events.Add(52.76f, ClearCompressed);
        world.Events.Add(52.85f, ResolveStacks);
        world.Events.Add(53.42f, SpawnTornado);
        world.Events.Add(53.49f, ApplyResistanceDown);
        world.Events.Add(53.52f, PassCompressed);
        world.Events.Add(54.36f, () => cruiseChaser?.Cast(ActionId.CruiseChaserAuto, castSeconds: 0f, targetId: party.Get(PartyRole.OffTank)?.GameObjectId));
        world.Events.Add(55.21f, () => bruteJustice?.Cast(ActionId.BruteJusticeAuto, castSeconds: 0f, targetId: party.Get(PartyRole.MainTank)?.GameObjectId));
    }

    public void Tick(float delta, float elapsed)
    {
        if (state == null) return;
        if (elapsed >= nextTrace)
        {
            nextTrace = elapsed + 1f;
            Trace(elapsed);
        }
        var positions = Positions();
        var colors = Enumerable.Range(0, 8).Select(i => ColorOf(party.Get((PartyRole)i))).ToArray();
        var outcome = Rules.ResolveContacts(positions, colors, touchingPairs);
        foreach (var (receiver, color) in outcome.Copies)
        {
            Plugin.Log.Info($"[TeaP2] t={elapsed:F2} copy {color} -> {(PartyRole)receiver}");
            party.Get((PartyRole)receiver)?.AddStatus(NisiStatus(color), Rules.NisiSeconds);
        }
        foreach (var victim in outcome.Deaths)
        {
            Plugin.Log.Info($"[TeaP2] t={elapsed:F2} clash death {(PartyRole)victim}");
            party.Get((PartyRole)victim)?.Die("與不同顏色的判決接觸");
        }
    }

    // Temporary diagnostic for the in-game check: one line per second in dalamud.log.
    private void Trace(float elapsed)
    {
        var members = Enumerable.Range(0, 8).Select(i =>
        {
            var m = party.Get((PartyRole)i);
            if (m == null) return $"{(PartyRole)i}:none";
            var p = Flat2(m.Position);
            var flags = $"{ColorOf(m)?.ToString()[0]}{(m.HasStatus(StatusId.CompressedWater) ? "W" : "")}{(m.HasStatus(StatusId.CompressedLightning) ? "L" : "")}{(m.IsAlive() ? "" : "X")}";
            return $"{(PartyRole)i}({p.X:F1},{p.Y:F1}){flags}";
        });
        string Boss(string name, SimEnemy? e) => e == null ? $"{name}:none" : $"{name}({e.Position.X:F1},{e.Position.Z:F1}) cast={e.IsCasting} tgt={e.Targetable}";
        Plugin.Log.Info($"[TeaP2] t={elapsed:F1} {string.Join(" ", members)} | {Boss("BJ", bruteJustice)} {Boss("CC", cruiseChaser)} {Boss("chakram", chakram)} helpers={helpers.Count}");
    }

    private void SpawnBosses()
    {
        bruteJustice = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.BruteJustice, NameId: BNpcNameId.BruteJustice, Level: Level,
            EnemyList: EnemyListMode.Always, IsVisible: false, Placement: new Placement(new Vector3(-6f, 0f, 0f), 0f)));
        cruiseChaser = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.CruiseChaser, NameId: BNpcNameId.CruiseChaser, Level: Level,
            EnemyList: EnemyListMode.Always, IsVisible: false, Placement: new Placement(new Vector3(4f, 0f, 0f), 0f)));
    }

    private void ApplyInitialNisi()
    {
        foreach (var (role, color) in state.InitialNisi)
            party.Get(role)?.AddStatus(NisiStatus(color), Rules.NisiSeconds);
    }

    private void ApplyCompressed()
    {
        party.Get(waterHolder)?.AddStatus(StatusId.CompressedWater, Rules.CompressedSeconds);
        party.Get(waterHolder)?.AttachLockonVfx(LockonId.CompressedWater, persistent: false);
        party.Get(lightningHolder)?.AddStatus(StatusId.CompressedLightning, Rules.CompressedSeconds);
        party.Get(lightningHolder)?.AttachLockonVfx(LockonId.CompressedLightning, persistent: false);
    }

    // Faces whoever is chosen at spawn, as logged; the line is fixed from then on.
    private void SpawnChakram()
    {
        var origin = Rules.ChakramPosition(state.ChakramSpot);
        var aim = party.Get(state.ChakramTarget) is { } target && target.IsAlive() ? Flat2(target.Position) : Vector2.Zero;
        chakramRotation = MathF.Atan2(aim.X - origin.X, aim.Y - origin.Y);
        chakram = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.SteamChakram, NameId: BNpcNameId.SteamChakram, Level: Level,
            EnemyList: EnemyListMode.Never, IsVisible: false, Placement: new Placement(Flat3(origin), chakramRotation)));
    }

    private void ResolveChakram()
    {
        var origin = Rules.ChakramPosition(state.ChakramSpot);
        KillWhere(p => Rules.InsideChakram(origin, chakramRotation, p), "被雷射戰輪擊中");
    }

    // One invisible helper per living player, dropped where that player stands at the snapshot.
    private void SpawnHawkBlasters()
    {
        hawkCenters.Clear();
        foreach (var member in party.ActiveMembers().Where(m => m.IsAlive()).ToList())
        {
            var at = Flat2(member.Position);
            hawkCenters.Add(at);
            var helper = world.SpawnEnemy(new EnemySpawnConfig(
                BNpcBaseId: BNpcBaseId.Helper, NameId: BNpcNameId.CruiseChaser, Level: 1,
                EnemyList: EnemyListMode.Never, IsVisible: false, Placement: new Placement(Flat3(at), 0f)));
            if (helper != null) helpers.Add(helper);
        }
    }

    private void CastHawkBlasters()
    {
        for (var i = 0; i < helpers.Count && i < hawkCenters.Count; i++)
            helpers[i].Cast(ActionId.HawkBlasterP2, targetLocation: Flat3(hawkCenters[i]), castSeconds: 4.7f);
    }

    private void ResolveHawkBlasters()
        => KillWhere(p => hawkCenters.Any(c => Rules.InsideHawk(c, p)), "被鷹式破壞砲擊中");

    private void PhotonHits()
    {
        var members = party.ActiveMembers().Where(m => m.IsAlive()).ToList();
        for (var i = 0; i < members.Count && i < helpers.Count; i++)
            helpers[i].Cast(ActionId.PhotonHit, castSeconds: 0f, targetId: members[i].GameObjectId);
    }

    private void ResolveSpinCrusher()
        => KillWhere(p => Rules.InsideSpin(Rules.ChaserSpinPosition, Rules.ChaserSpinRotation, p), "被迴旋碎踢擊中");

    private void ClearCompressed()
    {
        party.Get(waterHolder)?.RemoveStatus(StatusId.CompressedWater);
        party.Get(lightningHolder)?.RemoveStatus(StatusId.CompressedLightning);
    }

    private void ResolveStacks()
    {
        var positions = Positions();
        var water = (int)waterHolder;
        var lightning = (int)lightningHolder;
        if (Rules.HolderDeadWipes(positions, water) || Rules.HolderDeadWipes(positions, lightning))
        {
            party.WipeAllPlayers("壓縮持有者死亡");
            return;
        }
        waterStackSpot = positions[water]!.Value;
        if (helpers.Count > 0) helpers[0].Cast(ActionId.CrashingWave, castSeconds: 0f, targetId: party.Get(waterHolder)?.GameObjectId);
        if (helpers.Count > 1) helpers[1].Cast(ActionId.CrashingThunder, castSeconds: 0f, targetId: party.Get(lightningHolder)?.GameObjectId);

        var waterSharers = Rules.Sharers(positions, water);
        var lightningSharers = Rules.Sharers(positions, lightning);
        var waterShort = waterSharers.Count + 1 < Rules.WaterMinimum;
        var lightningShort = lightningSharers.Count + 1 < Rules.LightningMinimum;
        foreach (var victim in Rules.WaterVictims(positions, water, Resist(StatusId.WaterResistanceDown)))
            party.Get((PartyRole)victim)?.Die(waterShort ? "水分攤人數不足" : "水屬性耐性降低時吃到水");
        foreach (var victim in Rules.LightningVictims(positions, lightning, Resist(StatusId.LightningResistanceDown)))
            party.Get((PartyRole)victim)?.Die(lightningShort ? "雷分攤人數不足" : "雷屬性耐性降低時吃到雷");

        var waterTakers = waterSharers.Where(i => party.Get((PartyRole)i).IsAlive()).ToList();
        var lightningTakers = lightningSharers.Where(i => party.Get((PartyRole)i).IsAlive()).ToList();
        if (waterTakers.Count == 0 || lightningTakers.Count == 0)
        {
            party.WipeAllPlayers(waterTakers.Count == 0 ? "水無人可接" : "雷無人可接");
            return;
        }
        nextWater = (PartyRole)waterTakers[SimRandom.Current.Next(waterTakers.Count)];
        var healer = lightningTakers.FirstOrDefault(i => (PartyRole)i is PartyRole.RegenHealer or PartyRole.ShieldHealer, -1);
        nextLightning = (PartyRole)(healer >= 0 ? healer : lightningTakers[0]);
    }

    private void SpawnTornado()
    {
        if (nextWater == null) return;
        world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.LiquidRage, NameId: BNpcNameId.LiquidRage, Level: Level,
            EnemyList: EnemyListMode.Never, Placement: new Placement(Flat3(waterStackSpot), 0f)));
    }

    private void ApplyResistanceDown()
    {
        if (nextWater == null) return;
        party.Get(waterHolder)?.AddStatus(StatusId.WaterResistanceDown, Rules.ResistanceSeconds);
        party.Get(lightningHolder)?.AddStatus(StatusId.LightningResistanceDown, Rules.ResistanceSeconds);
    }

    private void PassCompressed()
    {
        if (nextWater is not { } water || nextLightning is not { } lightning) return;
        waterHolder = water;
        lightningHolder = lightning;
        ApplyCompressed();
    }

    private void KillWhere(Func<Vector2, bool> inside, string cause)
    {
        foreach (var member in party.ActiveMembers().ToList())
            if (member.IsAlive() && inside(Flat2(member.Position)))
            {
                Plugin.Log.Info($"[TeaP2] {cause}: {(member as ISimPartyMember)?.Role} at {Flat2(member.Position)}");
                member.Die(cause);
            }
    }

    private Vector2?[] Positions()
        => Enumerable.Range(0, 8)
            .Select(i => party.Get((PartyRole)i) is { } m && m.IsAlive() ? Flat2(m.Position) : (Vector2?)null)
            .ToArray();

    private bool[] Resist(ushort statusId)
        => Enumerable.Range(0, 8).Select(i => party.Get((PartyRole)i)?.HasStatus(statusId) == true).ToArray();

    private static NisiColor? ColorOf(SimCharacter? member)
        => member == null ? null : Colors.Cast<NisiColor?>().FirstOrDefault(c => member.HasStatus(NisiStatus(c!.Value)));

    private static ushort NisiStatus(NisiColor color) => color switch
    {
        NisiColor.Alpha => StatusId.FinalDecreeNisiAlpha,
        NisiColor.Beta => StatusId.FinalDecreeNisiBeta,
        NisiColor.Gamma => StatusId.FinalDecreeNisiGamma,
        _ => StatusId.FinalDecreeNisiDelta,
    };

    private static Vector2 Flat2(Vector3 v) => new(v.X, v.Z);

    private static Vector3 Flat3(Vector2 v) => new(v.X, 0f, v.Y);
}
