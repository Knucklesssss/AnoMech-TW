using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Party;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.Ucob.UcobConstants;

namespace AnoMech.Scenarios.Ucob;

// The party, the bosses and the invisible casters every phase is played with.
public sealed class UcobStage(SimWorld world)
{
    private sealed class Helper(SimEnemy model)
    {
        public readonly SimEnemy Model = model;
        public float FreeAt;
    }

    private const int HelperCount = 24;

    private readonly List<Helper> helpers = [];
    private float now;

    public SimWorld World => world;

    public void Tick(float delta) => now += delta;

    public SimCharacter? Member(PartyRole role) => world.Party.Get(role);

    public Vector2? At(PartyRole role) => Member(role) is { } m && m.IsAlive() ? Flat2(m.Position) : null;

    public Vector2?[] Positions() => Enumerable.Range(0, 8).Select(i => At((PartyRole)i)).ToArray();

    public void Kill(IEnumerable<int> victims, string cause)
    {
        foreach (var victim in victims) Member((PartyRole)victim)?.Die(cause);
    }

    public void KnockEveryoneBack(float distance)
    {
        foreach (var hit in UcobRules.Living(Positions()))
            (Member((PartyRole)hit) as ISimPartyMember)?.Knockback(Vector3.Zero, distance);
    }

    // Opens every scenario.
    public void Place(Func<PartyRole, Vector2> spot, Vector2 facing)
    {
        foreach (var role in Enum.GetValues<PartyRole>())
            Member(role)?.SetPosition(new Placement(Flat3(spot(role)), Facing(spot(role), facing)));
        Ready(BNpcBaseId.Helper, HelperCount);
    }

    // Brings invisible casters on ahead of time, to be moved wherever one is needed: nothing shows of a cast that
    // runs on the frame its caster appears.
    public void Ready(uint caster, int count)
    {
        for (var i = 0; i < count; i++) AddHelper(caster);
    }

    public SimEnemy? Spawn(uint baseId, uint nameId, Vector2 at, Vector2 facing, bool targetable = false,
        EnemyListMode list = EnemyListMode.Never, bool visible = true)
        => world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: baseId, NameId: nameId, Level: Level, Targetable: targetable, EnemyList: list, IsVisible: visible,
            Placement: new Placement(Flat3(at), Facing(at, facing))));

    public SimEventObject? Object(uint id, Vector2 at, ushort state = 0)
        => world.SpawnEventObject(new EventObjectSpawnConfig
        {
            EObjId = id,
            Placement = new Placement(Flat3(at), 0f),
            TargetableStatus = 5,
            TimelineState = state,
        });

    // From an invisible caster; the client draws the ground marker of a cast that has one. An action whose timeline is
    // "mon_sp/[SKL_ID]/..." shows only from a caster with the right skeleton, which the plain helper has not.
    public void CastFrom(Vector2 at, Vector2 toward, uint action, float seconds = 0f, SimCharacter? onto = null,
        uint caster = BNpcBaseId.Helper)
    {
        var free = helpers.Where(h => h.Model.BNpcBaseId == caster && h.FreeAt <= now).MinBy(h => h.FreeAt);
        if ((free ?? AddHelper(caster)) is not { } helper) return;
        helper.FreeAt = now + seconds + 1.5f;
        helper.Model.SetPosition(new Placement(Flat3(at), Facing(at, toward)));
        CastBar(helper.Model, action, seconds, onto);
    }

    // Takes effect `seconds` from now. In a real log every bar is full 0.3s before that.
    public static void CastBar(SimEnemy? caster, uint action, float seconds, SimCharacter? onto = null, Vector2? at = null)
    {
        var lag = seconds > 0f ? 0.3f : 0f;
        caster?.Cast(action, targetLocation: at is { } spot ? Flat3(spot) : null, castSeconds: seconds - lag, targetId: onto?.GameObjectId, fireDelay: lag);
    }

    private Helper? AddHelper(uint caster)
    {
        if (world.SpawnEnemy(new EnemySpawnConfig(
                BNpcBaseId: caster, Level: 1, EnemyList: EnemyListMode.Never, IsVisible: false)) is not { } model) return null;
        var helper = new Helper(model);
        helpers.Add(helper);
        return helper;
    }

    public static float Facing(Vector2 from, Vector2 to) => MathF.Atan2(to.X - from.X, to.Y - from.Y);

    public static Vector2 Flat2(Vector3 v) => new(v.X, v.Z);

    public static Vector3 Flat3(Vector2 v) => new(v.X, 0f, v.Y);
}
