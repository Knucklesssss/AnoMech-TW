using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Party;
using AnoMech.Core.SimObjects;
using AnoMech.Scenarios.Ucob.P1;
using AnoMech.Scenarios.Ucob.P2;
using static AnoMech.Scenarios.Ucob.UcobConstants;
using static AnoMech.Scenarios.Ucob.UcobRules;
using static AnoMech.Scenarios.Ucob.UcobStage;
using Rules = AnoMech.Scenarios.Ucob.P3.UcobP3Rules;

namespace AnoMech.Scenarios.Ucob.P3;

public enum UcobBoss { Bahamut, Nael, Twintania }

// Everything the six trios are made of. The scenarios hold the timelines.
public sealed class UcobTrio
{
    public const float Edge = 22f;

    private const PartyRole Tank = PartyRole.MainTank;

    private readonly UcobTrioState state;
    private readonly UcobStage stage;
    private readonly UcobTwisters twisters;
    private readonly UcobPuddles hell;
    private readonly UcobPuddles hypernova;
    private readonly UcobPuddles shaken;
    private readonly UcobOrbs orbs;
    private readonly Dictionary<UcobBoss, (Vector2 From, Vector2 Direction)> dives = [];
    private readonly List<Vector2> twisterSpots = [];
    private readonly List<Vector2> puddles = [];
    private readonly List<SimTether> wings = [];
    private readonly Dictionary<UcobDragon, (SimEnemy? Model, Vector2 From, Vector2 Direction)> dragons = [];
    // Out of sight, by a dive or otherwise.
    private readonly HashSet<UcobBoss> away = [UcobBoss.Nael, UcobBoss.Twintania];
    private SimEnemy? bahamut;
    private SimEnemy? twintania;

    public UcobNael Nael { get; }
    public UcobCooldowns Cooldowns { get; }

    public UcobTrio(SimWorld world, UcobTrioState state)
    {
        this.state = state;
        stage = new UcobStage(world);
        twisters = new UcobTwisters(stage);
        hell = new UcobPuddles(stage, UcobPuddleKind.LiquidHell);
        hypernova = new UcobPuddles(stage, UcobPuddleKind.Hypernova);
        shaken = new UcobPuddles(stage, UcobPuddleKind.EarthShaker);
        orbs = new UcobOrbs(world, Neurolinks);
        Cooldowns = new UcobCooldowns(stage);
        Nael = new UcobNael(stage, () => Tank);
    }

    // Left behind by P1.
    public static readonly IReadOnlyList<Vector2> Neurolinks = [UcobP1Arena.Marker1, UcobP1Arena.Marker2, UcobP1Arena.Marker3];

    // Run at 0s, not in the scenario's Run: entering the zone teleports the player to the spawn point after it.
    public void Begin()
    {
        stage.Place(role => UcobP3Party.BeforeTrio(role), facing: Vector2.Zero);
        foreach (var link in Neurolinks) stage.Object(EObjId.Neurolink, link, state: 4);
        bahamut = stage.Spawn(BNpcBaseId.BahamutPrime, BNpcNameId.BahamutPrime, Vector2.Zero, UcobP3Party.BeforeTrio(Tank),
            targetable: true, EnemyListMode.OnlyWhenVisible);
        twintania = stage.Spawn(BNpcBaseId.Twintania, BNpcNameId.Twintania, Vector2.Zero, Vector2.UnitY,
            list: EnemyListMode.OnlyWhenVisible, visible: false);
        Nael.Appear(Vector2.Zero, Vector2.UnitY, targetable: false, visible: false);
    }

    public void Tick(float delta)
    {
        var positions = stage.Positions();
        stage.Tick(delta);
        Cooldowns.Tick(delta);
        twisters.SetOffSteppedInto(positions);
        hell.Tick(delta, positions);
        hypernova.Tick(delta, positions);
        shaken.Tick(delta, positions);
        orbs.Tick(delta, positions);
        state.Nael = Nael.At;
        for (var i = 0; i < wings.Count; i++) state.WingHolders[i] = Holder(wings[i]);
    }

    // The trio's own cast; the bosses come up some seconds after it.
    public void CastTrio(uint action) => bahamut?.Cast(action, castSeconds: 4f);

    public void Vanish()
    {
        bahamut?.SetTargetable(false);
        Hide(UcobBoss.Bahamut);
    }

    public void Show(UcobBoss boss, Vector2 at, Vector2 facing)
    {
        Model(boss)?.SetPosition(new Placement(Flat3(at), Facing(at, facing)));
        Model(boss)?.SetVisible(true);
        // A dive ends on a "hide" timeline, which only one that brings its caster back undoes.
        if (away.Remove(boss)) Model(boss)?.PlayActionTimeline(boss == UcobBoss.Twintania ? TimelineId.WarpInTwintania : TimelineId.WarpIn);
    }

    public void Hide(UcobBoss boss)
    {
        away.Add(boss);
        Model(boss)?.SetVisible(false);
    }

    public void Return(Vector2 at)
    {
        Show(UcobBoss.Bahamut, at, stage.At(Tank) ?? Vector2.UnitY);
        bahamut?.SetTargetable(true);
        bahamut?.SetTarget(stage.Member(Tank), follow: false);
    }

    public void MarkDive(UcobBoss boss, PartyRole target)
        => stage.Member(target)?.AttachLockonVfx(boss switch
        {
            UcobBoss.Bahamut => LockonId.MegaflareDive,
            UcobBoss.Nael => LockonId.LunarDive,
            _ => LockonId.TwistingDive,
        }, persistent: false);

    // Where a dive goes is settled here, whatever its target does afterwards.
    public void AimDive(UcobBoss boss, Vector2 toward)
    {
        if (Model(boss) is not { } model) return;
        var from = Flat2(model.Position);
        dives[boss] = (from, Vector2.Normalize(toward - from));
    }

    public void AimDive(UcobBoss boss, PartyRole target) => AimDive(boss, stage.At(target) ?? Vector2.Zero);

    public void CastDive(UcobBoss boss)
    {
        if (Model(boss) is not { } model || !dives.TryGetValue(boss, out var dive)) return;
        model.SetPosition(new Placement(Flat3(dive.From), Facing(dive.From, dive.From + dive.Direction)));
        away.Add(boss);
        model.Cast(boss switch
        {
            UcobBoss.Bahamut => ActionId.MegaflareDive,
            UcobBoss.Nael => ActionId.LunarDive,
            _ => ActionId.TwistingDive,
        }, castSeconds: 4f);
    }

    public void LandDive(UcobBoss boss)
    {
        if (!dives.Remove(boss, out var dive)) return;
        var halfWidth = boss == UcobBoss.Bahamut ? Rules.BahamutLane : Rules.NarrowLane;
        stage.Kill(InLane(stage.Positions(), dive.From, dive.Direction, Rules.LaneLength, halfWidth), boss switch
        {
            UcobBoss.Bahamut => "被百萬火光衝撞到",
            UcobBoss.Nael => "被月流衝撞到",
            _ => "被旋風衝撞到",
        });
    }

    public void ShowDragon(UcobDragon dragon, Vector2 at)
        => dragons[dragon] = (stage.Spawn(UcobP2Dragons.BaseIds[(int)dragon], UcobP2Dragons.NameIds[(int)dragon], at, Vector2.Zero), at, -at);

    public void MarkDragonDive(PartyRole target) => Mark(LockonId.Cauterize, [target]);

    // A dragon turns to its target only once the mark is gone.
    public void CastDragonDive(UcobDragon dragon, PartyRole target)
    {
        var (model, from, _) = dragons[dragon];
        var onto = stage.At(target) ?? Vector2.Zero;
        dragons[dragon] = (model, from, Vector2.Normalize(onto - from));
        model?.SetPosition(new Placement(Flat3(from), Facing(from, onto)));
        model?.Cast(ActionId.Cauterize + (uint)dragon, castSeconds: 4f);
    }

    public void LandDragonDive(UcobDragon dragon)
    {
        var (_, from, direction) = dragons[dragon];
        stage.Kill(InLane(stage.Positions(), from, direction, UcobP2Rules.LaneLength, UcobP2Rules.LaneHalfWidth), "被小龍俯衝撞到");
    }

    public void HideDragon(UcobDragon dragon) => dragons[dragon].Model?.SetVisible(false);

    public void MarkTwisterSpots()
    {
        var positions = stage.Positions();
        twisterSpots.Clear();
        twisterSpots.AddRange(UcobP1Rules.TwisterTargets(state.TwisterOrder, positions).Select(i => positions[i]!.Value));
    }

    public void SpawnTwisters() => twisters.Spawn(twisterSpots);

    public void ClearTwisters() => twisters.Clear();

    public void CastPuddles(IEnumerable<PartyRole> under)
    {
        foreach (var role in under)
            if (stage.At(role) is { } at)
            {
                puddles.Add(at);
                stage.CastFrom(at, at, ActionId.MegaflarePuddle, seconds: 3f);
            }
    }

    public void LandPuddles()
    {
        stage.Kill(puddles.SelectMany(at => Within(stage.Positions(), at, Rules.PuddleRadius)), "站在百萬火光的地面圈裡");
        puddles.Clear();
    }

    public void LandSpread(IReadOnlyCollection<PartyRole> targets)
    {
        CastOnEach(ActionId.MegaflareSpread, targets);
        stage.Kill(Overlapped(stage.Positions(), targets.Select(role => (int)role), Rules.SpreadRadius), "單點百萬火光沒有散開");
    }

    public void MarkStack(IEnumerable<PartyRole> targets) => Mark(LockonId.MegaflareStack, targets);

    // It falls on one of the marked, and takes all of them to share.
    public void LandStack(IReadOnlyCollection<PartyRole> targets)
    {
        var alive = targets.Where(role => stage.At(role) != null).ToList();
        if (alive.Count == 0 || stage.At(alive[0]) is not { } at) return;
        CastOnEach(ActionId.MegaflareStack, alive.Take(1));
        Cooldowns.KillUnlessShielded(Rules.StackVictims(stage.Positions(), at, Rules.StackRadius, targets.Count), "百萬火光分攤人數不足");
    }

    public void MarkShakers(IEnumerable<PartyRole> targets) => Mark(LockonId.EarthShaker, targets);

    public void LandShakers(IReadOnlyCollection<PartyRole> targets)
    {
        if (bahamut == null) return;
        var boss = Flat2(bahamut.Position);
        var positions = stage.Positions();
        bahamut.Cast(ActionId.EarthShaker, castSeconds: 0f);
        foreach (var role in targets)
            if (positions[(int)role] is { } at)
            {
                stage.CastFrom(boss, at, ActionId.EarthShakerHit, onto: stage.Member(role));
                shaken.Drop(at);
            }
        stage.Kill(Rules.ShakerVictims(positions, targets.Select(role => (int)role).ToArray(), boss), "大地搖動的扇形重疊");
    }

    public void TetherWings(IEnumerable<PartyRole> targets)
    {
        foreach (var role in targets)
            // From the player, as a character draws one line only: of two that hang on Bahamut one is never seen.
            wings.Add(stage.World.Tether(End.Passable(stage.Member(role)), bahamut, TetherId.TempestWing));
    }

    public void LandWings()
    {
        var holders = wings.Select(Holder).OfType<PartyRole>().ToArray();
        foreach (var wing in wings) wing.Despawn();
        wings.Clear();
        if (holders.Length == 0) return;
        bahamut?.Cast(ActionId.TempestWing, castSeconds: 0f, targetId: stage.Member(holders[0])?.GameObjectId);
        CastOnEach(ActionId.TempestWingHit, holders);
        stage.Kill(Rules.WingVictims(stage.Positions(), holders.Select(role => (int)role).ToArray()), "被風暴之翼吹走");
    }

    private PartyRole? Holder(SimTether wing)
        => Enum.GetValues<PartyRole>().Where(role => ReferenceEquals(stage.Member(role), wing.A)).Select(role => (PartyRole?)role).FirstOrDefault();

    public void ShootHell(PartyRole target)
    {
        if (stage.At(target) is not { } at) return;
        twintania?.Cast(ActionId.LiquidHell, targetLocation: Flat3(at), castSeconds: 0f);
        hell.Drop(at);
    }

    public void DropNova(PartyRole target)
    {
        if (stage.At(target) is not { } at) return;
        Nael.Model?.Cast(ActionId.Hypernova, targetLocation: Flat3(at), castSeconds: 0f);
        hypernova.Drop(at);
    }

    public void CastTowers(IEnumerable<Vector2> towers)
    {
        foreach (var at in towers) stage.CastFrom(at, at, ActionId.MegaflareTower, seconds: 8f);
    }

    public void LandTowers(IEnumerable<Vector2> towers)
    {
        var positions = stage.Positions();
        var empty = towers.Where(at => Within(positions, at, Rules.TowerRadius).Count == 0).ToList();
        foreach (var at in empty) stage.CastFrom(at, at, ActionId.MegaflareTowerFail);
        if (empty.Count > 0) stage.World.Party.WipeAllPlayers("有塔沒人踩");
    }

    public void MarkOrbs(IEnumerable<PartyRole> targets) => Mark(LockonId.Generate, targets);

    public void CastOrbs(IEnumerable<PartyRole> targets)
    {
        if (twintania == null) return;
        twintania.Cast(ActionId.Generate, castSeconds: 3f);
        orbs.Spawn(Flat2(twintania.Position), targets.Where(role => stage.At(role) != null));
    }

    // Aimed at one player at a time; it spares only the one it is meant for.
    public void DropStream(PartyRole target)
    {
        if (stage.At(target) == null) return;
        Nael.DropMeteor(target);
        stage.Kill(Overlapped(stage.Positions(), [(int)target], UcobNael.StreamRadius), "隕石流沒有散開");
    }

    public void Heavensfall()
    {
        stage.CastFrom(Vector2.Zero, Vector2.UnitY, ActionId.HeavensfallHit);
        stage.KnockEveryoneBack(UcobP2Rules.KnockbackFromCenter);
    }

    // A cone from the middle and its opposite.
    public void CastBurst(float degrees)
    {
        stage.CastFrom(Vector2.Zero, Polar(1f, degrees), ActionId.ThermalBurst, seconds: 3f);
        stage.CastFrom(Vector2.Zero, Polar(1f, degrees + 180f), ActionId.ThermalBurst, seconds: 3f);
    }

    public void LandBurst(float degrees)
    {
        foreach (var direction in new[] { Polar(1f, degrees), Polar(1f, degrees + 180f) })
            stage.Kill(InCone(stage.Positions(), Vector2.Zero, direction, UcobP2Rules.ConeReach, UcobP2Rules.ConeHalfAngle), "被熱離子爆發的扇形掃到");
    }

    public void MarkFireball(PartyRole target) => Mark(LockonId.Fireball, [target]);

    public void LandFireball(PartyRole target)
    {
        if (stage.At(target) is not { } at) return;
        twintania?.Cast(ActionId.Fireball, castSeconds: 0f, targetId: stage.Member(target)?.GameObjectId);
        stage.Kill(Rules.StackVictims(stage.Positions(), at, Rules.FireballRadius, Rules.FireballSharers), "火球分攤人數不足");
    }

    public void CastProfusion() => twintania?.Cast(ActionId.AethericProfusion, castSeconds: 5f);

    public void LandProfusion()
        => stage.Kill(Living(stage.Positions()).Where(i => !UcobP1Rules.InNeurolink(stage.Positions()[i]!.Value, Neurolinks)), "乙太失控時不在拘束裝置裡");

    public void CastGigaflare() => bahamut?.Cast(ActionId.Gigaflare, castSeconds: 6f);

    public void FlareBreath()
    {
        if (bahamut == null || stage.Member(Tank) is not { } tank || !tank.IsAlive()) return;
        bahamut.Face(tank);
        bahamut.Cast(ActionId.FlareBreath, castSeconds: 0f, targetId: tank.GameObjectId);
        stage.Kill(Rules.BreathVictims(stage.Positions(), (int)Tank, Flat2(bahamut.Position)), "被火光吐息掃到");
    }

    public void CastFlatten() => bahamut?.Cast(ActionId.Flatten, castSeconds: 4f, targetId: stage.Member(Tank)?.GameObjectId);

    private SimEnemy? Model(UcobBoss boss) => boss switch
    {
        UcobBoss.Bahamut => bahamut,
        UcobBoss.Nael => Nael.Model,
        _ => twintania,
    };

    private void Mark(uint icon, IEnumerable<PartyRole> targets)
    {
        foreach (var role in targets) stage.Member(role)?.AttachLockonVfx(icon, persistent: false);
    }

    private void CastOnEach(uint action, IEnumerable<PartyRole> targets)
    {
        foreach (var role in targets)
            if (stage.At(role) is { } at)
                stage.CastFrom(at, at, action, onto: stage.Member(role));
    }
}
