using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Party;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.Ucob.UcobConstants;
using static AnoMech.Scenarios.Ucob.UcobRules;
using Rules = AnoMech.Scenarios.Ucob.P2.UcobP2Rules;

namespace AnoMech.Scenarios.Ucob.P2;

// The five dragons on the fence: ice, fire, lightning, Doom and the circles that lift it, then their dives.
public sealed class UcobP2Dragons(UcobStage stage, UcobCooldowns cooldowns, UcobP2State state)
{
    public static readonly IReadOnlyList<uint> BaseIds =
        [BNpcBaseId.Firehorn, BNpcBaseId.Iceclaw, BNpcBaseId.Thunderwing, BNpcBaseId.TailOfDarkness, BNpcBaseId.FangOfLight];
    public static readonly IReadOnlyList<uint> NameIds =
        [BNpcNameId.Firehorn, BNpcNameId.Iceclaw, BNpcNameId.Thunderwing, BNpcNameId.TailOfDarkness, BNpcNameId.FangOfLight];

    private readonly SimEnemy?[] models = new SimEnemy?[5];
    private readonly Vector2[] aims = new Vector2[3];
    private readonly Dictionary<PartyRole, float> doomed = [];
    private readonly List<(Vector2 At, SimEventObject? Model)> circles = [];
    private SimTether? tether;

    public void Appear()
    {
        foreach (var (spot, dragon) in state.Dragons)
            models[(int)dragon] = stage.Spawn(BaseIds[(int)dragon], NameIds[(int)dragon], Rules.DragonSpot(spot), Vector2.Zero);
    }

    // Each flies off once its own dive is over.
    public void Leave(int dive)
    {
        foreach (var (_, model, _) in Divers(dive)) model?.Despawn();
    }

    public void Tick(float delta, Vector2?[] positions)
    {
        foreach (var circle in circles.ToList())
        {
            // Whoever steps in uses it up, doomed or not.
            var inside = Within(positions, circle.At, Rules.CleanseRadius).Select(i => (PartyRole)i).ToList();
            if (inside.Count == 0) continue;
            var role = inside.OrderByDescending(doomed.ContainsKey).First();
            circle.Model?.Despawn();
            circles.Remove(circle);
            if (doomed.Remove(role)) stage.Member(role)?.RemoveStatus(StatusId.Doom);
        }
        foreach (var role in doomed.Keys.ToList())
            if ((doomed[role] -= delta) <= 0f)
            {
                doomed.Remove(role);
                stage.Kill([(int)role], "死亡宣告歸零：沒有踩到救世之翼");
            }
    }

    // Joining part-way through: these players still carry the fire they took a moment before.
    public void Burn(IEnumerable<PartyRole> roles, float seconds)
    {
        foreach (var role in roles) stage.Member(role)?.AddStatus(StatusId.Firescorched, seconds);
    }

    // An iceball meant for someone who has died flies to the next in line.
    public void ShootIce(int shot)
    {
        var onto = state.IceOrder.Skip(shot).Concat(state.IceOrder).FirstOrDefault(role => stage.At(role) != null);
        if (stage.At(onto) == null) return;
        Shoot(UcobDragon.Iceclaw, ActionId.Iceball, onto);
        Element(onto, StatusId.Icebitten, cancelledBy: StatusId.Firescorched, "帶著冰屬性又被冰球打中");
    }

    public void TetherFire(int round) => tether = stage.World.Tether(models[(int)UcobDragon.Firehorn], stage.Member(state.FireTargets[round]), TetherId.Fireball);

    public void ShootFire(int round)
    {
        tether?.Despawn();
        var target = state.FireTargets[round];
        if (stage.At(target) is not { } at) return;
        Shoot(UcobDragon.Firehorn, ActionId.DragonFireball, target);
        foreach (var hit in Within(stage.Positions(), at, Rules.FireRadius))
            Element((PartyRole)hit, StatusId.Firescorched, cancelledBy: StatusId.Icebitten, "帶著火屬性又被火球打中");
    }

    private void Element(PartyRole role, ushort status, ushort cancelledBy, string doubled)
    {
        var member = stage.Member(role);
        if (member == null) return;
        if (member.HasStatus(status)) member.Die(doubled);
        else if (member.HasStatus(cancelledBy)) member.RemoveStatus(cancelledBy);
        else member.AddStatus(status, Rules.FireIceSeconds);
    }

    public void CastLightning() => models[(int)UcobDragon.Thunderwing]?.Cast(ActionId.ChainLightning, castSeconds: 0f);

    public void MarkLightning(int round)
    {
        foreach (var role in state.Lightning[round]) stage.Member(role)?.AddStatus(StatusId.Thunderstruck, Rules.LightningSeconds);
    }

    public void StrikeLightning(int round)
    {
        var positions = stage.Positions();
        foreach (var role in state.Lightning[round])
            if (positions[(int)role] is { } at)
                stage.CastFrom(at, at, ActionId.ChainLightningHit);
        stage.Kill(Overlapped(positions, state.Lightning[round].Select(role => (int)role), Rules.LightningRadius), "雷翼點名沒有離開人群");
    }

    public void CastDeathstorm() => models[(int)UcobDragon.TailOfDarkness]?.Cast(ActionId.Deathstorm, castSeconds: 0f);

    public void Doom(int round)
    {
        foreach (var (role, seconds) in state.Dooms[round].Zip(Rules.DoomSeconds))
        {
            if (stage.At(role) == null) continue;
            doomed[role] = seconds;
            stage.Member(role)?.AddStatus(StatusId.Doom, seconds);
        }
    }

    public void DropWhite(int circle)
    {
        var baiter = stage.At(state.WhiteBaits[circle]) ?? Vector2.Zero;
        state.Whites[circle] = baiter;
        UcobStage.CastBar(models[(int)UcobDragon.FangOfLight], ActionId.WingsOfSalvation, 3f, at: baiter);
    }

    public void LandWhite(int circle)
    {
        var at = state.Whites[circle];
        stage.Kill(Within(stage.Positions(), at, Rules.WingsRadius), "救世之翼落下時還站在圈裡");
        circles.Add((at, stage.Object(EObjId.Salvation, at)));
    }

    public void MarkDiver(int dive) => stage.Member(state.Divers[dive])?.AttachLockonVfx(LockonId.Cauterize, persistent: false);

    // Two dragons go for the first diver, one for the second and two for the third.
    private IEnumerable<(Vector2 From, SimEnemy? Model, uint Action)> Divers(int dive)
        => (dive switch { 0 => state.Dragons.Take(2), 1 => state.Dragons.Skip(2).Take(1), _ => state.Dragons.Skip(3) })
            .Select(d => (Rules.DragonSpot(d.Spot), models[(int)d.Dragon], ActionId.Cauterize + (uint)d.Dragon));

    // The line follows its target long after the marker is gone, in a real log until 0.3s before the dragon starts its cast.
    public void AimDive(int dive) => aims[dive] = stage.At(state.Divers[dive]) ?? Vector2.Zero;

    public void CastDive(int dive)
    {
        foreach (var (from, model, action) in Divers(dive))
        {
            model?.SetPosition(new Placement(UcobStage.Flat3(from), UcobStage.Facing(from, aims[dive])));
            UcobStage.CastBar(model, action, 4f);
        }
    }

    public void LandDive(int dive)
    {
        var positions = stage.Positions();
        var hit = new HashSet<int>();
        foreach (var (from, _, _) in Divers(dive))
            foreach (var victim in InLane(positions, from, Vector2.Normalize(aims[dive] - from), Rules.LaneLength, Rules.LaneHalfWidth))
                if (hit.Add(victim) && cooldowns.TankLbUp && !cooldowns.Braced((PartyRole)victim))
                    (stage.Member((PartyRole)victim) as ISimPartyMember)?.Knockback(UcobStage.Flat3(from), Rules.LaneKnockback);
        cooldowns.KillUnlessShielded(hit, dive == 2 && state.Strat == UcobStrat.Minto ? "小龍俯衝落地時沒有坦克極限技" : "被小龍俯衝撞到");
    }

    private void Shoot(UcobDragon dragon, uint action, PartyRole target)
        => models[(int)dragon]?.Cast(action, castSeconds: 0f, targetId: stage.Member(target)?.GameObjectId);
}
