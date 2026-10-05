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
    private void Garuda()
    {
        world.Events.Add(12.03f, () => garuda?.SetPosition(state.GarudaPlacement));

        world.Events.Add(12.28f, () =>
        {
            garuda?.SetVisible(true);
            garuda?.PlayActionTimeline(ActionTimelineId.WarpEnd);
        });

        world.Events.Add(17.52f, () => garuda?.NativeCast(
            ActionId.WickedWheelAwaken,
            ActionType.Action,
            0f,
            2.7f,
            false,
            targetId: garuda.GameObjectId
            ));

        IReadOnlyList<SimCharacter> wickedWheelSnapshot = null!;
        world.Events.Add(20.22f, () => wickedWheelSnapshot = party.Find.InsideActionAoe(ActionId.WickedWheelAwaken, garuda!.Placement()));

        world.Events.Add(20.43f, () => garuda?.NativeActionEffect(
            ActionId.WickedWheelAwaken,
            2.8f,
            (ushort)ActionId.WickedWheelAwaken,
            0,
            ActionType.Action,
            0,
            animationTargetId: garuda.GameObjectId
            ));

        world.Events.Add(21.53f, () => ResolveSnapshot(wickedWheelSnapshot, "Wicked Wheel"));

        // Wicked Tornado is handled by dummies[2]
        world.Events.Add(22.28f, () => dummies[2]?.SetPosition(garuda!.Placement()));

        IReadOnlyList<SimCharacter> wickedTornadoSnapshot = null!;
        world.Events.Add(22.48f, () =>
        {
            dummies[2]?.NativeActionEffect(
                ActionId.WickedTornado,
                2.1f,
                (ushort)ActionId.WickedTornado,
                0,
                ActionType.Action,
                0,
                animationTargetId: dummies[2]!.GameObjectId
                );

            wickedTornadoSnapshot = party.Find.InsideActionAoe(ActionId.WickedTornado, dummies[2]!.Placement(), size: 7); // 7 is ActionId.WickedWheelAwaken's EffectRange
        });

        world.Events.Add(22.98f, () => ResolveSnapshot(wickedTornadoSnapshot, "Wicked Tornado"));

        world.Events.Add(25.25f, () =>
        {
            garuda?.PlayActionTimeline(ActionTimelineId.WarpStart2);
            SetFeatherRainPositions();
        });

        FeatherRain(26.72f, 27.70f);
    }

    private void GarudaPost()
    {
        GarudaSister(new Placement(new Vector3(15, 0, 0), -90), BNpcNameId.Chirada);
        GarudaSister(new Placement(new Vector3(-15, 0, 0), 90), BNpcNameId.Suparna);

        world.Events.Add(64.38f, () =>
        {
            garuda?.SetPosition(
                new Placement(
                    new Vector3(0f, 0f, 0f),
                    0
                    ));

            garuda?.PlayActionTimeline(ActionTimelineId.WarpEnd);
        });

        world.Events.Add(68.61f, () => garuda?.NativeCast(
            ActionId.MistralShriek,
            ActionType.Action,
            0f,
            2.7f,
            false,
            targetId: garuda.GameObjectId
            ));

        world.Events.Add(71.57f, () => garuda?.NativeActionEffect(
            ActionId.MistralShriek,
            2.3f,
            (ushort)ActionId.MistralShriek,
            0,
            ActionType.Action,
            0,
            animationTargetId: garuda.GameObjectId
            ));

        // Technically these are for the Sisters. But adding it to their code section will duplicate the amount (10) that the actual fight uses (5), so it's kept here.
        world.Events.Add(72.49f, SetFeatherRainPositions);
        FeatherRain(73.91f, 74.87f); 

        // These are the proper Garuda Feather Rains
        world.Events.Add(76.04f, () =>
        {
            garuda?.PlayActionTimeline(ActionTimelineId.WarpStart2);
            SetFeatherRainPositions();
        });

        FeatherRain(77.46f, 78.41f);
    }

    private void SetFeatherRainPositions()
    {
        featherRainPositions.Clear();
        var players = RoleList.Random(party, 5);

        for (int i = 0; i < 5; i++)
        {
            featherRainPositions.Add(players.Get(i)!.Position);
        }
    }

    private void FeatherRain(float castOffset, float effectOffset)
    {
        world.Events.Add(castOffset, () =>
        {
            for (int i = 0; i < 5; i++)
            {
                var dummy = dummies[8 + i];

                dummy?.SetPosition(
                    new Placement(
                        featherRainPositions[i],
                        0
                        ));

                dummy?.NativeCast(
                    ActionId.FeatherRain,
                    ActionType.Action,
                    0f,
                    0.7f,
                    false
                    );
            }
        });

        var featherRainSnapshots = new List<IReadOnlyList<SimCharacter>>();
        world.Events.Add(castOffset + 0.7f, () =>
        {
            for (int i = 0; i < 5; i++)
            {
                var dummy = dummies[8 + i];
                featherRainSnapshots.Add(party.Find.InsideActionAoe(ActionId.FeatherRain, dummy!.Placement()));
            }
        });

        world.Events.Add(effectOffset, () =>
        {
            for (int i = 0; i < 5; i++)
            {
                var dummy = dummies[8 + i];

                dummy?.NativeActionEffect(
                    ActionId.FeatherRain,
                    1.1f,
                    (ushort)ActionId.FeatherRain,
                    0,
                    ActionType.Action,
                    0,
                    position: dummy.Position
                    );
            }
        });

        world.Events.Add(effectOffset + 0.2f, () =>
        {
            foreach (var featherRainSnapshot in featherRainSnapshots)
            {
                ResolveSnapshot(featherRainSnapshot, "Feather Rain");
            }
        });
    }

    private void GarudaSister(Placement placement, uint nameId)
    {
        SimEnemy? sister = null;

        world.Events.Add(64.38f, () =>
        {
            sister = world.SpawnEnemy(
                new EnemySpawnConfig(
                    BNpcBaseId: BNpcBaseId.SuparnaChirada,
                    NameId: nameId,
                    Level: 70,
                    Targetable: false,
                    EnemyList: EnemyListMode.Never,
                    IsVisible: true,
                    Placement: placement)
            );

            sister?.PlayActionTimeline(ActionTimelineId.WarpEnd);
        });

        world.Events.Add(66.64f, () => sister?.NativeCast(
            ActionId.WickedWheel,
            ActionType.Action,
            0f,
            2.7f,
            false,
            targetId: sister.GameObjectId
            ));

        IReadOnlyList<SimCharacter> wickedWheelSnapshot = null!;
        world.Events.Add(69.34f, () => wickedWheelSnapshot = party.Find.InsideActionAoe(ActionId.WickedWheel, placement));

        world.Events.Add(69.61f, () => sister?.NativeActionEffect(
            ActionId.WickedWheel,
            2.8f,
            (ushort)ActionId.WickedWheel,
            0,
            ActionType.Action,
            0,
            animationTargetId: sister.GameObjectId
            ));

        world.Events.Add(70.71f, () => ResolveSnapshot(wickedWheelSnapshot, "Wicked Wheel"));

        world.Events.Add(72.49f, () => sister?.PlayActionTimeline(ActionTimelineId.WarpStart2));

        world.Events.Add(74.37f, () => sister?.SetPosition(
             new Placement(
                 new Vector3(0f, 0f, -19.5f),
                 0
             )));
    }
}
