using System.Collections.Generic;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Party;
using AnoMech.Core.SimObjects;
using Dalamud.Game.Text;
using Dalamud.Game.Text.SeStringHandling;
using FFXIVClientStructs.FFXIV.Client.Game;
using static AnoMech.Scenarios.Uwu.UwuConstants;

namespace AnoMech.Scenarios.Uwu.UltimatePredation;

public unsafe partial class UltimatePredationScenario
{
    private void Ifrit()
    {
        world.Events.Add(12.03f, () => ifrit?.SetPosition(state.IfritPlacement));

        world.Events.Add(12.28f, () =>
        {
            ifrit?.SetVisible(true);
            ifrit?.PlayActionTimeline(ActionTimelineId.WarpEnd);
        });

        world.Events.Add(17.52f, () => ifrit?.NativeCast(
            ActionId.CrimsonCyclone,
            ActionType.Action,
            0f,
            2.7f,
            false,
            targetId: ifrit.GameObjectId
            ));

        IReadOnlyList<SimCharacter> crimsonCycloneSnapshot = null!;
        world.Events.Add(20.22f, () => crimsonCycloneSnapshot = party.Find.InsideActionAoe(ActionId.CrimsonCyclone, ifrit!.Placement()));

        world.Events.Add(20.43f, () => ifrit?.NativeActionEffect(
            ActionId.CrimsonCyclone,
            2.1f,
            (ushort)ActionId.CrimsonCyclone,
            0,
            ActionType.Action,
            0,
            animationTargetId: ifrit.GameObjectId
            ));

        world.Events.Add(20.69f, () => ResolveSnapshot(crimsonCycloneSnapshot, "Crimson Cyclone"));

        CrimsonCycloneAwaken(Geometry.CrimsonCycloneAwakenPlacements[0], 11);
        CrimsonCycloneAwaken(Geometry.CrimsonCycloneAwakenPlacements[1], 12);
    }

    private void IfritPost()
    {
        var dpsRole = state.Rng.NextDpsRole();
        var dps = party.Get(dpsRole);

        var ot = party.Get(PartyRole.OffTank);

        world.Events.Add(36.74f, () => ifrit?.SetPosition(
             new Placement(
                 new Vector3(0f, 0f, -19.5f),
                 0
             )));

        world.Events.Add(36.99f, () => ifrit?.PlayActionTimeline(ActionTimelineId.WarpEnd));

        world.Events.Add(39.03f, () => ifrit?.NativeCast(
            ActionId.EruptionIfrit,
            ActionType.Action,
            0f,
            2.2f,
            false,
            targetId: ifrit.GameObjectId
            ));

        Eruption(39.03f, 42.05f, 11);
        Eruption(41.13f, 43.94f, 9);

        world.Events.Add(41.59f, () => ifrit?.NativeActionEffect(
            ActionId.EruptionIfrit,
            2.4f,
            (ushort)ActionId.EruptionIfrit,
            0,
            ActionType.Action,
            0,
            animationTargetId: ifrit.GameObjectId
            ));

        Eruption(43.02f, 46.15f, 11);
        Eruption(45.15f, 48.13f, 9);

        // TODO: Actual Infernal Fetters logic
        world.Events.Add(46.94f, () => world.Tether(dps, ot, TetherId.InfernalFetters, 21, StatusId.InfernalFetters));

        // Infernal Fetters VFX is handled by dummies[11] and dummies[12]
        world.Events.Add(47.19f, () =>
        {
            dummies[11]?.NativeActionEffect(
                ActionId.InfernalFetters,
                0.6f,
                (ushort)ActionId.InfernalFetters,
                0,
                ActionType.Action,
                0,
                animationTargetId: dps!.GameObjectId
                );

            dummies[12]?.NativeActionEffect(
                ActionId.InfernalFetters,
                0.6f,
                (ushort)ActionId.InfernalFetters,
                0,
                ActionType.Action,
                0,
                animationTargetId: ot!.GameObjectId
                );
        });

        world.Events.Add(49.05f, () => ifrit?.PlayActionTimeline(ActionTimelineId.WarpStart));
    }

    private void RadiantPlume(Vector3 position, int dummyIndex)
    {
        world.Events.Add(49.05f, () => dummies[dummyIndex]?.NativeCast(
            ActionId.RadiantPlumePuddle,
            ActionType.Action,
            0f,
            3.7f,
            false,
            rotation: float.Pi,
            position: position
            ));

        IReadOnlyList<SimCharacter> radiantPlumeSnapshot = null!;
        world.Events.Add(52.75f, () => radiantPlumeSnapshot = party.Find.InsideActionAoe(ActionId.RadiantPlumePuddle, new(position, 0)));

        world.Events.Add(52.95f, () => dummies[dummyIndex]?.NativeActionEffect(
            ActionId.RadiantPlumePuddle,
            0.1f,
            (ushort)ActionId.RadiantPlumePuddle,
            0,
            ActionType.Action,
            0,
            position: position
            ));

        world.Events.Add(53.61f, () => ResolveSnapshot(radiantPlumeSnapshot, "Radiant Plume"));
    }

    private void CrimsonCycloneAwaken(Placement placement, int dummyIndex)
    {
        IReadOnlyList<SimCharacter> crimsonCycloneAwakenSnapshot = null!;
        world.Events.Add(22.48f, () =>
        {
            var dummy = dummies[dummyIndex];

            dummy?.SetPosition(placement);

            dummy?.NativeActionEffect(
                ActionId.CrimsonCycloneAwaken,
                2.1f,
                (ushort)ActionId.CrimsonCycloneAwaken,
                0,
                ActionType.Action,
                0,
                animationTargetId: dummy.GameObjectId
                );

            crimsonCycloneAwakenSnapshot = party.Find.InsideActionAoe(ActionId.CrimsonCycloneAwaken, dummy!.Placement());
        });

        world.Events.Add(22.95f, () => ResolveSnapshot(crimsonCycloneAwakenSnapshot, "Crimson Cyclone (Awaken)"));
    }

    private void Eruption(float castOffset, float effectOffset, int dummyStartIndex)
    {
        var position1 = Vector3.Zero;
        var position2 = Vector3.Zero;

        world.Events.Add(castOffset, () =>
        {
            var baits = party.Find.FarestN(ifrit!.Position, 2);

            position1 = baits[0].Position;
            position2 = baits[1].Position;

            dummies[dummyStartIndex]?.NativeCast(
                ActionId.EruptionPuddle,
                ActionType.Action,
                0f,
                2.7f,
                false,
                rotation: float.Pi,
                position: position1
                );

            dummies[dummyStartIndex + 1]?.NativeCast(
                ActionId.EruptionPuddle,
                ActionType.Action,
                0f,
                2.7f,
                false,
                rotation: float.Pi,
                position: position2
                );
        });

        IReadOnlyList<SimCharacter> eruptionSnapshot1 = null!;
        IReadOnlyList<SimCharacter> eruptionSnapshot2 = null!;
        world.Events.Add(castOffset + 2.7f, () =>
        {
            eruptionSnapshot1 = party.Find.InsideActionAoe(ActionId.EruptionPuddle, new(position1, 0));
            eruptionSnapshot2 = party.Find.InsideActionAoe(ActionId.EruptionPuddle, new(position2, 0));
        });

        world.Events.Add(effectOffset, () =>
        {
            dummies[dummyStartIndex]?.NativeActionEffect(
                ActionId.EruptionPuddle,
                0.1f,
                (ushort)ActionId.EruptionPuddle,
                0,
                ActionType.Action,
                0,
                rotation: 0,
                position: position1
                );

            dummies[dummyStartIndex + 1]?.NativeActionEffect(
                ActionId.EruptionPuddle,
                0.1f,
                (ushort)ActionId.EruptionPuddle,
                0,
                ActionType.Action,
                0,
                rotation: 0,
                position: position2
                );
        });

        world.Events.Add(effectOffset + 0.66f, () =>
        {
            ResolveSnapshot(eruptionSnapshot1, "Eruption");
            ResolveSnapshot(eruptionSnapshot2, "Eruption");
        });
    }
}
