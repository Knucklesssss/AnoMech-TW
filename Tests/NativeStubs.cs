using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Geometry;
using AnoMech.Core.Game.Party;
using AnoMech.Core.SimObjects;

// Replace only the live game's characters and effects; AI, assignment and scheduler
// implementations are linked from production. Movement is optionally advanced at 6y/s,
// matching Movement.Tick with no animation lock.
namespace AnoMech.Core.SimObjects
{
    public sealed class SimWorld
    {
        public AnoMech.Core.Game.Ai.PracticePositions PracticePositions { get; } = new(
            new AnoMech.Core.Game.Ai.FilePracticePositionStore(() => throw new System.NotSupportedException("No position file in scenario regression tests.")));
        // 0 means no fence, so ArenaClamp leaves authored positions alone and the scenario
        // regression checks keep asserting the spots their strats actually author.
        public float ArenaRadius { get; set; }
        public SimParty Party { get; init; } = new();
        public AnoMech.Core.Combat.LocalCombatSession? Combat => null;
        internal AnoMech.Core.Combat.PracticeLimitBreakRuntime? LimitBreaks { get; set; }
        public List<(float Time, PartyRole Role)> LimitBreakPresses { get; } = [];
        public EventScheduler Events { get; } = new();
        public float Elapsed { get; private set; }
        public List<SimEnemy> Enemies { get; } = [];
        public List<RecordedCast> Casts { get; } = [];
        public List<string> UnseenCasts { get; } = [];
        public List<SimTether> Tethers { get; } = [];
        public ObstacleField Obstacles { get; } = new();
        public List<SimEventObject> EventObjects { get; } = [];
        public void EnforceArenaBoundary(float radius) => ArenaRadius = radius;
        public SimEventObject SpawnEventObject(EventObjectSpawnConfig config)
        {
            var spawned = new SimEventObject(config);
            EventObjects.Add(spawned);
            return spawned;
        }
        public SimTether Tether(SimEnemy? a, SimCharacter? b, ushort id) => Tether((SimCharacter?)null, b, id);
        // Only from the player to the enemy: a character draws one line, so of two that hang on a boss one is never seen.
        public SimTether Tether(PassableEnd a, SimEnemy? b, ushort id)
        {
            var tether = new SimTether(a.Initial, null, id, 0) { Anchor = b, HalfWidth = a.HalfWidth };
            Tethers.Add(tether);
            return tether;
        }
        public SimTether Tether(SimCharacter? a, SimCharacter? b, ushort id, float duration = 0f, ushort debuffStatusId = 0)
        {
            var tether = new SimTether(a, b, id, debuffStatusId);
            if (duration > 0 && debuffStatusId != 0)
            {
                a?.AddStatus(debuffStatusId, duration);
                b?.AddStatus(debuffStatusId, duration);
            }
            Tethers.Add(tether);
            return tether;
        }

        public SimEnemy SpawnEnemy(EnemySpawnConfig config)
        {
            var enemy = new SimEnemy(this, config, (uint)(100 + Enemies.Count));
            Enemies.Add(enemy);
            return enemy;
        }

        public void Tick(float dt)
        {
            Elapsed += dt;
            Events.Tick(dt);
            foreach (var member in Party.ActiveMembers()) member.TickMovement(dt, Obstacles);
            Party.TakeNetworkPoses();
            foreach (var enemy in Enemies) enemy.TickFollow(dt);
            foreach (var tether in Tethers) tether.Pass(this);
        }
    }

    public sealed record PassableEnd(SimCharacter? Initial, float HalfWidth);
    public static class End
    {
        public static PassableEnd Passable(SimCharacter? initial = null, float halfWidth = 0.5f) => new(initial, halfWidth);
    }

    // Bots in every slot unless one is given to a player.
    public sealed class SimParty(PartyRole? player = null)
    {
        public static SimParty Empty { get; } = new();
        public PartyRole PlayerRole { get; init; } = player ?? PartyRole.MainTank;
        private readonly SimCharacter[] members = Enumerable.Range(0, 8)
            .Select(i => (PartyRole)i == player ? new SimPlayer { GameObjectId = (uint)(i + 1) } : (SimCharacter)new SimPartyNpc { GameObjectId = (uint)(i + 1) }).ToArray();
        public void TakeNetworkPoses()
        {
            foreach (var member in members) member.Position = member.NetworkPose ?? member.Position;
        }
        public SimCharacter? Get(int role) => members[role];
        public SimCharacter? Get(PartyRole role) => Get((int)role);
        public const ushort InvulnStatusId = 409;
        public void GiveInvuln(PartyRole role, float seconds = 10f) => Get(role)?.AddStatus(InvulnStatusId, seconds);
        public void WipeAllPlayers(string cause)
        {
            foreach (var member in members) member.Die(cause);
        }
        public IEnumerable<SimCharacter> ActiveMembers() => members.Where(member => member.IsAlive());
    }

    public interface ISimPartyMember
    {
        void Knockback(Vector3 source, float distance);
    }

    public sealed class EventObjectSpawnConfig
    {
        public uint EObjId { get; init; }
        public Placement Placement { get; init; }
        public byte TargetableStatus { get; init; }
        public ushort TimelineState { get; init; }
    }

    public sealed class SimEventObject(EventObjectSpawnConfig config)
    {
        public uint EObjId => config.EObjId;
        public Vector3 Position => config.Placement.Position;
        public bool Despawned { get; private set; }
        public void Despawn() => Despawned = true;
    }

    public sealed class SimPlayer : SimCharacter;
    public sealed class SimPartyNpc : SimCharacter;

    public class SimCharacter : IPositioned, ISimPartyMember
    {
        public Vector3 Position { get; set; }
        // Where another machine has it: replaces wherever this one would move it.
        public Vector3? NetworkPose { get; set; }
        public float Rotation => 0f;
        public List<uint> Lockons { get; } = [];
        public void AttachLockonVfx(uint id, float duration = 0f, bool persistent = true) => Lockons.Add(id);
        // Slides at Movement.Knockback's speed; the walk under way is dropped.
        public void Knockback(Vector3 source, float distance)
        {
            var away = Position - source;
            slide = Position + (away.LengthSquared() < 1e-6f ? Vector3.UnitZ : Vector3.Normalize(away)) * distance;
            destination = null;
        }
        private Vector3? slide;
        public void SetPosition(Placement placement)
        {
            Position = placement.Position;
            destination = null;
        }
        public uint GameObjectId { get; init; }
        public HashSet<ushort> Statuses { get; } = [];
        public Dictionary<ushort, int> StatusStacks { get; } = [];
        public bool SimulateMovement { get; set; }
        public string? DeathCause { get; private set; }
        private Vector3? destination;
        private readonly Dictionary<ushort, float> remaining = [];
        public bool HasStatus(ushort id) => Statuses.Contains(id);
        public void AddStatus(ushort id, float duration = 0, int stacks = 1)
        {
            Statuses.Add(id);
            if (duration > 0) remaining[id] = duration;
            StatusStacks[id] = StatusStacks.GetValueOrDefault(id) + stacks;
        }
        public TestStatus? FindStatus(ushort id) => Statuses.Contains(id) ? new(StatusStacks.GetValueOrDefault(id, 1)) : null;
        public sealed record TestStatus(int Stacks);
        public void RemoveStatus(ushort id) => Statuses.Remove(id);
        // As Game.Kill: an invulnerable member shrugs it off.
        public void Die(string cause)
        {
            if (!HasStatus(SimParty.InvulnStatusId)) DeathCause ??= cause;
        }
        public void MoveTo(Vector3 position)
        {
            if (SimulateMovement) destination = position;
            else Position = position;
        }
        public void TickMovement(float dt, ObstacleField obstacles)
        {
            foreach (var id in remaining.Keys.ToArray())
                if ((remaining[id] -= dt) <= 0f)
                {
                    remaining.Remove(id);
                    RemoveStatus(id);
                }
            if (slide is { } end)
            {
                var left = end - Position;
                if (left.Length() <= 25f * dt) { Position = end; slide = null; }
                else Position += Vector3.Normalize(left) * 25f * dt;
                return;
            }
            if (destination is not { } goal) return;
            var from = new Vector2(Position.X, Position.Z);
            var target = obstacles.ClampOutside(new Vector2(goal.X, goal.Z));
            var distance = Vector2.Distance(from, target);
            if (distance <= 6f * dt)
            {
                Position = new Vector3(target.X, goal.Y, target.Y);
                destination = null;
                return;
            }
            var next = from + obstacles.Steer(from, (target - from) / distance, distance) * 6f * dt;
            Position = new Vector3(next.X, Position.Y, next.Y);
        }
    }

    // An extension as in ISimPartyMember.cs, so production code may ask it of a missing member.
    public static class SimCharacterDeathExtensions
    {
        public static bool IsAlive(this SimCharacter? c) => c is { DeathCause: null };
    }

    public enum EnemyListMode { Never, Always, OnlyWhenVisible }
    public sealed record EnemySpawnConfig(uint BNpcBaseId, uint NameId = 0, int Level = 1,
        bool Targetable = false, EnemyListMode EnemyList = EnemyListMode.Always,
        bool IsVisible = true, Placement? Placement = null, uint? ModelCharaId = null,
        float? Scale = null, float? HitboxRadius = null);
    public sealed record RecordedCast(float Time, uint ActionId, Vector3 SourcePosition,
        ulong? TargetId, float CastSeconds, float FireDelay, SimEnemy Caster, float Rotation);

    public sealed class SimEnemy(SimWorld world, EnemySpawnConfig config, uint id)
    {
        public Vector3 Position { get; private set; } = config.Placement?.Position ?? default;
        private float rotation = config.Placement?.Rotation ?? 0f;
        // Its model takes some frames to load; until then the client shows nothing of what it casts.
        private readonly float loadedAt = world.Elapsed + 0.5f;
        private SimCharacter? followed;
        private float followSpeed, stopDistance, busy;
        public uint GameObjectId => id;
        public uint BNpcBaseId => config.BNpcBaseId;
        public bool Visible { get; private set; } = config.IsVisible;
        public bool Despawned { get; private set; }
        public List<uint> Timelines { get; } = [];
        public void SetVisible(bool visible) => Visible = visible;
        public bool Targetable { get; private set; } = config.Targetable;
        public void SetTargetable(bool targetable) => Targetable = targetable;
        public List<uint> Yells { get; } = [];
        public void Yell(uint npcYellId) => Yells.Add(npcYellId);
        public void PlayActionTimeline(uint id) => Timelines.Add(id);
        public void Despawn() => Despawned = true;
        public void Cast(uint actionId, Vector3? targetLocation = null, float castSeconds = 0f,
            ulong? targetId = null, float fireDelay = 0f)
        {
            busy = castSeconds > 0f ? castSeconds + fireDelay : 0.6f;
            if (world.Elapsed < loadedAt) world.UnseenCasts.Add($"{actionId} at {world.Elapsed:F2}");
            world.Casts.Add(new(world.Elapsed, actionId, Position, targetId, castSeconds, fireDelay, this, rotation));
        }
        public void Face(SimCharacter target) { }
        public void AddStatusParam(ushort statusId, int param) { }
        public void SetPosition(Placement placement) => (Position, rotation) = (placement.Position, placement.Rotation);
        public void Follow(SimCharacter? target = null, float speed = 6f, float? stopDistance = null)
        {
            followed = target;
            followSpeed = speed;
            this.stopDistance = stopDistance ?? 0f;
        }
        public void SetTarget(SimCharacter? target, bool follow = true, float speed = 6f, float? stopDistance = null)
        {
            if (follow) Follow(target, speed, stopDistance);
        }
        // As Movement.TickFollow: a cast holds the enemy still.
        public void TickFollow(float dt)
        {
            if ((busy -= dt) > 0f || followed is not { } target || !target.IsAlive()) return;
            var delta = target.Position - Position;
            if (delta.Length() > stopDistance) Position += Vector3.Normalize(delta) * (followSpeed * dt);
        }
    }

    public sealed class SimTether(SimCharacter? a, SimCharacter? b, ushort id, ushort status)
    {
        public SimCharacter? A => a;
        public SimCharacter? B => b;
        public SimEnemy? Anchor { get; init; }
        public float HalfWidth { get; init; }
        // As PassableEnd: whoever stands on the line between the anchor and the holder takes it over.
        public void Pass(SimWorld world)
        {
            if (!IsActive || Anchor == null || a is not { } holder || !holder.IsAlive()) return;
            var line = Anchor.Position - holder.Position;
            var length = line.Length();
            if (length < 0.01f) return;
            line /= length;
            a = world.Party.ActiveMembers()
                .Where(c => c != holder && !world.Tethers.Any(t => t.IsActive && t.TetherId == TetherId && t.A == c))
                .Select(c => (Member: c, Offset: c.Position - holder.Position))
                .Where(c => Vector3.Dot(c.Offset, line) is var ahead && ahead >= 0.1f && ahead <= length
                    && (c.Offset - line * ahead).Length() <= HalfWidth)
                .OrderBy(c => c.Offset.Length()).Select(c => c.Member).FirstOrDefault() ?? holder;
        }
        public ushort TetherId => id;
        public bool IsActive { get; private set; } = true;
        public bool Resolved { get; set; }
        public bool StretchGt(float distance) => a != null && b != null && Vector3.Distance(a.Position, b.Position) > distance;
        public bool StretchLt(float distance) => a != null && b != null && Vector3.Distance(a.Position, b.Position) < distance;
        public void Despawn()
        {
            IsActive = false;
            a?.RemoveStatus(status); b?.RemoveStatus(status);
        }
    }
}

namespace AnoMech.Core.Combat
{
    public sealed class LocalCombatSession
    {
        public bool Active => false;
        public bool HasJobStatus(ushort id) => false;
    }

    // One bar for the whole party. A tank's limit break is instant: Cast100ms is 0 in the client's sheet.
    internal sealed class PracticeLimitBreakRuntime(SimWorld world, Action<PartyRole, uint, Vector3?, SimCharacter?> onResolved) : IDisposable
    {
        public bool IsAvailable { get; private set; } = true;
        public void Dispose() => IsAvailable = false;
        public void TryStart(PartyRole role)
        {
            if (!IsAvailable || !world.Party.Get(role).IsAlive()) return;
            IsAvailable = false;
            world.LimitBreakPresses.Add((world.Elapsed, role));
            onResolved(role, 199, null, null);
        }
    }
}

namespace AnoMech.Scenarios.Top.P6AlphaOmega
{
    internal static class TopP6FullAi
    {
        internal static void StartLimitBreak(SimWorld world, PartyRole role, Vector3? groundLocation)
        {
            if (role != world.Party.PlayerRole && TopP6LimitBreakRules.AiMayPress(role)) world.LimitBreaks?.TryStart(role);
        }
    }
}

namespace AnoMech.Core.Game
{
    public enum WaymarkSlot { A, B, C, D, One, Two, Three, Four }
    public sealed record Waymark(WaymarkSlot Slot, Vector3 Offset);
    public sealed record WaymarkLayout(string Name, IReadOnlyList<Waymark> Markers);
    internal static class DutyName
    {
        public static string? ForTerritory(uint territoryId) => null;
    }
}

namespace AnoMech.Core
{
    public enum Sign { Attack1, Attack2, Attack3, Attack4, Attack5, Bind1, Bind2, Bind3, Ignore1, Ignore2, Triangle, Cross, Attack6, Square }
    public static class Markings
    {
        public static void ClearAll() { }
        public static void Set(Sign sign, uint id) { }
    }
    public static class ChatOutput
    {
        public static List<string> Lines { get; } = [];
        public static void Coach(string text) => Lines.Add(text);
    }
}

namespace AnoMech
{
    public static class Plugin
    {
        public static TestLog Log { get; } = new();
        public sealed class TestLog { public void Info(string text) { } public void Warning(string text) { } }
    }
}

namespace AnoMech.Scenarios.Top
{
    internal static class HandPlacedSigns
    {
        public static RoleList Reorder(AnoMech.Core.SimObjects.SimParty party, RoleList fallback,
            IReadOnlyList<(AnoMech.Core.Sign Sign, int Slot)> plan,
            IReadOnlyCollection<PartyRole> keepInPlace) =>
            throw new NotSupportedException("Live player signs are outside these tests.");
    }
}

namespace AnoMech.Scenarios.Top.P3HelloWorld
{
    public sealed class TopP3HelloWorldState
    {
        public const int SlotCount = 4;
        private readonly PartyRole[] roles = [PartyRole.CasterDps, PartyRole.MainTank,
            PartyRole.PhysRangedDps, PartyRole.RegenHealer, PartyRole.MeleeDpsB,
            PartyRole.ShieldHealer, PartyRole.OffTank, PartyRole.MeleeDpsA];
        public PartyRole At(int slot, int member) => roles[slot * 2 + member];
        public bool TransitionFirstArmsSouth { get; set; }
        public bool TransitionAutoMarkers { get; set; }
        public PartyRole[]? TransitionRoleOverride { get; set; }
        public PartyRole[] TransitionRoles => TransitionRoleOverride ?? roles;
    }
}
