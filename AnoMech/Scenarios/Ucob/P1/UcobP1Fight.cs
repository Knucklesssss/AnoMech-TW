using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Party;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.Ucob.UcobConstants;
using static AnoMech.Scenarios.Ucob.UcobStage;
using Rules = AnoMech.Scenarios.Ucob.P1.UcobP1Rules;

namespace AnoMech.Scenarios.Ucob.P1;

// Twintania and everything she does, shared by the three parts of P1. The scenarios hold the timelines.
public sealed class UcobP1Fight
{
    // Just past the tanks' distance, so the boss keeps still until its tank really moves it.
    private const float BossFollowDistance = 6.5f;

    private readonly UcobP1State state;
    private readonly SimParty party;
    private readonly List<Vector2> neurolinks = [];
    private readonly List<Vector2> twisterSpots = [];
    private readonly UcobStage stage;
    private readonly UcobPuddles hell;
    private readonly UcobTwisters twisters;
    private readonly UcobOrbs orbs;
    private SimEnemy? twintania;
    private int farShots;

    public UcobP1Fight(SimWorld world, UcobP1State state)
    {
        this.state = state;
        party = world.Party;
        stage = new UcobStage(world);
        hell = new UcobPuddles(stage, UcobPuddleKind.LiquidHell);
        twisters = new UcobTwisters(stage);
        orbs = new UcobOrbs(world, neurolinks);
    }

    // Run at 0s, not in the scenario's Run: entering the zone teleports the player to the spawn point after it.
    public void Begin(Vector2 boss, Func<PartyRole, Vector2> spot, params Vector2[] dropped)
    {
        stage.Place(spot, facing: boss);
        twintania = stage.Spawn(BNpcBaseId.Twintania, BNpcNameId.Twintania, boss, spot(state.CurrentTank),
            targetable: true, EnemyListMode.Always);
        foreach (var link in dropped)
        {
            neurolinks.Add(link);
            stage.Object(EObjId.Neurolink, link, state: 4);
        }
        ChaseTank();
    }

    public void Tick(float delta)
    {
        var positions = Positions();
        stage.Tick(delta);
        twisters.SetOffSteppedInto(positions);
        hell.Tick(delta, positions);
        orbs.Tick(delta, positions);
    }

    public void Plummet()
    {
        if (twintania == null || Tank() is not { } tank || !tank.IsAlive()) return;
        twintania.Face(tank);
        twintania.Cast(ActionId.Plummet, castSeconds: 0f, targetId: tank.GameObjectId);
        foreach (var victim in Rules.PlummetVictims(Positions(), Flat2(twintania.Position), Flat2(tank.Position), SlashingDown()))
            party.Get((PartyRole)victim)?.Die(((PartyRole)victim).IsTank() ? "帶著斬擊耐性降低吃到垂直下落" : "被垂直下落掃到");
    }

    public void CastTwister() => twintania?.Cast(ActionId.Twister, castSeconds: 2f);

    public void MarkTwisterSpots()
    {
        var positions = Positions();
        twisterSpots.Clear();
        twisterSpots.AddRange(Rules.TwisterTargets(state.TwisterOrder, positions).Select(i => positions[i]!.Value));
    }

    public void SpawnTwisters() => twisters.Spawn(twisterSpots);

    public void ClearTwisters() => twisters.Clear();

    public void MarkFireball() => party.Get(state.FireballTarget)?.AttachLockonVfx(LockonId.Fireball, persistent: false);

    public void ResolveFireball()
    {
        var target = party.Get(state.FireballTarget);
        if (twintania == null || target == null || !target.IsAlive()) return;
        twintania.Cast(ActionId.Fireball, castSeconds: 0f, targetId: target.GameObjectId);
        foreach (var victim in Rules.FireballVictims(Positions(), (int)state.FireballTarget))
            party.Get((PartyRole)victim)?.Die("火球分攤人數不足");
    }

    public void CastDeathSentence()
        => twintania?.Cast(ActionId.DeathSentence, castSeconds: 4f, targetId: Tank()?.GameObjectId);

    // Taunting is not simulated: the boss turns to the other tank on its own.
    public void ResolveDeathSentence()
    {
        if (Tank() is not { } tank || !tank.IsAlive()) return;
        tank.AddStatus(StatusId.SlashingResistanceDown, Rules.SlashingDownSeconds);
        var other = state.CurrentTank == PartyRole.MainTank ? PartyRole.OffTank : PartyRole.MainTank;
        if (!party.Get(other).IsAlive()) return;
        state.CurrentTank = other;
        ChaseTank();
    }

    // The orbs show on the boss as the cast starts, not when it ends.
    public void CastGenerate(IReadOnlyList<PartyRole> targets)
    {
        if (twintania == null) return;
        foreach (var role in targets) party.Get(role)?.AttachLockonVfx(LockonId.Generate, persistent: false);
        twintania.Cast(ActionId.Generate, castSeconds: 3f);
        orbs.Spawn(Flat2(twintania.Position), targets.Where(role => party.Get(role).IsAlive()));
    }

    public void ShootFar()
    {
        var order = state.FarHellOrders[farShots++ % state.FarHellOrders.Count];
        if (twintania != null) ShootHell(Rules.FarHellTarget(order, Positions(), Flat2(twintania.Position)));
    }

    public void ShootHellTarget() => ShootHell((int)state.HellTarget);

    private void ShootHell(int target)
    {
        if (target < 0 || Positions()[target] is not { } at) return;
        twintania?.Cast(ActionId.LiquidHell, targetLocation: Flat3(at), castSeconds: 0f);
        hell.Drop(at);
    }

    private SimCharacter? Tank() => party.Get(state.CurrentTank);

    private void ChaseTank() => twintania?.SetTarget(Tank(), stopDistance: BossFollowDistance);

    private Vector2?[] Positions() => stage.Positions();

    private bool[] SlashingDown()
        => Enumerable.Range(0, 8).Select(i => party.Get((PartyRole)i)?.HasStatus(StatusId.SlashingResistanceDown) == true).ToArray();
}
