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
    private void Ultima()
    {
        world.Events.Add(2.50f, () => ultima?.NativeCast(
            ActionId.UltimatePredation,
            ActionType.Action,
            0f,
            2.7f,
            false,
            targetId: ultima.GameObjectId
            ));

        world.Events.Add(5.45f, () => ultima?.NativeActionEffect(
            ActionId.UltimatePredation,
            4.5f,
            (ushort)ActionId.UltimatePredation,
            0,
            ActionType.Action,
            0,
            animationTargetId: ultima.GameObjectId
            ));

        world.Events.Add(10.05f, () =>
        {
            ultima?.SetTargetable(false);
            ultima?.PlayActionTimeline(ActionTimelineId.WarpStart);
        });

        world.Events.Add(12.03f, () => ultima?.SetPosition(state.UltimaPlacement));

        world.Events.Add(12.28f, () => ultima?.PlayActionTimeline(ActionTimelineId.WarpEnd));

        IReadOnlyList<SimCharacter> ceruleumVentSnapshot = null!;
        world.Events.Add(22.28f, () =>
        {
            ultima?.NativeActionEffect(
                ActionId.CeruleumVent,
                2.1f,
                (ushort)ActionId.CeruleumVent,
                0,
                ActionType.Action,
                0,
                animationTargetId: ultima.GameObjectId
                );

            ceruleumVentSnapshot = party.Find.InsideActionAoe(ActionId.CeruleumVent, ultima!.Placement());
        });

        world.Events.Add(22.94f, () =>
        {
            foreach (var character in ceruleumVentSnapshot)
            {
                character.Die("Ceruleum Vent");
            }
        });

        world.Events.Add(25.50f, () => ultima?.PlayActionTimeline(ActionTimelineId.WarpStart));
    }

    private void UltimaPost()
    {
        var mt = party.Get(PartyRole.MainTank);
        var ot = party.Get(PartyRole.OffTank);

        world.Events.Add(27.45f, () => ultima?.SetPosition(
             new Placement(
                 new Vector3(0f, 0f, 0f),
                 0
             )));

        world.Events.Add(27.70f, () => ultima?.PlayActionTimeline(ActionTimelineId.WarpEnd));

        world.Events.Add(29.77f, () =>
        {
            ultima?.SetTargetable(true);
            ultima?.SetTarget(mt);
        });

        world.Events.Add(32.92f, () => ultima?.NativeCast(
            ActionId.PostUltimatePredation2,
            ActionType.Action,
            0f,
            1.7f,
            false,
            targetId: ultima.GameObjectId
            ));

        world.Events.Add(34.77f, () => ultima?.NativeActionEffect(
            ActionId.PostUltimatePredation2,
            2.1f,
            (ushort)ActionId.PostUltimatePredation2,
            0,
            ActionType.Action,
            0,
            animationTargetId: ultima.GameObjectId
            ));

        world.Events.Add(43.94f, () => ultima?.NativeCast(
            ActionId.PostUltimatePredation3,
            ActionType.Action,
            0f,
            1.7f,
            false,
            targetId: ultima.GameObjectId
            ));

        world.Events.Add(45.90f, () => ultima?.NativeActionEffect(
            ActionId.PostUltimatePredation3,
            2.1f,
            (ushort)ActionId.PostUltimatePredation3,
            0,
            ActionType.Action,
            0,
            animationTargetId: ultima.GameObjectId
            ));

        world.Events.Add(49.05f, () => ultima?.NativeCast(
            ActionId.RadiantPlumeUltima,
            ActionType.Action,
            0f,
            2.9f,
            false,
            targetId: ultima.GameObjectId
            ));

        for (int i = 0; i < Geometry.UltimaRadiantPlumePositions.Length; i++)
        {
            RadiantPlume(Geometry.UltimaRadiantPlumePositions[i], 5 + i);
        }

        world.Events.Add(52.20f, () => ultima?.NativeActionEffect(
            ActionId.RadiantPlumeUltima,
            2.1f,
            (ushort)ActionId.RadiantPlumeUltima,
            0,
            ActionType.Action,
            0,
            animationTargetId: ultima.GameObjectId
            ));

        world.Events.Add(55.09f, () =>
        {
            var bait = party.GetRandom();
            ultima?.Face(bait);

            ultima?.NativeCast(
                ActionId.LandslideUltima,
                ActionType.Action,
                0f,
                1.9f,
                false,
                targetId: ultima.GameObjectId
                );
        });

        Landslide(55.09f, 57.25f, 5, LandslideType.Ultima);

        world.Events.Add(57.25f, () => ultima?.NativeActionEffect(
            ActionId.LandslideUltima,
            2.1f,
            (ushort)ActionId.LandslideUltima,
            0,
            ActionType.Action,
            0,
            animationTargetId: ultima.GameObjectId
            ));

        world.Events.Add(60.37f, () => ultima?.NativeCast(
            ActionId.PostUltimatePredation1,
            ActionType.Action,
            0f,
            1.7f,
            false,
            targetId: ultima.GameObjectId
            ));

        world.Events.Add(62.29f, () => ultima?.NativeActionEffect(
            ActionId.PostUltimatePredation1,
            2.1f,
            (ushort)ActionId.PostUltimatePredation1,
            0,
            ActionType.Action,
            0,
            animationTargetId: ultima.GameObjectId
            ));

        world.Events.Add(64.38f, () => ultima?.NativeActionEffect(
            ActionId.ViscousAetheroplasmUltima,
            2.1f,
            (ushort)ActionId.ViscousAetheroplasmUltima,
            0,
            ActionType.Action,
            0,
            animationTargetId: mt!.GameObjectId
            ));

        world.Events.Add(65.34f, () => mt!.AddStatus(1532, 10));

        world.Events.Add(69, () =>
        {
            // TODO: Use a proper Enmity system for this
            Plugin.ChatGui.Print(new XivChatEntry
            {
                Type = XivChatType.SystemMessage,
                Message = new SeStringBuilder().AddText($"[AnoMech] {Name}：假設有 Tank Swap").Build(),
            });

            ultima?.SetTarget(ot);
        });

        world.Events.Add(73.64f, () => ultima?.NativeCast(
            ActionId.HomingLasers,
            ActionType.Action,
            0f,
            2.7f,
            false,
            targetId: mt!.GameObjectId
            ));

        // Viscous Aetheroplasm is handled by dummies[7]
        IReadOnlyList<SimCharacter> viscousAetheroplasm = null!;
        world.Events.Add(75.57f, () =>
        {
            dummies[7]?.NativeActionEffect(
                ActionId.ViscousAetheroplasmEffect,
                1.1f,
                (ushort)ActionId.ViscousAetheroplasmEffect,
                0,
                ActionType.Action,
                0,
                animationTargetId: mt!.GameObjectId
                );

            viscousAetheroplasm = party.Find.InsideActionAoe(ActionId.ViscousAetheroplasmEffect, new(mt!.Position, 0));
        });

        // TODO: Should do an invuln check
        world.Events.Add(76.07f, () => ResolveSnapshotTankbuster(viscousAetheroplasm, "Viscous Aetheroplasm"));

        IReadOnlyList<SimCharacter> homingLasersSnapshot = null!;
        world.Events.Add(76.34f, () => homingLasersSnapshot = party.Find.InsideActionAoe(ActionId.HomingLasers, new(mt!.Position, 0)));

        world.Events.Add(76.76f, () => ultima?.NativeActionEffect(
            ActionId.HomingLasers,
            2.1f,
            (ushort)ActionId.HomingLasers,
            0,
            ActionType.Action,
            0,
            animationTargetId: mt!.GameObjectId
            ));

        world.Events.Add(77.34f, () =>
        {
            // TODO: Use a proper Enmity system for this
            Plugin.ChatGui.Print(new XivChatEntry
            {
                Type = XivChatType.SystemMessage,
                Message = new SeStringBuilder().AddText($"[AnoMech] {Name}：假設有 Tank Swap").Build(),
            });

            ultima?.SetTarget(mt);
        });

        // TODO: Should do an invuln check
        world.Events.Add(79.22f, () => ResolveSnapshotTankbuster(homingLasersSnapshot, "Homing Lasers"));

        world.Events.Add(80.97f, () => ultima?.NativeCast(
            ActionId.UltimateAnnihilation,
            ActionType.Action,
            0f,
            2.7f,
            false,
            targetId: ultima.GameObjectId
            ));

        world.Events.Add(83.81f, () => ultima?.NativeActionEffect(
            ActionId.UltimateAnnihilation,
            4.5f,
            (ushort)ActionId.UltimateAnnihilation,
            0,
            ActionType.Action,
            0,
            animationTargetId: ultima.GameObjectId
            ));

        world.Events.Add(88.41f, () =>
        {
            ultima?.SetTargetable(false);
            ultima?.PlayActionTimeline(ActionTimelineId.WarpStart);
        });
    }
}
