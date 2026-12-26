using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Party;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.Ucob.UcobConstants;

namespace AnoMech.Scenarios.Ucob.P1;

// Generate's orbs. Each hangs on the boss, then flies at its marked player and bursts on the first
// player it touches: contained inside a neurolink, a wipe anywhere else.
public sealed class UcobOrbs(SimWorld world, IReadOnlyList<Vector2> neurolinks)
{
    private const float BurstShowsFor = 1f;

    private sealed class Orb(SimEnemy model, PartyRole target)
    {
        public readonly SimEnemy Model = model;
        public readonly PartyRole Target = target;
        public float Age;
        public float? BurstAt;
    }

    private readonly List<Orb> live = [];

    public void Spawn(Vector2 at, IEnumerable<PartyRole> targets)
    {
        foreach (var target in targets)
            if (world.SpawnEnemy(new EnemySpawnConfig(
                    BNpcBaseId: BNpcBaseId.Oviform, Level: Level, EnemyList: EnemyListMode.Never,
                    Placement: new Placement(new Vector3(at.X, 0f, at.Y), 0f))) is { } model)
                live.Add(new Orb(model, target));
    }

    public void Tick(float delta, Vector2?[] positions)
    {
        foreach (var orb in live.ToList())
        {
            var before = orb.Age;
            orb.Age += delta;
            if (orb.BurstAt is { } burst)
            {
                if (orb.Age < burst + BurstShowsFor) continue;
                orb.Model.Despawn();
                live.Remove(orb);
                continue;
            }
            if (before < UcobP1Rules.OrbWait && orb.Age >= UcobP1Rules.OrbWait)
                orb.Model.SetTarget(world.Party.Get(orb.Target), speed: UcobP1Rules.OrbSpeed, stopDistance: 0.5f);
            if (orb.Age < UcobP1Rules.OrbWait) continue;

            var at = new Vector2(orb.Model.Position.X, orb.Model.Position.Z);
            var touchedBy = UcobP1Rules.OrbTouchedBy(positions, at);
            // With its target dead there is nobody left to carry it into a neurolink.
            if (touchedBy < 0 && positions[(int)orb.Target] != null) continue;
            orb.BurstAt = orb.Age;
            Burst(orb.Model, at, touchedBy, positions);
        }
    }

    private void Burst(SimEnemy model, Vector2 at, int touchedBy, Vector2?[] positions)
    {
        model.Follow();
        if (touchedBy < 0 || !UcobP1Rules.InNeurolink(positions[touchedBy]!.Value, neurolinks))
        {
            model.Cast(ActionId.DeepHatch, castSeconds: 0f);
            world.Party.WipeAllPlayers("黑球在拘束裝置外爆炸");
            return;
        }
        model.Cast(ActionId.Hatch, castSeconds: 0f);
        var carrier = world.Party.Get((PartyRole)touchedBy);
        foreach (var victim in UcobP1Rules.OrbVictims(positions, at, touchedBy, carrier?.HasStatus(StatusId.ManaHypersensitivity) == true))
            world.Party.Get((PartyRole)victim)?.Die(victim == touchedBy ? "帶著魔力過敏又引爆黑球" : "被黑球波及");
        if (carrier.IsAlive()) carrier!.AddStatus(StatusId.ManaHypersensitivity, UcobP1Rules.HypersensitivitySeconds);
    }
}
