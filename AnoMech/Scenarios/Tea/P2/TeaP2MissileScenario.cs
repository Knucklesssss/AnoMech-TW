using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.Tea.TeaConstants;
using Layout = AnoMech.Scenarios.Tea.P2.TeaP2MissileLayout;
using Rules = AnoMech.Scenarios.Tea.P2.TeaP2MissileRules;
using Stacks = AnoMech.Scenarios.Tea.P2.TeaP2Rules;

namespace AnoMech.Scenarios.Tea.P2;

public sealed class TeaP2MissileScenario : IScenario
{
    public string Name => "Missile Command";
    public IPhase Phase => TeaZone.P2;
    public IReadOnlyList<IScenarioAi> AiStrats => [new TeaP2MissileSepAi()];
    public void DrawSettings() => settingsWindow.Draw();

    private readonly TeaP2MissileSettingsWindow settingsWindow = new();

    private SimWorld world = null!;
    private SimParty party = null!;
    private TeaP2MissileState state = null!;
    private SimEnemy? bruteJustice;
    private SimEnemy? cruiseChaser;
    private SimEnemy? firstTornado;
    private SimEnemy? secondTornado;
    // Spawned at the start and moved onto each landing spot, so a cast never runs on the frame its caster
    // appears; four cover the earth missiles and the minefield casting together.
    private readonly List<SimEnemy> helperPool = [];
    private int nextHelper;
    private readonly List<SimEnemy> earthHelpers = [];
    private readonly List<SimEnemy> minefieldHelpers = [];
    private readonly List<Vector2> earthSpots = [];
    private readonly List<Vector2> mines = [];
    private readonly List<SimEventObject> puddles = [];
    private readonly HashSet<(int, int)> touchingPairs = [];
    private readonly HashSet<int> inPuddles = [];
    // Windows are switched by the event timeline: Tick's elapsed ignores EventTimeScale, events do not.
    private bool puddlesActive;
    private bool minesActive;
    private bool frozen;
    private bool evaporated;
    private PartyRole waterHolder;
    private PartyRole lightningHolder;
    private PartyRole? nextWater;
    private PartyRole? nextLightning;
    private Vector2? secondTornadoSpot;

    public void Run(SimWorld worldParam, int? selectedAi)
    {
        world = worldParam;
        party = worldParam.Party;
        bruteJustice = null;
        cruiseChaser = null;
        firstTornado = null;
        secondTornado = null;
        helperPool.Clear();
        nextHelper = 0;
        earthHelpers.Clear();
        minefieldHelpers.Clear();
        earthSpots.Clear();
        mines.Clear();
        puddles.Clear();
        touchingPairs.Clear();
        inPuddles.Clear();
        puddlesActive = false;
        minesActive = false;
        frozen = false;
        evaporated = false;
        nextWater = null;
        nextLightning = null;
        secondTornadoSpot = null;
        state = new TeaP2MissileState(MultiplayerOverrides.Resolve(settingsWindow.Overrides));
        waterHolder = state.WaterDps;
        lightningHolder = state.LightningHealer;
        ScenarioAiRunner.Run(AiStrats, selectedAi, state, world);

        world.Events.Add(0f, Opening);
        world.Events.Add(0.21f, () => AutoAttack(bruteJustice, ActionId.BruteJusticeAuto, PartyRole.MainTank));
        world.Events.Add(2.18f, () => bruteJustice?.Cast(ActionId.MissileCommand, castSeconds: 2.7f));
        world.Events.Add(2.40f, () => AutoAttack(cruiseChaser, ActionId.CruiseChaserAuto, PartyRole.OffTank));
        world.Events.Add(5.44f, () => AutoAttack(cruiseChaser, ActionId.CruiseChaserAuto, PartyRole.OffTank));
        world.Events.Add(6.29f, () => AutoAttack(bruteJustice, ActionId.BruteJusticeAuto, PartyRole.MainTank));
        world.Events.Add(6.29f, () => PlaceBaits(earthHelpers, earthSpots));
        world.Events.Add(6.33f, () => CastBaits(earthHelpers, earthSpots, ActionId.EarthMissile));
        world.Events.Add(7.82f, PlaceMinefield);
        world.Events.Add(8.26f, MarkTargets);
        world.Events.Add(8.34f, () => CastBaits(minefieldHelpers, mines, ActionId.HiddenMinefield));
        world.Events.Add(8.48f, () => AutoAttack(cruiseChaser, ActionId.CruiseChaserAuto, PartyRole.OffTank));
        world.Events.Add(9.32f, () => AutoAttack(bruteJustice, ActionId.BruteJusticeAuto, PartyRole.MainTank));
        world.Events.Add(9.32f, ResolveEarthMissiles);
        world.Events.Add(11.34f, ResolveMinefield);
        world.Events.Add(11.52f, () => AutoAttack(cruiseChaser, ActionId.CruiseChaserAuto, PartyRole.OffTank));
        world.Events.Add(12.36f, () => AutoAttack(bruteJustice, ActionId.BruteJusticeAuto, PartyRole.MainTank));
        world.Events.Add(13.35f, ResolveEnumerationAndIce);
        world.Events.Add(14.56f, () => AutoAttack(cruiseChaser, ActionId.CruiseChaserAuto, PartyRole.OffTank));
        world.Events.Add(15.35f, FreezeTornado);
        world.Events.Add(15.40f, () => AutoAttack(bruteJustice, ActionId.BruteJusticeAuto, PartyRole.MainTank));
        world.Events.Add(16.18f, () => { if (frozen) firstTornado?.Despawn(); });
        world.Events.Add(17.60f, () => AutoAttack(cruiseChaser, ActionId.CruiseChaserAuto, PartyRole.OffTank));
        world.Events.Add(18.44f, () => AutoAttack(bruteJustice, ActionId.BruteJusticeAuto, PartyRole.MainTank));
        world.Events.Add(20.5f, DetonateLeftoverMines);
        world.Events.Add(20.64f, () => AutoAttack(cruiseChaser, ActionId.CruiseChaserAuto, PartyRole.OffTank));
        world.Events.Add(21.49f, () => AutoAttack(bruteJustice, ActionId.BruteJusticeAuto, PartyRole.MainTank));
        world.Events.Add(22.24f, ClearPuddles);
        world.Events.Add(23.67f, () => AutoAttack(cruiseChaser, ActionId.CruiseChaserAuto, PartyRole.OffTank));
        world.Events.Add(24.52f, () => AutoAttack(bruteJustice, ActionId.BruteJusticeAuto, PartyRole.MainTank));
        world.Events.Add(25.37f, () => bruteJustice?.Cast(ActionId.Verdict, castSeconds: 3.7f));
        world.Events.Add(26.71f, () => AutoAttack(cruiseChaser, ActionId.CruiseChaserAuto, PartyRole.OffTank));
        world.Events.Add(27.38f, ClearCompressed);
        world.Events.Add(27.47f, ResolveStacks);
        world.Events.Add(28.19f, ApplyResistanceDown);
        world.Events.Add(28.23f, PassCompressed);
        world.Events.Add(28.33f, SpawnSecondTornado);
        world.Events.Add(29.75f, () => AutoAttack(cruiseChaser, ActionId.CruiseChaserAuto, PartyRole.OffTank));
        world.Events.Add(30.15f, ApplyJudgments);
        world.Events.Add(31.58f, () => AutoAttack(bruteJustice, ActionId.BruteJusticeAuto, PartyRole.MainTank));
        world.Events.Add(32.52f, () => cruiseChaser?.Cast(ActionId.LimitCutP2, castSeconds: 1.7f));
        world.Events.Add(32.52f, () => bruteJustice?.Cast(ActionId.FlarethrowerP2, castSeconds: 3.6f));
        world.Events.Add(35.12f, () => cruiseChaser?.AddStatus(StatusId.Invincibility, Rules.InvincibleTo - Rules.InvincibleFrom));
        world.Events.Add(36.68f, ResolveFlarethrower);
        world.Events.Add(37.52f, () => { if (evaporated) secondTornado?.Despawn(); });
    }

    public void Tick(float delta, float elapsed)
    {
        if (state == null) return;
        var positions = Positions();
        var colors = Enumerable.Range(0, 8).Select(i => TeaP2Statuses.DecreeOf(party.Get((PartyRole)i))).ToArray();
        var outcome = Stacks.ResolveContacts(positions, colors, touchingPairs);
        foreach (var (receiver, color) in outcome.Copies)
            party.Get((PartyRole)receiver)?.AddStatus(TeaP2Statuses.Decree(color), Stacks.NisiSeconds);
        foreach (var victim in outcome.Deaths)
            party.Get((PartyRole)victim)?.Die("與不同顏色的判決接觸");

        if (puddlesActive)
            foreach (var victim in Rules.EnteringPuddles(positions, earthSpots, inPuddles))
                party.Get((PartyRole)victim)?.Die("踩到大地導彈的地板");
        if (minesActive)
            foreach (var mine in mines.ToList())
            {
                if (Rules.MineTrigger(Positions(), mine) < 0) continue;
                Helper(mine)?.Cast(ActionId.HiddenMine, targetLocation: Flat3(mine), castSeconds: 0f);
                foreach (var victim in Rules.MineVictims(Positions(), mine, IsTank()))
                    party.Get((PartyRole)victim)?.Die("被地雷炸到");
                mines.Remove(mine);
            }
    }

    private void Opening()
    {
        // Here rather than in Run: entering the zone teleports the player to the spawn point after Run.
        foreach (var role in Enum.GetValues<PartyRole>())
            party.Get(role)?.SetPosition(new Placement(Flat3(Layout.Start(role)), MathF.PI));
        bruteJustice = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.BruteJustice, NameId: BNpcNameId.BruteJustice, Level: Level, Targetable: true,
            EnemyList: EnemyListMode.Always, Placement: new Placement(Flat3(Rules.BjStart), 0f)));
        cruiseChaser = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.CruiseChaser, NameId: BNpcNameId.CruiseChaser, Level: Level, Targetable: true,
            EnemyList: EnemyListMode.Always, Placement: new Placement(Flat3(Rules.ChaserStart), 0f)));
        firstTornado = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.LiquidRage, NameId: BNpcNameId.LiquidRage, Level: Level,
            EnemyList: EnemyListMode.Never, Placement: new Placement(Flat3(Rules.FirstTornado), 0f)));

        for (var i = 0; i < 4; i++)
            if (world.SpawnEnemy(new EnemySpawnConfig(BNpcBaseId: BNpcBaseId.Helper, NameId: BNpcNameId.BruteJustice, Level: 1,
                    EnemyList: EnemyListMode.Never, IsVisible: false, Placement: new Placement(Vector3.Zero, 0f))) is { } helper)
                helperPool.Add(helper);

        foreach (var (role, color) in state.StartNisi)
        {
            var remaining = role is PartyRole.OffTank or PartyRole.MeleeDpsB ? Rules.NisiRemainingOffTankPair : Rules.NisiRemainingPaired;
            party.Get(role)?.AddStatus(TeaP2Statuses.Decree(color), remaining);
        }
        party.Get(state.WaterDps)?.AddStatus(StatusId.CompressedWater, Rules.CompressedRemaining);
        party.Get(state.LightningHealer)?.AddStatus(StatusId.CompressedLightning, Rules.CompressedRemaining);
        party.Get(state.WaterResistHealer)?.AddStatus(StatusId.WaterResistanceDown, Rules.ResistRemaining);
        party.Get(state.LightningResistDps)?.AddStatus(StatusId.LightningResistanceDown, Rules.ResistRemaining);

        bruteJustice?.SetTarget(party.Get(PartyRole.MainTank), stopDistance: Rules.BjFollowDistance);
        cruiseChaser?.SetTarget(party.Get(PartyRole.OffTank));
    }

    private void AutoAttack(SimEnemy? boss, uint actionId, PartyRole tank)
        => boss?.Cast(actionId, castSeconds: 0f, targetId: party.Get(tank)?.GameObjectId);

    // The two players farthest from Brute Justice at this moment take the baits, wherever they stand.
    private void PlaceBaits(List<SimEnemy> helpers, List<Vector2> spots)
    {
        helpers.Clear();
        spots.Clear();
        if (bruteJustice == null) return;
        var positions = Positions();
        foreach (var target in Rules.FarthestTwo(positions, Flat2(bruteJustice.Position)))
        {
            var at = positions[target]!.Value;
            spots.Add(at);
            if (Helper(at) is { } helper) helpers.Add(helper);
        }
    }

    private void PlaceMinefield()
    {
        PlaceBaits(minefieldHelpers, mines);
        if (mines.Count == 2) state.Mines = (mines[0], mines[1]);
    }

    private static void CastBaits(List<SimEnemy> helpers, List<Vector2> spots, uint actionId)
    {
        for (var i = 0; i < helpers.Count && i < spots.Count; i++)
            helpers[i].Cast(actionId, targetLocation: Flat3(spots[i]), castSeconds: 2.7f);
    }

    private void MarkTargets()
    {
        party.Get(state.Enumeration.First)?.AttachLockonVfx(LockonId.Enumeration, persistent: false);
        party.Get(state.Enumeration.Second)?.AttachLockonVfx(LockonId.Enumeration, persistent: false);
        party.Get(state.IceTank)?.AttachLockonVfx(LockonId.IceMissile, persistent: false);
    }

    private void ResolveEarthMissiles()
    {
        KillWhere(p => earthSpots.Any(e => Vector2.Distance(p, e) <= Rules.EarthRadius), "被大地導彈擊中");
        foreach (var spot in earthSpots)
            if (world.SpawnEventObject(new EventObjectSpawnConfig { EObjId = EObjId.EarthMissileVoidzone, Placement = new Placement(Flat3(spot), 0f) }) is { } puddle)
                puddles.Add(puddle);
        puddlesActive = true;
    }

    private void ClearPuddles()
    {
        puddlesActive = false;
        foreach (var puddle in puddles) puddle.Despawn();
        puddles.Clear();
    }

    private void ResolveMinefield()
    {
        KillWhere(p => mines.Any(m => Vector2.Distance(p, m) <= Rules.MinefieldRadius), "被隱形地雷散佈擊中");
        minesActive = true;
    }

    private void DetonateLeftoverMines()
    {
        minesActive = false;
        if (mines.Count == 0) return;
        foreach (var mine in mines) Helper(mine)?.Cast(ActionId.MineShrapnel, targetLocation: Flat3(mine), castSeconds: 0f);
        mines.Clear();
        party.WipeAllPlayers("地雷沒有被踩掉");
    }

    private void ResolveEnumerationAndIce()
    {
        var positions = Positions();
        foreach (var target in new[] { state.Enumeration.First, state.Enumeration.Second })
        {
            if (positions[(int)target] is not { } at) continue;
            Helper(at)?.Cast(ActionId.Enumeration, targetLocation: Flat3(at), castSeconds: 0f);
            foreach (var victim in Rules.EnumerationVictims(positions, (int)target))
                party.Get((PartyRole)victim)?.Die("計數人數不對");
        }
        var ice = positions[(int)state.IceTank];
        if (ice is { } iceAt)
        {
            Helper(iceAt)?.Cast(ActionId.IceMissile, castSeconds: 0f, targetId: party.Get(state.IceTank)?.GameObjectId);
            foreach (var victim in Rules.IceVictims(positions, (int)state.IceTank))
                party.Get((PartyRole)victim)?.Die("被寒冰導彈波及");
        }
        frozen = Rules.FreezesTornado(ice, Rules.FirstTornado);
    }

    private void FreezeTornado()
    {
        if (!frozen)
        {
            party.WipeAllPlayers("冰沒有凍住龍捲風");
            return;
        }
        world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.GelidGaol, NameId: BNpcNameId.GelidGaol, Level: Level,
            EnemyList: EnemyListMode.Never, Placement: new Placement(Flat3(Rules.FirstTornado), 0f)));
    }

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
        if (Stacks.HolderDeadWipes(positions, water) || Stacks.HolderDeadWipes(positions, lightning))
        {
            party.WipeAllPlayers("壓縮持有者死亡");
            return;
        }
        secondTornadoSpot = positions[water]!.Value;
        Helper(positions[water]!.Value)?.Cast(ActionId.CrashingWave, castSeconds: 0f, targetId: party.Get(waterHolder)?.GameObjectId);
        Helper(positions[lightning]!.Value)?.Cast(ActionId.CrashingThunder, castSeconds: 0f, targetId: party.Get(lightningHolder)?.GameObjectId);

        var waterSharers = Stacks.Sharers(positions, water);
        var lightningSharers = Stacks.Sharers(positions, lightning);
        var waterShort = waterSharers.Count + 1 < Stacks.WaterMinimum;
        var lightningShort = lightningSharers.Count + 1 < Stacks.LightningMinimum;
        foreach (var victim in Stacks.WaterVictims(positions, water, Resist(StatusId.WaterResistanceDown)))
            party.Get((PartyRole)victim)?.Die(waterShort ? "水分攤人數不足" : "水屬性耐性降低時吃到水");
        foreach (var victim in Stacks.LightningVictims(positions, lightning, Resist(StatusId.LightningResistanceDown)))
            party.Get((PartyRole)victim)?.Die(lightningShort ? "雷分攤人數不足" : "雷屬性耐性降低時吃到雷");

        var waterTakers = waterSharers.Where(i => party.Get((PartyRole)i).IsAlive()).ToList();
        var lightningTakers = lightningSharers.Where(i => party.Get((PartyRole)i).IsAlive()).ToList();
        if (waterTakers.Count == 0 || lightningTakers.Count == 0)
        {
            party.WipeAllPlayers(waterTakers.Count == 0 ? "水無人可接" : "雷無人可接");
            return;
        }
        nextWater = (PartyRole)waterTakers[SimRandom.Current.Next(waterTakers.Count)];
        nextLightning = (PartyRole)Stacks.NextLightningHolder(lightningTakers);
    }

    private void ApplyResistanceDown()
    {
        if (nextWater == null) return;
        party.Get(waterHolder)?.AddStatus(StatusId.WaterResistanceDown, Stacks.ResistanceSeconds);
        party.Get(lightningHolder)?.AddStatus(StatusId.LightningResistanceDown, Stacks.ResistanceSeconds);
    }

    private void PassCompressed()
    {
        if (nextWater is not { } water || nextLightning is not { } lightning) return;
        waterHolder = water;
        lightningHolder = lightning;
        party.Get(waterHolder)?.AddStatus(StatusId.CompressedWater, Stacks.CompressedSeconds);
        party.Get(waterHolder)?.AttachLockonVfx(LockonId.CompressedWater, persistent: false);
        party.Get(lightningHolder)?.AddStatus(StatusId.CompressedLightning, Stacks.CompressedSeconds);
        party.Get(lightningHolder)?.AttachLockonVfx(LockonId.CompressedLightning, persistent: false);
    }

    private void SpawnSecondTornado()
    {
        if (nextWater == null || secondTornadoSpot is not { } spot) return;
        secondTornado = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.LiquidRage, NameId: BNpcNameId.LiquidRage, Level: Level,
            EnemyList: EnemyListMode.Never, Placement: new Placement(Flat3(spot), 0f)));
    }

    private void ApplyJudgments()
    {
        foreach (var (role, color) in state.Judgments)
            party.Get(role)?.AddStatus(TeaP2Statuses.Judgment(color), Rules.JudgmentSeconds);
    }

    private void ResolveFlarethrower()
    {
        if (bruteJustice == null) return;
        var positions = Positions();
        var bj = Flat2(bruteJustice.Position);
        var bait = Rules.Closest(positions, bj);
        if (bait < 0) return;
        var aim = positions[bait]!.Value;
        bruteJustice.Cast(ActionId.FlarethrowerP2Aoe, castSeconds: 0f, targetId: party.Get((PartyRole)bait)?.GameObjectId);
        foreach (var victim in Rules.FlareVictims(positions, bj, IsTank()))
            party.Get((PartyRole)victim)?.Die("被大火炎放射燒到");
        if (IsTank()[bait]) party.Get((PartyRole)bait)?.AddStatus(StatusId.FireResistanceDown, Rules.FireResistSeconds);
        if (secondTornado == null || secondTornadoSpot is not { } tornado) return;
        evaporated = Rules.InsideFlare(bj, aim, tornado);
        if (!evaporated) party.WipeAllPlayers("龍捲風沒有被蒸發");
    }

    private SimEnemy? Helper(Vector2 at)
    {
        if (helperPool.Count == 0) return null;
        var helper = helperPool[nextHelper++ % helperPool.Count];
        helper.SetPosition(new Placement(Flat3(at), 0f));
        return helper;
    }

    private void KillWhere(Func<Vector2, bool> inside, string cause)
    {
        foreach (var member in party.ActiveMembers().ToList())
            if (member.IsAlive() && inside(Flat2(member.Position)))
                member.Die(cause);
    }

    private Vector2?[] Positions()
        => Enumerable.Range(0, 8)
            .Select(i => party.Get((PartyRole)i) is { } m && m.IsAlive() ? Flat2(m.Position) : (Vector2?)null)
            .ToArray();

    private static bool[] IsTank() => Enumerable.Range(0, 8).Select(i => (PartyRole)i is PartyRole.MainTank or PartyRole.OffTank).ToArray();

    private bool[] Resist(ushort statusId)
        => Enumerable.Range(0, 8).Select(i => party.Get((PartyRole)i)?.HasStatus(statusId) == true).ToArray();

    private static Vector2 Flat2(Vector3 v) => new(v.X, v.Z);

    private static Vector3 Flat3(Vector2 v) => new(v.X, 0f, v.Y);
}
