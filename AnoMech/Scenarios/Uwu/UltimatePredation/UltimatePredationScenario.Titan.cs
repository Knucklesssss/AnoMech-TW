using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Party;
using AnoMech.Core.SimObjects;
using AnoMech.Pointers;
using Dalamud.Game.Text.SeStringHandling;
using FFXIVClientStructs.FFXIV.Client.Game;
using static AnoMech.Scenarios.Uwu.UwuConstants;

namespace AnoMech.Scenarios.Uwu.UltimatePredation;

public unsafe partial class UltimatePredationScenario
{
    private void Titan()
    {
        world.Events.Add(12.03f, () => titan?.SetPosition(state.TitanPlacement));

        world.Events.Add(12.28f, () =>
        {
            titan?.SetVisible(true);
            titan?.PlayActionTimeline(ActionTimelineId.WarpEnd);
        });

        world.Events.Add(18.22f, () => titan?.NativeCast(
            ActionId.LandslideTitan,
            ActionType.Action,
            0f,
            1.9f,
            false,
            targetId: titan.GameObjectId
            ));

        Landslide(18.22f, 20.43f, 8, LandslideType.Normal);

        world.Events.Add(20.43f, () => titan?.NativeActionEffect(
            ActionId.LandslideTitan,
            4.1f,
            (ushort)ActionId.LandslideTitan,
            0,
            ActionType.Action,
            0,
            animationTargetId: titan.GameObjectId
            ));

        Landslide(20.43f, 22.48f, 3, LandslideType.Awaken);

        world.Events.Add(25.50f, () => titan?.PlayActionTimeline(ActionTimelineId.WarpStart));
    }

    private void TitanPost()
    {
        world.Events.Add(47.88f, () =>
        {
            var positions = new Placement[]
            {
                new(new(-13.7f, 0, -13.7f), Geometry.LookAtCenterRotation[DirectionEnum.NW]),
                new(new(13.7f, 0, -13.7f), Geometry.LookAtCenterRotation[DirectionEnum.NE]),
                new(new(13.7f, 0, 13.7f), Geometry.LookAtCenterRotation[DirectionEnum.SE]),
                new(new(-13.7f, 0, 13.7f), Geometry.LookAtCenterRotation[DirectionEnum.SW])
            };

            var ultimaPosition2 = new Vector2(ultima!.Position.X, ultima!.Position.Z);

            var furthest = positions
            .OrderByDescending(x => Vector2.DistanceSquared(x.Position2, ultimaPosition2))
            .First();

            titan?.SetPosition(furthest);
        });

        world.Events.Add(48.13f, () => titan?.PlayActionTimeline(ActionTimelineId.WarpEnd));

        world.Events.Add(50.28f, () => titan?.NativeActionEffect(
            ActionId.BoulderTitan,
            2.1f,
            (ushort)ActionId.BoulderTitan,
            0,
            ActionType.Action,
            0,
            animationTargetId: titan.GameObjectId
            ));

        var boulderPositions = state.Rng.RandomStart(Geometry.TitanBoulderPositions.ToArray());

        BombBoulder(52.70f, 53.19f, 55.34f, 58.73f, 58.99f, 60.37f, boulderPositions[0]);
        BombBoulder(54.65f, 55.34f, 57.25f, 60.82f, 61.04f, 62.29f, boulderPositions[1]);
        BombBoulder(56.75f, 57.25f, 59.24f, 62.74f, 62.99f, 64.17f, boulderPositions[2]);
        BombBoulder(58.73f, 59.24f, 61.29f, 64.89f, 65.14f, 66.39f, boulderPositions[3]);
        BombBoulder(60.62f, 61.29f, 63.24f, 66.87f, 67.11f, 68.36f, boulderPositions[4]);
        BombBoulder(62.74f, 63.24f, 65.39f, 68.86f, 69.11f, 70.26f, boulderPositions[5]);

        world.Events.Add(54.45f, () =>
        {
            var bait = party.GetRandom();
            titan?.Face(bait);

            titan?.NativeCast(
                ActionId.LandslideTitan,
                ActionType.Action,
                0f,
                1.9f,
                false,
                targetId: titan.GameObjectId
                );
        });

        Landslide(54.45f, 56.50f, 8, LandslideType.Normal);

        world.Events.Add(56.50f, () => titan?.NativeActionEffect(
            ActionId.LandslideTitan,
            4.1f,
            (ushort)ActionId.LandslideTitan,
            0,
            ActionType.Action,
            0,
            animationTargetId: titan.GameObjectId
            ));

        Landslide(56.50f, 58.49f, 0, LandslideType.Awaken);

        world.Events.Add(61.79f, () => titan?.NativeActionEffect(
            ActionId.Tumult,
            1.1f,
            (ushort)ActionId.Tumult,
            0,
            ActionType.Action,
            0,
            animationTargetId: titan.GameObjectId
            ));

        world.Events.Add(62.79f, () => titan?.NativeActionEffect(
            ActionId.Tumult,
            1.1f,
            (ushort)ActionId.Tumult,
            0,
            ActionType.Action,
            0,
            animationTargetId: titan.GameObjectId
            ));

        world.Events.Add(63.91f, () => titan?.NativeActionEffect(
            ActionId.Tumult,
            1.1f,
            (ushort)ActionId.Tumult,
            0,
            ActionType.Action,
            0,
            animationTargetId: titan.GameObjectId
            ));

        world.Events.Add(65.14f, () => titan?.NativeActionEffect(
            ActionId.Tumult,
            1.1f,
            (ushort)ActionId.Tumult,
            0,
            ActionType.Action,
            0,
            animationTargetId: titan.GameObjectId
            ));

        world.Events.Add(66.14f, () => titan?.NativeActionEffect(
            ActionId.Tumult,
            1.1f,
            (ushort)ActionId.Tumult,
            0,
            ActionType.Action,
            0,
            animationTargetId: titan.GameObjectId
            ));

        world.Events.Add(67.27f, () => titan?.NativeActionEffect(
            ActionId.Tumult,
            1.1f,
            (ushort)ActionId.Tumult,
            0,
            ActionType.Action,
            0,
            animationTargetId: titan.GameObjectId
            ));

        world.Events.Add(68.36f, () => titan?.NativeActionEffect(
            ActionId.Tumult,
            1.1f,
            (ushort)ActionId.Tumult,
            0,
            ActionType.Action,
            0,
            animationTargetId: titan.GameObjectId
            ));

        world.Events.Add(69.61f, () => titan?.PlayActionTimeline(ActionTimelineId.WarpStart));
    }

    private void Landslide(float castOffset, float effectOffset, int dummyStartIndex, LandslideType type)
    {
        float[] rotationOffsets;
        uint actionId;
        float castTime;
        float animationLock;

        switch (type)
        {
            case LandslideType.Normal:
                rotationOffsets = Geometry.TitanLandslideOffsets.ToArray();
                actionId = ActionId.LandslideLine;
                castTime = 1.9f;
                animationLock = 2.1f;
                break;
            case LandslideType.Awaken:
                rotationOffsets = Geometry.TitanLandslideAwakenOffsets.ToArray();
                actionId = ActionId.LandslideAwaken;
                castTime = 1.7f;
                animationLock = 1.1f;
                break;
            case LandslideType.Ultima:
                rotationOffsets = Geometry.UltimaLandslideOffsets.ToArray();
                actionId = ActionId.LandslideLineUltima;
                castTime = 1.9f;
                animationLock = 1.1f;
                break;
            default:
                throw new Exception($"[UltimatePredationScenario.Landslide] Unsupported LandslideType {type}");
        }

        world.Events.Add(castOffset, () =>
        {
            var enemy = type == LandslideType.Ultima ? ultima : titan;

            for (int i = 0; i < rotationOffsets.Length; i++)
            {
                var dummy = dummies[dummyStartIndex + i];

                dummy?.SetPosition(
                    new Placement(
                        enemy!.Position,
                        enemy.Rotation + rotationOffsets[i]
                        ));

                dummy?.NativeCast(
                    actionId,
                    ActionType.Action,
                    0f,
                    castTime,
                    false,
                    targetId: dummy.GameObjectId
                    );
            }
        });

        var landslideSnapshots = new List<IReadOnlyList<SimCharacter>>();
        world.Events.Add(castOffset + castTime, () =>
        {
            for (int i = 0; i < rotationOffsets.Length; i++)
            {
                var dummy = dummies[dummyStartIndex + i];
                var snapshot = party.Find.InsideActionAoe(actionId, dummy!.Placement());
                landslideSnapshots.Add(snapshot);
            }
        });

        world.Events.Add(effectOffset, () =>
        {
            for (int i = 0; i < rotationOffsets.Length; i++)
            {
                var dummy = dummies[dummyStartIndex + i];

                dummy?.NativeActionEffect(
                    actionId,
                    animationLock,
                    (ushort)actionId,
                    0,
                    ActionType.Action,
                    0,
                    animationTargetId: dummy.GameObjectId
                    );
            }
        });

        world.Events.Add(effectOffset + 0.73f, () =>
        {
            var enemy = type == LandslideType.Ultima ? ultima : titan;

            foreach (var landslideSnapshot in landslideSnapshots)
            {
                foreach (var character in landslideSnapshot)
                {
                    // TODO: "30" and "50" are from Titan EX, but doubled. Need to find the proper UWU values.
                    (character as ISimPartyMember)?.Knockback(enemy!.Position, 30, 50);
                }
            }
        });
    }

    private void BombBoulder(float spawnOffset, float buryOffset, float castOffset, float effectOffset, float fadeOffset, float despawnOffset, Vector3 position)
    {
        SimEnemy? boulder = null;

        world.Events.Add(spawnOffset, () => boulder = world.SpawnEnemy(
            new EnemySpawnConfig(
                BNpcBaseId: BNpcBaseId.BombBoulder,
                NameId: BNpcNameId.BombBoulder,
                Level: 70,
                Targetable: false,
                EnemyList: EnemyListMode.Never,
                IsVisible: false,
                Placement: new(position, 0)
                )
            )
        );

        IReadOnlyList<SimCharacter> burySnapshot = null!;
        world.Events.Add(buryOffset, () =>
        {
            boulder?.SetVisible(true);

            boulder?.NativeActionEffect(
            ActionId.Bury,
            0.6f,
            (ushort)ActionId.Bury,
            0,
            ActionType.Action,
            0,
            animationTargetId: boulder.GameObjectId
            );

            burySnapshot = party.Find.InsideActionAoe(ActionId.Bury, boulder!.Placement());
        });

        world.Events.Add(buryOffset + 0.53f, () => ResolveSnapshot(burySnapshot, "Bury"));

        world.Events.Add(castOffset, () => boulder?.NativeCast(
            ActionId.Burst,
            ActionType.Action,
            0f,
            3.2f,
            false,
            targetId: boulder.GameObjectId
            )
        );

        IReadOnlyList<SimCharacter> burstSnapshot = null!;
        world.Events.Add(castOffset + 3.2f, () => burstSnapshot = party.Find.InsideActionAoe(ActionId.Burst, boulder!.Placement()));

        world.Events.Add(effectOffset, () => boulder?.NativeActionEffect(
            ActionId.Burst,
            2.1f,
            (ushort)ActionId.Burst,
            0,
            ActionType.Action,
            0,
            animationTargetId: boulder.GameObjectId
            )
        );

        world.Events.Add(effectOffset + 0.16f, () => ResolveSnapshot(burstSnapshot, "Burst"));

        world.Events.Add(fadeOffset, () => PacketDispatcherPointers.HandleActorControlPacket(boulder!.EntityId, 607, boulder.EntityId, 1, 0, 100, 0, 0, 0, 0, 0xE0000000, false));
        world.Events.Add(despawnOffset, () => boulder?.Despawn());
    }

    private enum LandslideType
    {
        Normal,
        Awaken,
        Ultima
    }
}
