using System.Collections.Generic;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.SimObjects;
using AnoMech.Pointers;
using Dalamud.Game.Text.SeStringHandling;
using FFXIVClientStructs.FFXIV.Client.Game;
using static AnoMech.Scenarios.Uwu.UwuConstants;

namespace AnoMech.Scenarios.Uwu.UltimatePredation;

public unsafe partial class UltimatePredationScenario : IScenario
{
    public string Name => "Ultimate Predation";
    public IPhase Phase => UwuZone.Ultima;
    public IReadOnlyList<IScenarioAi> AiStrats => [new UltimatePredationAi()];
    public void DrawSettings() => settingsWindow.Draw();

    private readonly UltimatePredationSettingsWindow settingsWindow = new();

    private SimWorld world = null!;
    private SimParty party = null!;

    private UltimatePredationState state = null!;

    private SimEnemy? ultima;
    private SimEnemy? garuda;
    private SimEnemy? ifrit;

    private SimEnemy?[] dummies = new SimEnemy?[13];

    private List<Vector3> featherRainPositions = new();

    private SimEnemy? titan => state.ScenarioObjects.Titan;

    public void Run(SimWorld world, int? selectedAi)
    {
        this.world = world;
        party = world.Party;

        state = new(settingsWindow.Overrides);

        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<UltimatePredationState>)AiStrats[idx]).Run(state, world);

        Init();
        Arena();
        Ultima();
        UltimaPost();
        Garuda();
        GarudaPost();
        Ifrit();
        IfritPost();
        Titan();
        TitanPost();
    }

    private void Init()
    {
        world.Events.Add(0, () =>
        {
            ultima = world.SpawnEnemy(
                new EnemySpawnConfig(
                    BNpcBaseId: BNpcBaseId.UltimaWeapon,
                    NameId: BNpcNameId.UltimaWeapon,
                    Level: 70,
                    Targetable: true,
                    EnemyList: EnemyListMode.Always,
                    IsVisible: true,
                    Placement: new Placement(
                        new Vector3(0, 0, -10),
                        0),
                    InitialModeAttributeFlags: 0x11)
                );

            garuda = world.SpawnEnemy(
                new EnemySpawnConfig(
                    BNpcBaseId: BNpcBaseId.Garuda,
                    NameId: BNpcNameId.Garuda,
                    Level: 70,
                    Targetable: false,
                    EnemyList: EnemyListMode.Never,
                    IsVisible: false,
                    Placement: new Placement(
                        new Vector3(0, 0, 0),
                        0))
                );

            garuda?.AddStatusParam(StatusId.Woken, 0);

            ifrit = world.SpawnEnemy(
                new EnemySpawnConfig(
                    BNpcBaseId: BNpcBaseId.Ifrit,
                    NameId: BNpcNameId.Ifrit,
                    Level: 70,
                    Targetable: false,
                    EnemyList: EnemyListMode.Never,
                    IsVisible: false,
                    Placement: new Placement(
                        new Vector3(0, 0, 0),
                        0))
                );

            ifrit?.AddStatusParam(StatusId.Woken, 0);

            var titan = world.SpawnEnemy(
                new EnemySpawnConfig(
                    BNpcBaseId: BNpcBaseId.Titan,
                    NameId: BNpcNameId.Titan,
                    Level: 70,
                    Targetable: false,
                    EnemyList: EnemyListMode.Never,
                    IsVisible: false,
                    Placement: new Placement(
                        new Vector3(0, 0, 0),
                        0))
            );

            titan?.AddStatusParam(StatusId.Woken, 0);

            Awaken(ultima!, true);
            Awaken(garuda!, false);
            Awaken(ifrit!, false);
            Awaken(titan!, false);

            state.ScenarioObjects.Titan = titan;

            for (int i = 0; i < dummies.Length; i++)
            {
                dummies[i] = world.SpawnEnemy(
                new EnemySpawnConfig(
                    BNpcBaseId: BNpcBaseId.Dummy,
                    NameId: BNpcNameId.Dummy,
                    Level: 70,
                    Targetable: false,
                    EnemyList: EnemyListMode.Never,
                    IsVisible: true,
                    Placement: new Placement(
                        new Vector3(0, 0, 0),
                        0)
                    )
                );
            }
        });
    }

    private void Arena()
    {
        world.Events.Add(0, () =>
        {
            var config = new EventObjectSpawnConfig
            {
                EObjId = 2007457,
                Placement = new(new(0.16f, 0, 1.4434f), 0),
                ObjectIndex = 1,
                TargetableStatus = 5,
                EntityId = 0x4000829C,
                LayoutId = 7538913,
                GimmickId = 7538258,
                TimelineState = 1
            };

            world.SpawnEventObject(config);
        });

        world.Events.Add(1, () => UwuUtils.UpdateArena(1));

        world.Events.Add(71.57f, () => UwuUtils.UpdateArena(2));
    }

    private void Awaken(SimEnemy enemy, bool isUltima)
    {
        enemy?.AddStatusParam(StatusId.Woken, isUltima ? 97 : 0);
        TimelineContainerPointers.SetAnimationState(&enemy!.BattleCharaPtr->Timeline, 0, 1);
    }

    private void ResolveSnapshot(IReadOnlyList<SimCharacter> snapshot, string dieCause)
    {
        foreach (var character in snapshot)
        {
            character.Die(dieCause);
        }
    }

    private void ResolveSnapshotTankbuster(IReadOnlyList<SimCharacter> snapshot, string dieCause)
    {
        foreach (var character in snapshot)
        {
            if (character is not ISimPartyMember { Role: PartyRole.MainTank or PartyRole.OffTank })
            {
                character.Die($"{dieCause} (Tank Buster)");
            }
        }
    }
}
