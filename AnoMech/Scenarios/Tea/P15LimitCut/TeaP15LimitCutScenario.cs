using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.Tea.TeaConstants;
using Rules = AnoMech.Scenarios.Tea.P15LimitCut.TeaP15LimitCutRules;

namespace AnoMech.Scenarios.Tea.P15LimitCut;

public sealed class TeaP15LimitCutScenario : IScenario
{
    public string Name => "Limit Cut";
    public IPhase Phase => TeaZone.P15;
    public IReadOnlyList<IScenarioAi> AiStrats => [new TeaP15LimitCut1211Ai()];
    public void DrawSettings() => settingsWindow.Draw();

    private readonly TeaP15LimitCutSettingsWindow settingsWindow = new();

    private SimWorld world = null!;
    private SimParty party = null!;
    private TeaP15LimitCutState state = null!;
    private SimEnemy? chaser;
    private readonly SimEnemy?[] blasters = new SimEnemy?[2];

    public void Run(SimWorld worldParam, int? selectedAi)
    {
        world = worldParam;
        party = worldParam.Party;
        chaser = null;
        Array.Clear(blasters);
        state = new TeaP15LimitCutState(MultiplayerOverrides.Resolve(settingsWindow.Overrides), party.PlayerRole);
        ScenarioAiRunner.Run(AiStrats, selectedAi, state, world);

        world.Events.Add(0.5f, SpawnCruiseChaser);
        world.Events.Add(0.5f, SpawnBlastHelpers);
        world.Events.Add(3f, ShowLimitCutNumbers);
        world.Events.Add(5.1f, () => FireHawkBlaster(0));
        world.Events.Add(5.4f, PlaceMacroWaymarks);
        world.Events.Add(7.3f, () => FireHawkBlaster(1));
        world.Events.Add(9.5f, () => FireHawkBlaster(2));
        world.Events.Add(11.7f, () => FireHawkBlaster(3));
        world.Events.Add(11.3f, () => TeleportBehind(1));
        world.Events.Add(11.6f, () => chaser?.SetVisible(true));
        world.Events.Add(12.5f, () => AlphaSword(1));
        world.Events.Add(13.9f, () => FireHawkBlaster(4));
        world.Events.Add(14.0f, () => SuperBlasstyCharge(2));
        world.Events.Add(14.5f, () => chaser?.SetVisible(false));
        world.Events.Add(16.1f, () => FireHawkBlaster(5));
        world.Events.Add(16.0f, () => TeleportBehind(3));
        world.Events.Add(16.3f, () => chaser?.SetVisible(true));
        world.Events.Add(17.2f, () => AlphaSword(3));
        world.Events.Add(18.3f, () => FireHawkBlaster(6));
        world.Events.Add(18.7f, () => SuperBlasstyCharge(4));
        world.Events.Add(19.2f, () => chaser?.SetVisible(false));
        world.Events.Add(20.6f, () => FireHawkBlaster(7));
        world.Events.Add(20.7f, () => TeleportBehind(5));
        world.Events.Add(21.0f, () => chaser?.SetVisible(true));
        world.Events.Add(21.9f, () => AlphaSword(5));
        world.Events.Add(22.8f, () => FireHawkBlaster(8));
        world.Events.Add(23.4f, () => SuperBlasstyCharge(6));
        world.Events.Add(23.9f, () => chaser?.SetVisible(false));
        world.Events.Add(25.0f, () => FireHawkBlaster(9));
        world.Events.Add(25.3f, () => TeleportBehind(7));
        world.Events.Add(25.6f, () => chaser?.SetVisible(true));
        world.Events.Add(26.5f, () => AlphaSword(7));
        world.Events.Add(28.0f, () => SuperBlasstyCharge(8));
        world.Events.Add(28.5f, () => chaser?.SetVisible(false));
    }

    private void SpawnCruiseChaser()
    {
        chaser = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.CruiseChaser,
            NameId: BNpcNameId.CruiseChaser,
            Level: Level,
            Targetable: false,
            EnemyList: EnemyListMode.Always,
            IsVisible: false,
            Placement: new Placement(Vector3.Zero, MathF.PI)));
    }

    private void SpawnBlastHelpers()
    {
        for (var i = 0; i < blasters.Length; i++)
            blasters[i] = world.SpawnEnemy(new EnemySpawnConfig(
                BNpcBaseId: BNpcBaseId.Helper,
                NameId: BNpcNameId.CruiseChaser,
                Level: Level,
                Targetable: false,
                EnemyList: EnemyListMode.Never,
                IsVisible: false,
                Placement: new Placement(Vector3.Zero, 0f)));
    }

    // The icon asset expires on its own at the in-game time, so the sim does not track it.
    private void ShowLimitCutNumbers()
    {
        for (var number = 1; number <= 8; number++)
            Member(number)?.AttachLockonVfx(LockonId.LimitCut[number - 1], persistent: false);
    }

    private void PlaceMacroWaymarks()
    {
        WaymarkSlot[] slots = [WaymarkSlot.One, WaymarkSlot.A, WaymarkSlot.B, WaymarkSlot.C, WaymarkSlot.D];
        world.PlaceWaymarks(slots
            .Select((slot, i) => new Waymark(slot, Flat3(Rules.StepCenter(state.Pattern, Rules.MacroWaymarkSteps[i]))))
            .ToList());
    }

    private void FireHawkBlaster(int shot)
    {
        var centers = Rules.HawkCenters(state.Pattern, shot);
        for (var i = 0; i < centers.Count; i++)
        {
            var at = Flat3(centers[i]);
            blasters[i]?.SetPosition(new Placement(at, 0f));
            blasters[i]?.Cast(ActionId.HawkBlasterIntermission, targetLocation: at, castSeconds: 0f);
            // Gone by the time the stack reacts, so nobody is seen running into a live marker.
            world.SpawnOmen(OmenPath.Circle, new Placement(at, 0f), new Vector3(Rules.HawkRadius, 1f, Rules.HawkRadius), Rules.ReactionDelay);
        }
        foreach (var member in party.ActiveMembers().ToList())
            if (member.IsAlive() && Rules.IsHitByHawk(state.Pattern, shot, Flat2(member.Position)))
                member.Die("被鷹式破壞砲擊中");
    }

    // Lands behind the target's current facing, which is what makes facing matter.
    private void TeleportBehind(int number)
    {
        if (chaser == null || Member(number) is not { } target || !target.IsAlive()) return;
        var spot = Rules.ChaserTeleport(Flat2(target.Position), target.Rotation);
        chaser.SetPosition(new Placement(Flat3(spot), target.Rotation));
        chaser.PlayActionTimeline(TimelineId.ChaserWarpIn);
    }

    private void AlphaSword(int number)
    {
        if (chaser == null || Member(number) is not { } target || !target.IsAlive()) return;
        var apex = Flat2(chaser.Position);
        var rotation = chaser.Rotation;
        chaser.Cast(ActionId.AlphaSword, castSeconds: 0f, targetId: target.GameObjectId);
        world.SpawnOmen(OmenPath.Cone90, chaser.Placement(), new Vector3(Rules.AlphaSwordLength, 1f, Rules.AlphaSwordLength), 1f);
        ResolveCleave(target, p => Rules.InsideAlphaSword(apex, rotation, p), Rules.AlphaSwordKnockback, "阿爾法之劍");
    }

    private void SuperBlasstyCharge(int number)
    {
        if (chaser == null || Member(number) is not { } target || !target.IsAlive()) return;
        var origin = Flat2(chaser.Position);
        var rotation = Rules.FaceToward(origin, Flat2(target.Position));
        chaser.SetRotation(rotation);
        chaser.Cast(ActionId.SuperBlasstyCharge, castSeconds: 0f, targetId: target.GameObjectId);
        world.SpawnOmen(OmenPath.Rect, new Placement(Flat3(origin), rotation), new Vector3(Rules.BlasstyHalfWidth, 1f, Rules.BlasstyLength), 1f);
        ResolveCleave(target, p => Rules.InsideBlassty(origin, rotation, p), Rules.BlasstyKnockback, "超級摧毀者衝擊");
    }

    private void ResolveCleave(SimCharacter target, Func<Vector2, bool> inside, float knockback, string name)
    {
        var source = chaser!.Position;
        foreach (var member in party.ActiveMembers().ToList())
        {
            if (!member.IsAlive() || !inside(Flat2(member.Position))) continue;
            if (!ReferenceEquals(member, target))
            {
                member.Die($"被{name}波及");
                continue;
            }
            member.AddStatus(StatusId.PhysicalVulnerabilityUp, 10f);
            member.AddStatus(StatusId.MagicVulnerabilityUp, 10f);
            if (!ResistsKnockback(member))
                (member as ISimPartyMember)?.Knockback(source, knockback);
        }
    }

    private bool ResistsKnockback(SimCharacter member)
        => HasStatus(member, StatusId.ArmsLength) || HasStatus(member, StatusId.Surecast);

    private bool HasStatus(SimCharacter member, ushort statusId)
        => member.HasStatus(statusId) || (member is SimPlayer && world.Combat is { } combat && combat.HasJobStatus(statusId));

    private SimCharacter? Member(int number) => party.Get(state.Order[number - 1]);

    private static Vector2 Flat2(Vector3 v) => new(v.X, v.Z);

    private static Vector3 Flat3(Vector2 v) => new(v.X, 0f, v.Y);
}
