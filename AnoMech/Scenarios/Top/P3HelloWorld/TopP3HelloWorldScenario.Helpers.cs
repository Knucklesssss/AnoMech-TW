using System.Collections.Generic;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Map;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.Top.TopConstants;

namespace AnoMech.Scenarios.Top.P3HelloWorld;

public sealed partial class TopP3HelloWorldScenario
{
    private void Run_EventObj_4000343B()
    {
        SimEventObject? eventObj_1EB821_4000343B = null;
        // [12.46s] 261|Add|4000343B|BNpcID|1EB821|CastBuffID|2305|CastDurationCurrent|0.0000|CastDurationMax|-36893490000000000000.0000|CastGroundTargetX|0.0000|CastGroundTargetY|2.0008|CastGroundTargetZ|0.0000|CastTargetID|51185118|CurrentMP|5242883|CurrentWorldID|140|Heading|0.0000|Job|1|ModelStatus|2048|NPCTargetID|811F801F|PCTargetID|9E984430|PosX|100.0000|PosY|100.0000|PosZ|0.0000|Radius|0.5000|TransformationId|29440|Type|7|WeaponId|14|9085a3505fd7cace
        world.Events.Add(12.46f, () => eventObj_1EB821_4000343B = world.SpawnEventObject(new EventObjectSpawnConfig { EObjId = EObjId.P3ArenaObject, Placement = new Placement(new Vector3(0.000f, 0.000f, 0.000f), 0.000f), SpawnVisible = false }));
        // [12.46s] 261|Change|4000343B|MaxMP|1|ModelStatus|0|94896590d0ee1e99
        world.Events.Add(12.46f, () => eventObj_1EB821_4000343B?.SetVisible(true));
        // [28.13s] 261|Change|4000343B|ModelStatus|256|1810ca3e352e3113
        // [28.47s] 261|Change|4000343B|MaxMP|0|ModelStatus|2304|912c4e46f511a4fd
        world.Events.Add(28.47f, () => eventObj_1EB821_4000343B?.SetVisible(false));
        // [31.40s] 261|Remove|4000343B|cc809bd06cb98ff2
        world.Events.Add(31.40f, () => eventObj_1EB821_4000343B?.Despawn());
    }

    private void Run_Omega_40003352()
    {
        SimEnemy? omega_40003352 = null;
        // [-384.84s] 272|40003352|E0000000|0000|00|150795b857a4f6cf
        // [-384.94s] 03|40003352|歐米茄|00|1|0000|00||7695|9020|44|44|0|10000|||100.00|90.00|0.00|0.00|022659c61e430b9a
        world.Events.Add(0f, () => omega_40003352 = world.SpawnEnemy(new EnemySpawnConfig(BNpcBaseId: BNpcBaseId.OmegaHelper, NameId: BNpcNameId.OmegaBeetle, Level: 1, Targetable: false, EnemyList: EnemyListMode.Never, IsVisible: false, Placement: new Placement(new Vector3(0.000f, 0.000f, -10.000f), 0.000f))));  // spawned at -384.94s, before this window opens; hoisted so the helper exists
        // [-384.94s] 261|Add|40003352|BNpcID|233C|BNpcNameID|1E0F|CastTargetID|E0000000|CurrentWorldID|65535|Heading|0.0000|Level|1|MaxHP|44|Name|歐米茄|NPCTargetID|E0000000|PosX|100.0000|PosY|90.0000|PosZ|0.0000|Radius|0.5000|Type|2|WorldID|65535|7828140e2ab94afc
        // [-199.56s] 20|40003352|歐米茄|7B0C|導彈命中P|E0000000||2.700|100.00|90.00|0.00|0.00|eac3cbad1c49694a
        // [-199.96s] 261|Change|40003352|CastBuffID|31500|CastDurationCurrent|0.0122|CastDurationMax|2.7000|CastGroundTargetX|104.6921|CastGroundTargetY|88.9753|CastGroundTargetZ|-0.0153|IsCasting1|1|IsCasting2|1|2258e9303a4f995a
        // [-196.56s] 21|40003352|歐米茄|7B0C|導彈命中P|E0000000||0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|||||||||||44|44|0|10000|||100.00|90.00|0.00|0.00|00003C33|0|0|00||01|7B0C|7B0C|0.600|7FFF|cbc72572cbc8ae15
        // [-196.56s] 264|40003352|7B0C|00003C33|1|104.692|88.975|-0.015|0.000|E0000000|f72c6c4b9acc0064
        // [-197.03s] 261|Change|40003352|CastBuffID|0|CastDurationCurrent|0.0000|CastDurationMax|0.0000|IsCasting1|0|IsCasting2|0|3d2bf4f306087971
        // [-195.54s] 20|40003352|歐米茄|7B0C|導彈命中P|E0000000||2.700|100.00|90.00|0.00|0.00|96340317815213c9
        // [-195.96s] 261|Change|40003352|CastBuffID|31500|CastDurationCurrent|0.0099|CastDurationMax|2.7000|CastGroundTargetX|95.8418|CastGroundTargetY|90.3486|IsCasting1|1|IsCasting2|1|f5fb7b5ee564f780
        // [-192.54s] 21|40003352|歐米茄|7B0C|導彈命中P|E0000000||0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|||||||||||44|44|0|10000|||100.00|90.00|0.00|0.00|00003C60|0|0|00||01|7B0C|7B0C|0.600|7FFF|53309665ee9257f9
        // [-192.54s] 264|40003352|7B0C|00003C60|1|95.842|90.349|-0.015|0.000|E0000000|60252310166824ef
        // [-192.92s] 261|Change|40003352|CastBuffID|0|CastDurationCurrent|0.0000|CastDurationMax|0.0000|IsCasting1|0|IsCasting2|0|d6023cf0a49906ec
        // [-191.56s] 20|40003352|歐米茄|7B0C|導彈命中P|E0000000||2.700|100.00|90.00|0.00|0.00|1048957505c79fa3
        // [-191.98s] 261|Change|40003352|CastBuffID|31500|CastDurationCurrent|0.0381|CastDurationMax|2.7000|CastGroundTargetX|92.4849|CastGroundTargetY|109.0256|IsCasting1|1|IsCasting2|1|aee60dd046c5100b
        // [-188.56s] 21|40003352|歐米茄|7B0C|導彈命中P|E0000000||0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|||||||||||44|44|0|10000|||100.00|90.00|0.00|0.00|00003C95|0|0|00||01|7B0C|7B0C|0.600|7FFF|158a459e3f4b8d98
        // [-188.56s] 264|40003352|7B0C|00003C95|1|92.485|109.026|-0.015|0.000|E0000000|c9f790740ffdf149
        // [-188.95s] 261|Change|40003352|CastBuffID|0|CastDurationCurrent|0.0000|CastDurationMax|0.0000|IsCasting1|0|IsCasting2|0|7550c4bbea78bd79
        // [-187.53s] 20|40003352|歐米茄|7B0C|導彈命中P|E0000000||2.700|100.00|90.00|0.00|0.00|97e414b860dff6da
        // [-188.05s] 261|Change|40003352|CastBuffID|31500|CastDurationCurrent|0.0150|CastDurationMax|2.7000|CastGroundTargetX|110.5515|CastGroundTargetY|100.6332|IsCasting1|1|IsCasting2|1|0dabda4a59f1eda4
        // [-184.54s] 21|40003352|歐米茄|7B0C|導彈命中P|E0000000||0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|||||||||||44|44|0|10000|||100.00|90.00|0.00|0.00|00003CC9|0|0|00||01|7B0C|7B0C|0.600|7FFF|582b662b33cc00dc
        // [-184.54s] 264|40003352|7B0C|00003CC9|1|110.552|100.633|-0.015|0.000|E0000000|d97401c17a2e96d1
        // [-185.01s] 261|Change|40003352|CastBuffID|0|CastDurationCurrent|0.0000|CastDurationMax|0.0000|IsCasting1|0|IsCasting2|0|aa4c7daffd753400
        // [-183.56s] 20|40003352|歐米茄|7B0C|導彈命中P|E0000000||2.700|100.00|90.00|0.00|0.00|84628f911df1f106
        // [-183.97s] 261|Change|40003352|CastBuffID|31500|CastDurationCurrent|0.0136|CastDurationMax|2.7000|CastGroundTargetX|108.2322|CastGroundTargetY|97.5204|IsCasting1|1|IsCasting2|1|c231eed6e1cd1904
        // [-180.56s] 21|40003352|歐米茄|7B0C|導彈命中P|E0000000||0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|||||||||||44|44|0|10000|||100.00|90.00|0.00|0.00|00003CFC|0|0|00||01|7B0C|7B0C|0.600|7FFF|12ff2852c2317f36
        // [-180.56s] 264|40003352|7B0C|00003CFC|1|108.232|97.520|-0.015|0.000|E0000000|29c98cc0bc5f43bd
        // [-180.98s] 261|Change|40003352|CastBuffID|0|CastDurationCurrent|0.0000|CastDurationMax|0.0000|IsCasting1|0|IsCasting2|0|e5bdd9b631e4a4ce
        // [-103.06s] 261|Change|40003352|BNpcNameID|1DD3|4cc1612328f9449a
        // [-102.47s] 21|40003352|歐米茄|7B2F|歐米茄・中火焰|1005C8B8|OffTank|A10|F0D0000|150003|710C0000|DC0E|B7D0000|1B|7B2F8000|0|0|0|0|0|0|0|0|79717|79717|10000|10000|||115.43|110.33|-0.01|0.95|44|44|0|10000|||100.00|90.00|0.00|0.00|00003EFD|0|1|00||01|7B2F|7B2F|1.100|7FFF|82a6e28d4fd9ae94
        // [-102.47s] 264|40003352|7B2F|00003EFD|0||||0.000|1005C8B8|5e5b9cff6099cf34
        // [-102.47s] 26|B7D|魔法受傷加重|1.96|40003352|歐米茄|1005C8B8|OffTank|00|79717|44|a7799b70cd12be56
        // [-100.51s] 30|B7D|魔法受傷加重|0.00|40003352|歐米茄|1005C8B8|OffTank|00|79717|44|948ff784ab24ba83
        // [25.48s] 261|Change|40003352|BNpcNameID|1DD4|366e197f82f6423c
        // [26.02s] 21|40003352|歐米茄|7B53|狙擊式波動砲|100484C3|MeleeDpsA|750003|F6230000|DC0E|B7D0000|1B|7B538000|0|0|0|0|0|0|0|0|0|0|79897|79897|10000|10000|||103.90|115.40|0.00|0.05|44|44|0|10000|||100.00|90.00|0.00|0.00|0000419D|0|1|00||01|7B53|7B53|1.100|7FFF|050f1e39bfa7d17f
        // [26.02s] 264|40003352|7B53|0000419D|0||||0.000|100484C3|05e0b126e3a30a56
        // [26.02s] 26|B7D|魔法受傷加重|1.96|40003352|歐米茄|100484C3|MeleeDpsA|00|79897|44|f49d8be82fd02262
        // [27.99s] 30|B7D|魔法受傷加重|0.00|40003352|歐米茄|100484C3|MeleeDpsA|00|79897|44|8b59b2930606fef8
        // [63.38s] 22|40003352|歐米茄|7B57|嚴重錯誤：上溢|10059F54|ShieldHealer|750003|375A0000|DC0E|B7D0000|1B|7B578000|0|0|0|0|0|0|0|0|0|0|73012|73012|9550|10000|||102.31|83.63|0.00|-1.26|44|44|0|10000|||100.00|90.00|0.00|0.00|000042B0|0|2|00||01|7B57|7B57|1.100|7FFF|71b4837bf0b83505
        world.Events.Add(63.38f, () => omega_40003352?.Cast(ActionId.CriticalOverflowBug, castSeconds: 0f, targetId: party.Get(state.At(1, 1))?.GameObjectId));
        // [63.38s] 22|40003352|歐米茄|7B57|嚴重錯誤：上溢|1004CB37|PhysRangedDps|750003|506A0000|DC0E|B7D0000|1B|7B578000|0|0|0|0|0|0|0|0|0|0|79865|79865|10000|10000|||92.11|85.44|0.00|-2.55|44|44|0|10000|||100.00|90.00|0.00|0.00|000042B0|1|2|00||01|7B57|7B57|1.100|7FFF|dd5ce1bdb9f79ce8
        world.Events.Add(63.38f, () => omega_40003352?.Cast(ActionId.CriticalOverflowBug, castSeconds: 0f, targetId: party.Get(state.At(3, 0))?.GameObjectId));
        // [63.38s] 264|40003352|7B57|000042B0|1|-0.015|-0.015|-0.015|0.000|10059F54|dec35ac3a2fe1e7d
        // [63.38s] 26|B7D|魔法受傷加重|1.00|40003352|歐米茄|1004CB37|PhysRangedDps|00|79865|44|8a86f896d5856372
        world.Events.Add(63.38f, () => party.Get(state.At(3, 0))?.AddStatus(StatusId.MagicVulnerabilityUp, 1.000f));
        // [63.38s] 26|B7D|魔法受傷加重|0.96|40003352|歐米茄|10059F54|ShieldHealer|00|73012|44|7df9da1f1f00c42c
        world.Events.Add(63.38f, () => party.Get(state.At(1, 1))?.AddStatus(StatusId.MagicVulnerabilityUp, 0.960f));
        // [64.36s] 30|B7D|魔法受傷加重|0.00|40003352|歐米茄|1004CB37|PhysRangedDps|00|79865|44|36cc070f61a81889
        world.Events.Add(64.36f, () => party.Get(state.At(3, 0))?.RemoveStatus(StatusId.MagicVulnerabilityUp));
        // [64.36s] 30|B7D|魔法受傷加重|0.00|40003352|歐米茄|10059F54|ShieldHealer|00|73012|44|b351b15c9e26392f
        world.Events.Add(64.36f, () => party.Get(state.At(1, 1))?.RemoveStatus(StatusId.MagicVulnerabilityUp));
        // [84.43s] 22|40003352|歐米茄|7B56|嚴重錯誤：同步|1005C8B8|OffTank|A10|F0D0000|750003|9AC70000|DC0E|B7D0000|1B|7B568000|0|0|0|0|0|0|0|0|79717|79717|10000|10000|||111.53|103.29|0.00|-1.85|44|44|0|10000|||100.00|90.00|0.00|0.00|00004353|0|2|00||01|7B56|7B56|1.100|7FFF|34a2569bc1cb0a67
        world.Events.Add(84.43f, () => omega_40003352?.Cast(ActionId.CriticalSynchronizationBug, castSeconds: 0f, targetId: party.Get(state.At(2, 0))?.GameObjectId));
        // [84.43s] 22|40003352|歐米茄|7B56|嚴重錯誤：同步|10059F54|ShieldHealer|750003|91D60000|DC0E|B7D0000|1B|7B568000|0|0|0|0|0|0|0|0|0|0|73012|73012|9100|10000|||109.15|104.88|0.00|-2.06|44|44|0|10000|||100.00|90.00|0.00|0.00|00004353|1|2|00||01|7B56|7B56|1.100|7FFF|67ec6616e2372c79
        world.Events.Add(84.43f, () => omega_40003352?.Cast(ActionId.CriticalSynchronizationBug, castSeconds: 0f, targetId: party.Get(state.At(1, 1))?.GameObjectId));
        // [84.43s] 264|40003352|7B56|00004353|1|-0.015|-0.015|-0.015|0.000|1005C8B8|8fd9d16e53dae79b
        // [84.43s] 26|B7D|魔法受傷加重|1.00|40003352|歐米茄|10059F54|ShieldHealer|00|73012|44|c61543480b387b15
        world.Events.Add(84.43f, () => party.Get(state.At(1, 1))?.AddStatus(StatusId.MagicVulnerabilityUp, 1.000f));
        // [84.43s] 26|B7D|魔法受傷加重|0.96|40003352|歐米茄|1005C8B8|OffTank|00|79717|44|399b94ac0d848e4b
        world.Events.Add(84.43f, () => party.Get(state.At(2, 0))?.AddStatus(StatusId.MagicVulnerabilityUp, 0.960f));
        // [85.42s] 30|B7D|魔法受傷加重|0.00|40003352|歐米茄|10059F54|ShieldHealer|00|73012|44|8d9cf4dd34ccc271
        world.Events.Add(85.42f, () => party.Get(state.At(1, 1))?.RemoveStatus(StatusId.MagicVulnerabilityUp));
        // [85.42s] 30|B7D|魔法受傷加重|0.00|40003352|歐米茄|1005C8B8|OffTank|00|79717|44|313cbfe171b0c820
        world.Events.Add(85.42f, () => party.Get(state.At(2, 0))?.RemoveStatus(StatusId.MagicVulnerabilityUp));
        // [105.50s] 22|40003352|歐米茄|7B56|嚴重錯誤：同步|10059F54|ShieldHealer|750003|3B5F0000|DC0E|B7D0000|1B|7B568000|0|0|0|0|0|0|0|0|0|0|73012|73012|6700|10000|||89.86|93.62|0.00|0.21|44|44|0|10000|||100.00|90.00|0.00|0.00|000043F7|0|2|00||01|7B56|7B56|1.100|7FFF|431fdb4c4ec1a492
        world.Events.Add(105.50f, () => omega_40003352?.Cast(ActionId.CriticalSynchronizationBug, castSeconds: 0f, targetId: party.Get(state.At(1, 1))?.GameObjectId));
        // [105.50s] 22|40003352|歐米茄|7B56|嚴重錯誤：同步|100484C3|MeleeDpsA|750003|54270000|DC0E|B7D0000|1B|7B568000|0|0|0|0|0|0|0|0|0|0|79897|79897|5600|10000|||88.91|96.98|0.00|1.30|44|44|0|10000|||100.00|90.00|0.00|0.00|000043F7|1|2|00||01|7B56|7B56|1.100|7FFF|d70d3c1a6eed1c2c
        world.Events.Add(105.50f, () => omega_40003352?.Cast(ActionId.CriticalSynchronizationBug, castSeconds: 0f, targetId: party.Get(state.At(3, 1))?.GameObjectId));
        // [105.50s] 264|40003352|7B56|000043F7|1|-0.015|-0.015|-0.015|0.000|10059F54|6c6182eefc6d0154
        // [105.50s] 26|B7D|魔法受傷加重|1.00|40003352|歐米茄|100484C3|MeleeDpsA|00|79897|44|c8ef44654152fe5d
        world.Events.Add(105.50f, () => party.Get(state.At(3, 1))?.AddStatus(StatusId.MagicVulnerabilityUp, 1.000f));
        // [105.50s] 26|B7D|魔法受傷加重|0.96|40003352|歐米茄|10059F54|ShieldHealer|00|73012|44|d35638fb5dc8c4b7
        world.Events.Add(105.50f, () => party.Get(state.At(1, 1))?.AddStatus(StatusId.MagicVulnerabilityUp, 0.960f));
        // [106.48s] 30|B7D|魔法受傷加重|0.00|40003352|歐米茄|10059F54|ShieldHealer|00|73012|44|ba7dd79a3f5eabca
        world.Events.Add(106.48f, () => party.Get(state.At(1, 1))?.RemoveStatus(StatusId.MagicVulnerabilityUp));
        // [106.48s] 30|B7D|魔法受傷加重|0.00|40003352|歐米茄|100484C3|MeleeDpsA|00|79897|44|d4f9f3acff196708
        world.Events.Add(106.48f, () => party.Get(state.At(3, 1))?.RemoveStatus(StatusId.MagicVulnerabilityUp));
        // [126.57s] 21|40003352|歐米茄|7B57|嚴重錯誤：上溢|1005C8B8|OffTank|A10|F0D0000|750003|66120000|DC0E|B7D0000|1B|7B578000|0|0|0|0|0|0|0|0|62387|79717|10000|10000|||87.79|88.24|0.00|0.84|44|44|0|10000|||100.00|90.00|0.00|0.00|00004499|0|1|00||01|7B57|7B57|1.100|7FFF|7e482d00fd52618c
        world.Events.Add(126.57f, () => omega_40003352?.Cast(ActionId.CriticalOverflowBug, castSeconds: 0f, targetId: party.Get(state.At(2, 0))?.GameObjectId));
        // [126.57s] 264|40003352|7B57|00004499|0||||0.000|1005C8B8|4ded878f9854c28d
        // [126.57s] 26|B7D|魔法受傷加重|0.96|40003352|歐米茄|1005C8B8|OffTank|00|79717|44|ac80eb23a36f776a
        world.Events.Add(126.57f, () => party.Get(state.At(2, 0))?.AddStatus(StatusId.MagicVulnerabilityUp, 0.960f));
        // [127.55s] 30|B7D|魔法受傷加重|0.00|40003352|歐米茄|1005C8B8|OffTank|00|79717|44|48ba29a2039b8e04
        world.Events.Add(127.55f, () => party.Get(state.At(2, 0))?.RemoveStatus(StatusId.MagicVulnerabilityUp));
        // [169.37s] 22|40003352|歐米茄|7B6D|探測式波動砲|10059F54|ShieldHealer|750003|B06A0000|DC0E|B7D0000|100000E|9E60000|1B|7B6D8000|0|0|0|0|0|0|0|0|73012|73012|5950|10000|||103.87|89.49|0.00|-0.36|44|44|0|10000|||100.00|90.00|0.00|0.00|000045DA|0|2|00||01|7B6D|7B6D|1.100|7FFF|42b769090bb997d0
        // [monitors are their own scenario] world.Events.Add(169.37f, () => omega_40003352?.Cast(ActionId.OversampledWaveCannonAoe, castSeconds: 0f, targetId: party.Get(state.At(1, 1))?.GameObjectId));
        // [169.37s] 22|40003352|歐米茄|7B6D|探測式波動砲|1005909E|CasterDps|750003|6A160000|DC0E|B7D0000|100000E|9E60000|1B|7B6D8000|0|0|0|0|0|0|0|0|114747|114747|7200|10000|||107.84|94.22|0.00|0.17|44|44|0|10000|||100.00|90.00|0.00|0.00|000045DA|1|2|00||01|7B6D|7B6D|1.100|7FFF|7c75ca1f726f1777
        // [monitors are their own scenario] world.Events.Add(169.37f, () => omega_40003352?.Cast(ActionId.OversampledWaveCannonAoe, castSeconds: 0f, targetId: party.Get(state.At(1, 0))?.GameObjectId));
        // [169.37s] 264|40003352|7B6D|000045DA|1|-0.015|-0.015|-0.015|0.000|10059F54|03d92d19da764e3a
        // [169.37s] 26|B7D|魔法受傷加重|4.96|40003352|歐米茄|10059F54|ShieldHealer|00|73012|44|ecc721f8a12dfc49
        // [monitors are their own scenario] world.Events.Add(169.37f, () => party.Get(state.At(1, 1))?.AddStatus(StatusId.MagicVulnerabilityUp, 4.960f));
        // [169.37s] 26|B7D|魔法受傷加重|4.96|40003352|歐米茄|1005909E|CasterDps|00|114747|44|71f49fc6deb7aa33
        // [monitors are their own scenario] world.Events.Add(169.37f, () => party.Get(state.At(1, 0))?.AddStatus(StatusId.MagicVulnerabilityUp, 4.960f));
        // [170.00s] 30|B7D|魔法受傷加重|0.00|40003352|歐米茄|10059F54|ShieldHealer|00|73012|44|546c223be9b048dc
        // [monitors are their own scenario] world.Events.Add(170.00f, () => party.Get(state.At(1, 1))?.RemoveStatus(StatusId.MagicVulnerabilityUp));
        // [170.00s] 30|B7D|魔法受傷加重|0.00|40003352|歐米茄|1005909E|CasterDps|00|114747|44|d64974abf24136cd
        // [monitors are their own scenario] world.Events.Add(170.00f, () => party.Get(state.At(1, 0))?.RemoveStatus(StatusId.MagicVulnerabilityUp));
    }

    private void Run_Omega_40003353()
    {
        SimEnemy? omega_40003353 = null;
        // [-384.84s] 272|40003353|E0000000|0000|00|f12355e51a6f6908
        // [-384.94s] 03|40003353|歐米茄|00|1|0000|00||7695|9020|44|44|0|10000|||100.00|90.00|0.00|0.00|728c4adb5ad0196d
        world.Events.Add(0f, () => omega_40003353 = world.SpawnEnemy(new EnemySpawnConfig(BNpcBaseId: BNpcBaseId.OmegaHelper, NameId: BNpcNameId.OmegaBeetle, Level: 1, Targetable: false, EnemyList: EnemyListMode.Never, IsVisible: false, Placement: new Placement(new Vector3(0.000f, 0.000f, -10.000f), 0.000f))));  // spawned at -384.94s, before this window opens; hoisted so the helper exists
        // [-384.94s] 261|Add|40003353|BNpcID|233C|BNpcNameID|1E0F|CastTargetID|E0000000|CurrentWorldID|65535|Heading|0.0000|Level|1|MaxHP|44|Name|歐米茄|NPCTargetID|E0000000|PosX|100.0000|PosY|90.0000|PosZ|0.0000|Radius|0.5000|Type|2|WorldID|65535|46a1b55cbb1a8104
        // [-203.13s] 271|40003353|2.1170|00|00|100.0088|100.5432|0.0366|0dbf2e44181501a0
        // [-203.04s] 20|40003353|歐米茄|7E70|火炎放射|40003353|歐米茄|3.700|100.00|90.00|0.00|0.00|f1185bdd00de6d8d
        // [-203.48s] 261|Change|40003353|CastBuffID|32368|CastDurationCurrent|0.0138|CastDurationMax|3.7000|CastTargetID|40003353|IsCasting1|1|IsCasting2|1|4753b90ed738cc03
        // [-199.07s] 21|40003353|歐米茄|7E70|火炎放射|E0000000||0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|||||||||||44|44|0|10000|||100.01|100.54|0.00|2.12|00003C16|0|0|00||01|7E70|7E70|1.100|D640|2b428e50b8e720c6
        // [-199.07s] 264|40003353|7E70|00003C16|1|-0.015|-0.015|-0.015|2.117|40003353|f86f41f9e224c9ee
        // [-199.53s] 261|Change|40003353|CastBuffID|0|CastDurationCurrent|0.0000|CastDurationMax|0.0000|CastTargetID|E0000000|IsCasting1|0|IsCasting2|0|e5bf9d642b286211
        // [-197.55s] 20|40003353|歐米茄|7B0C|導彈命中P|E0000000||2.700|100.01|100.54|0.00|2.12|ad14cfe0b437d3ab
        // [-197.97s] 261|Change|40003353|CastBuffID|31500|CastDurationCurrent|0.0126|CastDurationMax|2.7000|CastGroundTargetX|109.0562|CastGroundTargetY|106.2791|CastGroundTargetZ|-0.0153|IsCasting1|1|IsCasting2|1|e3bd600830e5665e
        // [-194.55s] 21|40003353|歐米茄|7B0C|導彈命中P|E0000000||0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|||||||||||44|44|0|10000|||100.01|100.54|0.00|2.12|00003C4D|0|0|00||01|7B0C|7B0C|0.600|D640|85e2cb3def408fce
        // [-194.55s] 264|40003353|7B0C|00003C4D|1|109.056|106.279|-0.015|2.117|E0000000|749c97bc6d0501f9
        // [-195.01s] 261|Change|40003353|CastBuffID|0|CastDurationCurrent|0.0000|CastDurationMax|0.0000|IsCasting1|0|IsCasting2|0|9f079a9c1fdcb7ae
        // [-193.53s] 20|40003353|歐米茄|7B0C|導彈命中P|E0000000||2.700|100.01|100.54|0.00|2.12|3927d2b47888efe2
        // [-193.98s] 261|Change|40003353|CastBuffID|31500|CastDurationCurrent|0.0137|CastDurationMax|2.7000|CastGroundTargetX|102.0981|CastGroundTargetY|96.4523|IsCasting1|1|IsCasting2|1|b62a60e4e24be8cc
        // [-190.53s] 21|40003353|歐米茄|7B0C|導彈命中P|E0000000||0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|||||||||||44|44|0|10000|||100.01|100.54|0.00|2.12|00003C85|0|0|00||01|7B0C|7B0C|0.600|D640|693a93c48cd6464e
        // [-190.53s] 264|40003353|7B0C|00003C85|1|102.098|96.452|-0.015|2.117|E0000000|008206b4fd8a92b7
        // [-190.94s] 261|Change|40003353|CastBuffID|0|CastDurationCurrent|0.0000|CastDurationMax|0.0000|IsCasting1|0|IsCasting2|0|85f3de299ce630a7
        // [-189.55s] 20|40003353|歐米茄|7B0C|導彈命中P|E0000000||2.700|100.01|100.54|0.00|2.12|3639f4f6cf6379f6
        // [-190.00s] 261|Change|40003353|CastBuffID|31500|CastDurationCurrent|0.0258|CastDurationMax|2.7000|CastGroundTargetX|86.8390|CastGroundTargetY|89.3416|IsCasting1|1|IsCasting2|1|645fe3328f15cd59
        // [-186.55s] 21|40003353|歐米茄|7B0C|導彈命中P|E0000000||0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|||||||||||44|44|0|10000|||100.01|100.54|0.00|2.12|00003CAE|0|0|00||01|7B0C|7B0C|0.600|D640|d449e0d16d3c62da
        // [-186.55s] 264|40003353|7B0C|00003CAE|1|86.839|89.342|-0.015|2.117|E0000000|0708a4ca1fab52ee
        // [-187.00s] 261|Change|40003353|CastBuffID|0|CastDurationCurrent|0.0000|CastDurationMax|0.0000|IsCasting1|0|IsCasting2|0|b88b6d46a04990c0
        // [-185.56s] 20|40003353|歐米茄|7B0C|導彈命中P|E0000000||2.700|100.01|100.54|0.00|2.12|90b322a65096be4e
        // [-185.94s] 261|Change|40003353|CastBuffID|31500|CastDurationCurrent|0.0251|CastDurationMax|2.7000|CastGroundTargetX|92.2407|CastGroundTargetY|93.2783|IsCasting1|1|IsCasting2|1|dacc74b286acb9ce
        // [-182.57s] 21|40003353|歐米茄|7B0C|導彈命中P|E0000000||0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|||||||||||44|44|0|10000|||100.01|100.54|0.00|2.12|00003CE7|0|0|00||01|7B0C|7B0C|0.600|D640|29afb0ac8cae7e5a
        // [-182.57s] 264|40003353|7B0C|00003CE7|1|92.241|93.278|-0.015|2.117|E0000000|c9991fcfe4de4bab
        // [-183.06s] 261|Change|40003353|CastBuffID|0|CastDurationCurrent|0.0000|CastDurationMax|0.0000|IsCasting1|0|IsCasting2|0|60de9e152ff6ca4f
        // [-181.54s] 20|40003353|歐米茄|7B0C|導彈命中P|E0000000||2.700|100.01|100.54|0.00|2.12|87c88a56db31f957
        // [-182.02s] 261|Change|40003353|CastBuffID|31500|CastDurationCurrent|0.0144|CastDurationMax|2.7000|CastGroundTargetX|116.6246|CastGroundTargetY|101.2740|IsCasting1|1|IsCasting2|1|2955fe6f6bb85563
        // [-178.55s] 21|40003353|歐米茄|7B0C|導彈命中P|E0000000||0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|||||||||||44|44|0|10000|||100.01|100.54|0.00|2.12|00003D1D|0|0|00||01|7B0C|7B0C|0.600|D640|6675e99a9b49e70c
        // [-178.55s] 264|40003353|7B0C|00003D1D|1|116.625|101.274|-0.015|2.117|E0000000|0b90eacea24e077e
        // [-179.00s] 261|Change|40003353|CastBuffID|0|CastDurationCurrent|0.0000|CastDurationMax|0.0000|IsCasting1|0|IsCasting2|0|511be0a3ead0ae56
        // [-103.06s] 261|Change|40003353|BNpcNameID|1DD3|09dfc34cad44a638
        // [-102.47s] 21|40003353|歐米茄|7B2F|歐米茄・中火焰|1006F2C9|MeleeDpsB|150003|6F9E0000|DC0E|B7D0000|1B|7B2F8000|0|0|0|0|0|0|0|0|0|0|73182|73182|5350|10000|||114.49|87.11|0.00|-2.37|44|44|0|10000|||100.01|100.54|0.00|2.12|00003EFE|0|1|00||01|7B2F|7B2F|1.100|D640|cca6ba6339b17e27
        // [-102.47s] 264|40003353|7B2F|00003EFE|0||||2.117|1006F2C9|9aed868ef17bb1f2
        // [-102.47s] 26|B7D|魔法受傷加重|1.96|40003353|歐米茄|1006F2C9|MeleeDpsB|00|73182|44|c7868f492845e72d
        // [-100.51s] 30|B7D|魔法受傷加重|0.00|40003353|歐米茄|1006F2C9|MeleeDpsB|00|73182|44|aee787b58e4bd57b
        // [25.48s] 261|Change|40003353|BNpcNameID|1DD4|8ec05c3cb4ce9f8b
        // [25.48s] 261|Change|40003353|BNpcNameID|1DD4|134170263a6aa8a3
        // [26.02s] 21|40003353|歐米茄|7B53|狙擊式波動砲|1005C8B8|OffTank|A10|F0D0000|750003|D75C0000|DC0E|B7D0000|1B|7B538000|0|0|0|0|0|0|0|0|79717|79717|10000|10000|||95.83|115.62|-0.01|1.66|44|44|0|10000|||100.01|100.54|0.00|2.12|0000419E|0|1|00||01|7B53|7B53|1.100|D640|228ddcaf2f335e26
        // [26.02s] 264|40003353|7B53|0000419E|0||||2.117|1005C8B8|922b3b85539d2fa1
        // [26.02s] 26|B7D|魔法受傷加重|1.96|40003353|歐米茄|1005C8B8|OffTank|00|79717|44|899fc6e2c367041b
        // [27.99s] 30|B7D|魔法受傷加重|0.00|40003353|歐米茄|1005C8B8|OffTank|00|79717|44|f0fc9ee67cc22ab0
        // [63.38s] 22|40003353|歐米茄|7B57|嚴重錯誤：上溢|1005909E|CasterDps|750003|4C9E0000|DC0E|B7D0000|1B|7B578000|0|0|0|0|0|0|0|0|0|0|110413|114747|3200|10000|||115.65|101.46|0.00|-1.66|44|44|0|10000|||100.01|100.54|0.00|2.12|000042B1|0|2|00||01|7B57|7B57|1.100|D640|4018c7a2d9e6ff05
        world.Events.Add(63.38f, () => omega_40003353?.Cast(ActionId.CriticalOverflowBug, castSeconds: 0f, targetId: party.Get(state.At(1, 0))?.GameObjectId));
        // [63.38s] 22|40003353|歐米茄|7B57|嚴重錯誤：上溢|100484C3|MeleeDpsA|750003|7CBD0000|DC0E|B7D0000|1B|7B578000|0|0|0|0|0|0|0|0|0|0|79897|79897|2800|10000|||112.25|107.09|0.00|-1.21|44|44|0|10000|||100.01|100.54|0.00|2.12|000042B1|1|2|00||01|7B57|7B57|1.100|D640|35fe92406513232f
        world.Events.Add(63.38f, () => omega_40003353?.Cast(ActionId.CriticalOverflowBug, castSeconds: 0f, targetId: party.Get(state.At(3, 1))?.GameObjectId));
        // [63.38s] 264|40003353|7B57|000042B1|1|-0.015|-0.015|-0.015|2.117|1005909E|410278a40bebe907
        // [63.38s] 26|B7D|魔法受傷加重|1.00|40003353|歐米茄|100484C3|MeleeDpsA|00|79897|44|c08ff396acf22372
        world.Events.Add(63.38f, () => party.Get(state.At(3, 1))?.AddStatus(StatusId.MagicVulnerabilityUp, 1.000f));
        // [63.38s] 26|B7D|魔法受傷加重|0.96|40003353|歐米茄|1005909E|CasterDps|00|114747|44|1fe1fe76dca0e25d
        world.Events.Add(63.38f, () => party.Get(state.At(1, 0))?.AddStatus(StatusId.MagicVulnerabilityUp, 0.960f));
        // [64.36s] 30|B7D|魔法受傷加重|0.00|40003353|歐米茄|1005909E|CasterDps|00|114747|44|50ba987d2120d118
        world.Events.Add(64.36f, () => party.Get(state.At(1, 0))?.RemoveStatus(StatusId.MagicVulnerabilityUp));
        // [64.36s] 30|B7D|魔法受傷加重|0.00|40003353|歐米茄|100484C3|MeleeDpsA|00|79897|44|13d6caf83385004d
        world.Events.Add(64.36f, () => party.Get(state.At(3, 1))?.RemoveStatus(StatusId.MagicVulnerabilityUp));
        // [69.37s] 21|40003353|歐米茄|7B5A|嚴重錯誤：下溢|1006F2C9|MeleeDpsB|1B|7B5A8000|0|0|0|0|0|0|0|0|0|0|0|0|0|0|31308|73182|3950|10000|||96.33|111.50|0.00|2.83|44|44|0|10000|||100.01|100.54|0.00|2.12|000042E5|0|1|00||01|7B5A|7B5A|1.100|D640|46ee3f2997fecb99
        // [69.37s] 264|40003353|7B5A|000042E5|0||||2.117|1006F2C9|a05a215c0f98f444
        // [84.43s] 22|40003353|歐米茄|7B57|嚴重錯誤：上溢|1004CB37|PhysRangedDps|750003|A3490000|DC0E|B7D0000|1B|7B578000|0|0|0|0|0|0|0|0|0|0|79865|79865|10000|10000|||83.05|99.90|0.00|1.57|44|44|0|10000|||100.01|100.54|0.00|2.12|00004354|0|2|00||01|7B57|7B57|1.100|D640|5bc73d9c5f39877b
        world.Events.Add(84.43f, () => omega_40003353?.Cast(ActionId.CriticalOverflowBug, castSeconds: 0f, targetId: party.Get(state.At(3, 0))?.GameObjectId));
        // [84.43s] 22|40003353|歐米茄|7B57|嚴重錯誤：上溢|1006F2C9|MeleeDpsB|750003|92750000|DC0E|B7D0000|1B|7B578000|0|0|0|0|0|0|0|0|0|0|73182|73182|3650|10000|||87.60|106.92|0.00|2.08|44|44|0|10000|||100.01|100.54|0.00|2.12|00004354|1|2|00||01|7B57|7B57|1.100|D640|cc3f9c01bfae27a1
        world.Events.Add(84.43f, () => omega_40003353?.Cast(ActionId.CriticalOverflowBug, castSeconds: 0f, targetId: party.Get(state.At(0, 0))?.GameObjectId));
        // [84.43s] 264|40003353|7B57|00004354|1|-0.015|-0.015|-0.015|2.117|1004CB37|b06babb12bd7ba73
        // [84.43s] 26|B7D|魔法受傷加重|1.00|40003353|歐米茄|1006F2C9|MeleeDpsB|00|73182|44|00e6bd7fee9c0fe5
        world.Events.Add(84.43f, () => party.Get(state.At(0, 0))?.AddStatus(StatusId.MagicVulnerabilityUp, 1.000f));
        // [84.43s] 26|B7D|魔法受傷加重|0.96|40003353|歐米茄|1004CB37|PhysRangedDps|00|79865|44|db7f2c0827c7ee82
        world.Events.Add(84.43f, () => party.Get(state.At(3, 0))?.AddStatus(StatusId.MagicVulnerabilityUp, 0.960f));
        // [85.42s] 30|B7D|魔法受傷加重|0.00|40003353|歐米茄|1004CB37|PhysRangedDps|00|79865|44|cb1f9f8be3d68abc
        world.Events.Add(85.42f, () => party.Get(state.At(3, 0))?.RemoveStatus(StatusId.MagicVulnerabilityUp));
        // [85.42s] 30|B7D|魔法受傷加重|0.00|40003353|歐米茄|1006F2C9|MeleeDpsB|00|73182|44|c18d88f08395184b
        world.Events.Add(85.42f, () => party.Get(state.At(0, 0))?.RemoveStatus(StatusId.MagicVulnerabilityUp));
        // [105.50s] 22|40003353|歐米茄|7B56|嚴重錯誤：同步|1005909E|CasterDps|750003|0|DC0E|B7D0000|1B|7B568000|0|0|0|0|0|0|0|0|0|0|114747|114747|5400|10000|||88.06|105.79|0.00|-2.75|44|44|0|10000|||100.01|100.54|0.00|2.12|000043F8|0|2|00||01|7B56|7B56|1.100|D640|03f47e9182be04cf
        world.Events.Add(105.50f, () => omega_40003353?.Cast(ActionId.CriticalSynchronizationBug, castSeconds: 0f, targetId: party.Get(state.At(1, 0))?.GameObjectId));
        // [105.50s] 22|40003353|歐米茄|7B56|嚴重錯誤：同步|1004CB37|PhysRangedDps|750003|567F0000|DC0E|B7D0000|1B|7B568000|0|0|0|0|0|0|0|0|0|0|79865|79865|10000|10000|||87.88|103.07|0.00|0.11|44|44|0|10000|||100.01|100.54|0.00|2.12|000043F8|1|2|00||01|7B56|7B56|1.100|D640|42ee7e144cb36487
        world.Events.Add(105.50f, () => omega_40003353?.Cast(ActionId.CriticalSynchronizationBug, castSeconds: 0f, targetId: party.Get(state.At(3, 0))?.GameObjectId));
        // [105.50s] 264|40003353|7B56|000043F8|1|-0.015|-0.015|-0.015|2.117|1005909E|c92b637aa1d90b13
        // [105.50s] 26|B7D|魔法受傷加重|1.00|40003353|歐米茄|1004CB37|PhysRangedDps|00|79865|44|0a55f0f3f3febc36
        world.Events.Add(105.50f, () => party.Get(state.At(3, 0))?.AddStatus(StatusId.MagicVulnerabilityUp, 1.000f));
        // [105.50s] 26|B7D|魔法受傷加重|0.96|40003353|歐米茄|1005909E|CasterDps|00|114747|44|b56aa1693d2dc179
        world.Events.Add(105.50f, () => party.Get(state.At(1, 0))?.AddStatus(StatusId.MagicVulnerabilityUp, 0.960f));
        // [106.48s] 30|B7D|魔法受傷加重|0.00|40003353|歐米茄|1005909E|CasterDps|00|114747|44|3922526d08535118
        world.Events.Add(106.48f, () => party.Get(state.At(1, 0))?.RemoveStatus(StatusId.MagicVulnerabilityUp));
        // [106.48s] 30|B7D|魔法受傷加重|0.00|40003353|歐米茄|1004CB37|PhysRangedDps|00|79865|44|57f809c16484de44
        world.Events.Add(106.48f, () => party.Get(state.At(3, 0))?.RemoveStatus(StatusId.MagicVulnerabilityUp));
        // [125.36s] 271|40003353|-1.5822|00|00|114.6792|99.7262|0.0000|6ce58884aa9562d5
        world.Events.Add(125.36f, () => omega_40003353?.SetPosition(new Placement(new Vector3(14.679f, 0.000f, -0.274f), -1.582f)));
        // [125.45s] 22|40003353|歐米茄|7B63|更新|10059F54|ShieldHealer|750003|7620000|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|73012|73012|8750|10000|||114.67|99.72|0.00|-1.58|44|44|0|10000|||114.68|99.73|0.00|-1.58|0000448D|0|8|00||01|7B63|7B63|1.100|3F89|9cad6d8dd09427c2
        // [125.45s] 22|40003353|歐米茄|7B63|更新|1005909E|CasterDps|750003|0|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|114747|114747|7800|10000|||111.35|102.77|0.00|-1.86|44|44|0|10000|||114.68|99.73|0.00|-1.58|0000448D|1|8|00||01|7B63|7B63|1.100|3F89|e8962b62e67bbe9f
        // [125.45s] 22|40003353|歐米茄|7B63|更新|1005F413|MainTank|750003|44B0000|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|112490|115023|8500|10000|||111.22|96.73|0.00|-1.32|44|44|0|10000|||114.68|99.73|0.00|-1.58|0000448D|2|8|00||01|7B63|7B63|1.100|3F89|3539469b58c58437
        // [125.45s] 22|40003353|歐米茄|7B63|更新|1006F2C9|MeleeDpsB|750003|0|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|62326|73182|3300|10000|||110.86|103.07|0.00|-2.35|44|44|0|10000|||114.68|99.73|0.00|-1.58|0000448D|3|8|00||01|7B63|7B63|1.100|3F89|74be448e23805017
        // [125.45s] 22|40003353|歐米茄|7B63|更新|100484C3|MeleeDpsA|750003|80D0000|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|79897|79897|7000|10000|||111.38|94.19|0.00|-1.12|44|44|0|10000|||114.68|99.73|0.00|-1.58|0000448D|4|8|00||01|7B63|7B63|1.100|3F89|e1ef253441fae850
        // [125.45s] 22|40003353|歐米茄|7B63|更新|1004CB37|PhysRangedDps|750003|7F20000|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|72464|79865|10000|10000|||111.50|105.39|0.00|-2.06|44|44|0|10000|||114.68|99.73|0.00|-1.58|0000448D|5|8|00||01|7B63|7B63|1.100|3F89|55f193bcb1945ca2
        // [125.45s] 22|40003353|歐米茄|7B63|更新|1005C8B8|OffTank|750003|9B80000|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|79717|79717|10000|10000|||87.79|88.24|0.00|0.84|44|44|0|10000|||114.68|99.73|0.00|-1.58|0000448D|6|8|00||01|7B63|7B63|1.100|3F89|8e67b9f6f1f19a99
        // [125.45s] 22|40003353|歐米茄|7B63|更新|10045D8E|RegenHealer|750703|0|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|54538|72988|6000|10000|||86.90|112.83|0.00|-2.32|44|44|0|10000|||114.68|99.73|0.00|-1.58|0000448D|7|8|00||01|7B63|7B63|1.100|3F89|ee66c321a764c9d1
        // [125.45s] 264|40003353|7B63|0000448D|1|-0.015|-0.015|-0.015|-1.582|40003353|0b113c0da99886c8
        // [126.57s] 22|40003353|歐米茄|7B56|嚴重錯誤：同步|1004CB37|PhysRangedDps|750003|4B890000|DC0E|B7D0000|1B|7B568000|0|0|0|0|0|0|0|0|0|0|58456|79865|10000|10000|||111.50|105.39|0.00|-2.06|44|44|0|10000|||114.68|99.73|0.00|-1.58|0000449A|0|3|00||01|7B56|7B56|1.100|3F89|55065cbc52fe7481
        world.Events.Add(126.57f, () => omega_40003353?.Cast(ActionId.CriticalSynchronizationBug, castSeconds: 0f, targetId: party.Get(state.At(3, 0))?.GameObjectId));
        // [126.57s] 22|40003353|歐米茄|7B56|嚴重錯誤：同步|1006F2C9|MeleeDpsB|750003|3FB90000|DC0E|B7D0000|1B|7B568000|0|0|0|0|0|0|0|0|0|0|54239|73182|3100|10000|||110.86|103.07|0.00|-1.89|44|44|0|10000|||114.68|99.73|0.00|-1.58|0000449A|1|3|00||01|7B56|7B56|1.100|3F89|6126963c963af41c
        world.Events.Add(126.57f, () => omega_40003353?.Cast(ActionId.CriticalSynchronizationBug, castSeconds: 0f, targetId: party.Get(state.At(0, 0))?.GameObjectId));
        // [126.57s] 22|40003353|歐米茄|7B56|嚴重錯誤：同步|1005909E|CasterDps|750003|2BEC0000|DC0E|B7D0000|1B|7B568000|0|0|0|0|0|0|0|0|0|0|108129|114747|8000|10000|||111.51|102.80|-0.02|2.48|44|44|0|10000|||114.68|99.73|0.00|-1.58|0000449A|2|3|00||01|7B56|7B56|1.100|3F89|ab3e61f0c9de2d46
        world.Events.Add(126.57f, () => omega_40003353?.Cast(ActionId.CriticalSynchronizationBug, castSeconds: 0f, targetId: party.Get(state.At(1, 0))?.GameObjectId));
        // [126.57s] 264|40003353|7B56|0000449A|1|-0.015|-0.015|-0.015|-1.582|1004CB37|b64eec499b1cae3f
        // [126.57s] 26|B7D|魔法受傷加重|0.96|40003353|歐米茄|1005909E|CasterDps|00|114747|44|959622c8d5c3ebe1
        world.Events.Add(126.57f, () => party.Get(state.At(1, 0))?.AddStatus(StatusId.MagicVulnerabilityUp, 0.960f));
        // [126.57s] 26|B7D|魔法受傷加重|0.96|40003353|歐米茄|1004CB37|PhysRangedDps|00|79865|44|b420d4cf46b2bb57
        world.Events.Add(126.57f, () => party.Get(state.At(3, 0))?.AddStatus(StatusId.MagicVulnerabilityUp, 0.960f));
        // [126.57s] 26|B7D|魔法受傷加重|0.96|40003353|歐米茄|1006F2C9|MeleeDpsB|00|73182|44|c23302eaf8c44d8d
        world.Events.Add(126.57f, () => party.Get(state.At(0, 0))?.AddStatus(StatusId.MagicVulnerabilityUp, 0.960f));
        // [127.55s] 30|B7D|魔法受傷加重|0.00|40003353|歐米茄|1005909E|CasterDps|00|114747|44|8e58eb588b815464
        world.Events.Add(127.55f, () => party.Get(state.At(1, 0))?.RemoveStatus(StatusId.MagicVulnerabilityUp));
        // [127.55s] 30|B7D|魔法受傷加重|0.00|40003353|歐米茄|1004CB37|PhysRangedDps|00|79865|44|a4d63aced6162c40
        world.Events.Add(127.55f, () => party.Get(state.At(3, 0))?.RemoveStatus(StatusId.MagicVulnerabilityUp));
        // [127.55s] 30|B7D|魔法受傷加重|0.00|40003353|歐米茄|1006F2C9|MeleeDpsB|00|73182|44|b321b89584353a94
        world.Events.Add(127.55f, () => party.Get(state.At(0, 0))?.RemoveStatus(StatusId.MagicVulnerabilityUp));
        // [169.37s] 21|40003353|歐米茄|7B6D|探測式波動砲|1004CB37|PhysRangedDps|750003|B9340000|DC0E|B7D0000|100000E|9E60000|1B|7B6D8000|0|0|0|0|0|0|0|0|79865|79865|10000|10000|||97.49|110.15|0.00|2.90|44|44|0|10000|||114.68|99.73|0.00|-1.58|000045DB|0|1|00||01|7B6D|7B6D|1.100|3F89|464ff906e10f3d0d
        // [monitors are their own scenario] world.Events.Add(169.37f, () => omega_40003353?.Cast(ActionId.OversampledWaveCannonAoe, castSeconds: 0f, targetId: party.Get(state.At(3, 0))?.GameObjectId));
        // [169.37s] 264|40003353|7B6D|000045DB|0||||-1.582|1004CB37|e7ba874f158d513b
        // [169.37s] 26|B7D|魔法受傷加重|4.96|40003353|歐米茄|1004CB37|PhysRangedDps|00|79865|44|e5038e3e2e34b2f9
        // [monitors are their own scenario] world.Events.Add(169.37f, () => party.Get(state.At(3, 0))?.AddStatus(StatusId.MagicVulnerabilityUp, 4.960f));
        // [170.00s] 30|B7D|魔法受傷加重|0.00|40003353|歐米茄|1004CB37|PhysRangedDps|00|79865|44|d61f24da0487b233
        // [monitors are their own scenario] world.Events.Add(170.00f, () => party.Get(state.At(3, 0))?.RemoveStatus(StatusId.MagicVulnerabilityUp));
    }

    private void Run_Omega_40003354()
    {
        SimEnemy? omega_40003354 = null;
        // [-384.84s] 272|40003354|E0000000|0000|00|757052c0d822bcc8
        // [-384.94s] 03|40003354|歐米茄|00|1|0000|00||7695|9020|44|44|0|10000|||100.00|90.00|0.00|0.00|ce7a50509cf901c6
        world.Events.Add(0f, () => omega_40003354 = world.SpawnEnemy(new EnemySpawnConfig(BNpcBaseId: BNpcBaseId.OmegaHelper, NameId: BNpcNameId.OmegaBeetle, Level: 1, Targetable: false, EnemyList: EnemyListMode.Never, IsVisible: false, Placement: new Placement(new Vector3(0.000f, 0.000f, -10.000f), 0.000f))));  // spawned at -384.94s, before this window opens; hoisted so the helper exists
        // [-384.94s] 261|Add|40003354|BNpcID|233C|BNpcNameID|1E0F|CastTargetID|E0000000|CurrentWorldID|65535|Heading|0.0000|Level|1|MaxHP|44|Name|歐米茄|NPCTargetID|E0000000|PosX|100.0000|PosY|90.0000|PosZ|0.0000|Radius|0.5000|Type|2|WorldID|65535|df9841e77cfe7c54
        // [-203.13s] 271|40003354|-1.0247|00|00|100.0088|100.5432|0.0366|41a33bc288233472
        // [-203.04s] 20|40003354|歐米茄|7E70|火炎放射|40003354|歐米茄|3.700|100.00|90.00|0.00|0.00|f7a8b092e806b215
        // [-203.48s] 261|Change|40003354|CastBuffID|32368|CastDurationCurrent|0.0138|CastDurationMax|3.7000|CastTargetID|40003354|IsCasting1|1|IsCasting2|1|a08aaaf67cac67ee
        // [-199.07s] 21|40003354|歐米茄|7E70|火炎放射|E0000000||0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|||||||||||44|44|0|10000|||100.01|100.54|0.00|-1.02|00003C17|0|0|00||01|7E70|7E70|1.100|5640|a2d6ae794d1b954c
        // [-199.07s] 264|40003354|7E70|00003C17|1|-0.015|-0.015|-0.015|-1.025|40003354|583ffe2862fc3a78
        // [-199.53s] 261|Change|40003354|CastBuffID|0|CastDurationCurrent|0.0000|CastDurationMax|0.0000|CastTargetID|E0000000|IsCasting1|0|IsCasting2|0|ed36bd9bdef1c9ef
        // [-197.55s] 20|40003354|歐米茄|7B0C|導彈命中P|E0000000||2.700|100.01|100.54|0.00|-1.02|7d2e29de7e7a642a
        // [-197.97s] 261|Change|40003354|CastBuffID|31500|CastDurationCurrent|0.0126|CastDurationMax|2.7000|CastGroundTargetX|110.2463|CastGroundTargetY|106.2180|CastGroundTargetZ|-0.0153|IsCasting1|1|IsCasting2|1|71eb7c80e84124a3
        // [-194.55s] 21|40003354|歐米茄|7B0C|導彈命中P|E0000000||0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|||||||||||44|44|0|10000|||100.01|100.54|0.00|-1.02|00003C4E|0|0|00||01|7B0C|7B0C|0.600|5640|5aaf1d15a24ead37
        // [-194.55s] 264|40003354|7B0C|00003C4E|1|110.246|106.218|-0.015|-1.025|E0000000|79db5f3c17523c45
        // [-195.01s] 261|Change|40003354|CastBuffID|0|CastDurationCurrent|0.0000|CastDurationMax|0.0000|IsCasting1|0|IsCasting2|0|ebf46df6d1039d76
        // [-193.53s] 20|40003354|歐米茄|7B0C|導彈命中P|E0000000||2.700|100.01|100.54|0.00|-1.02|7afd7434549a3792
        // [-193.98s] 261|Change|40003354|CastBuffID|31500|CastDurationCurrent|0.0137|CastDurationMax|2.7000|CastGroundTargetX|98.8937|CastGroundTargetY|111.0398|IsCasting1|1|IsCasting2|1|cda103a0ff875a50
        // [-190.53s] 21|40003354|歐米茄|7B0C|導彈命中P|E0000000||0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|||||||||||44|44|0|10000|||100.01|100.54|0.00|-1.02|00003C86|0|0|00||01|7B0C|7B0C|0.600|5640|4833c4d958dd5502
        // [-190.53s] 264|40003354|7B0C|00003C86|1|98.894|111.040|-0.015|-1.025|E0000000|551cf6071e965b42
        // [-190.94s] 261|Change|40003354|CastBuffID|0|CastDurationCurrent|0.0000|CastDurationMax|0.0000|IsCasting1|0|IsCasting2|0|2e2f5f8a41377924
        // [-189.55s] 20|40003354|歐米茄|7B0C|導彈命中P|E0000000||2.700|100.01|100.54|0.00|-1.02|c0d54c9f936c920a
        // [-190.00s] 261|Change|40003354|CastBuffID|31500|CastDurationCurrent|0.0258|CastDurationMax|2.7000|CastGroundTargetX|88.5786|CastGroundTargetY|103.7765|IsCasting1|1|IsCasting2|1|04adf1cd0b82027a
        // [-186.55s] 21|40003354|歐米茄|7B0C|導彈命中P|E0000000||0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|||||||||||44|44|0|10000|||100.01|100.54|0.00|-1.02|00003CAF|0|0|00||01|7B0C|7B0C|0.600|5640|083824c3a1ddce21
        // [-187.00s] 261|Change|40003354|CastBuffID|0|CastDurationCurrent|0.0000|CastDurationMax|0.0000|IsCasting1|0|IsCasting2|0|c109857067eb4fea
        // [-186.55s] 264|40003354|7B0C|00003CAF|1|88.579|103.777|-0.015|-1.025|E0000000|0d007d2f9363e339
        // [-185.56s] 20|40003354|歐米茄|7B0C|導彈命中P|E0000000||2.700|100.01|100.54|0.00|-1.02|95eb3324c99aa742
        // [-185.94s] 261|Change|40003354|CastBuffID|31500|CastDurationCurrent|0.0251|CastDurationMax|2.7000|CastGroundTargetX|107.9270|CastGroundTargetY|108.2627|IsCasting1|1|IsCasting2|1|b2d4a3d2a787b810
        // [-182.57s] 21|40003354|歐米茄|7B0C|導彈命中P|E0000000||0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|||||||||||44|44|0|10000|||100.01|100.54|0.00|-1.02|00003CE8|0|0|00||01|7B0C|7B0C|0.600|5640|94cb8aa2639a4754
        // [-183.06s] 261|Change|40003354|CastBuffID|0|CastDurationCurrent|0.0000|CastDurationMax|0.0000|IsCasting1|0|IsCasting2|0|52bca20f9f854f30
        // [-182.57s] 264|40003354|7B0C|00003CE8|1|107.927|108.263|-0.015|-1.025|E0000000|5aa20fc37175c101
        // [-181.54s] 20|40003354|歐米茄|7B0C|導彈命中P|E0000000||2.700|100.01|100.54|0.00|-1.02|643c734a4fd21609
        // [-182.02s] 261|Change|40003354|CastBuffID|31500|CastDurationCurrent|0.0144|CastDurationMax|2.7000|CastGroundTargetX|97.4594|CastGroundTargetY|111.8334|IsCasting1|1|IsCasting2|1|5e58ebf6eaab8f2c
        // [-178.55s] 21|40003354|歐米茄|7B0C|導彈命中P|E0000000||0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|||||||||||44|44|0|10000|||100.01|100.54|0.00|-1.02|00003D1E|0|0|00||01|7B0C|7B0C|0.600|5640|8aa86521d35e81a1
        // [-178.55s] 264|40003354|7B0C|00003D1E|1|97.459|111.833|-0.015|-1.025|E0000000|1081ebe0e9f63e12
        // [-179.00s] 261|Change|40003354|CastBuffID|0|CastDurationCurrent|0.0000|CastDurationMax|0.0000|IsCasting1|0|IsCasting2|0|06825829d1be6e46
        // [-170.45s] 271|40003354|-1.6930|00|00|100.0088|100.5432|0.0366|287f1c4fcbe55623
        // [-170.36s] 21|40003354|歐米茄|7B11|波動砲P|10059F54|ShieldHealer|750003|75AE0000|DC0E|B7D0000|1B|7B118000|0|0|0|0|0|0|0|0|0|0|54681|73012|9600|10000|||91.23|99.44|0.00|1.54|44|44|0|10000|||100.01|100.54|0.00|-1.69|00003D55|0|1|00||01|7B11|7B11|1.100|3B05|e923d33b6a32f46b
        // [-170.36s] 264|40003354|7B11|00003D55|0||||-1.693|40003354|a1e548b016628722
        // [-170.36s] 26|B7D|魔法受傷加重|9.96|40003354|歐米茄|10059F54|ShieldHealer|00|73012|44|db0eb245773dfef7
        // [-169.38s] 271|40003354|-1.6931|00|00|100.0088|100.5432|0.0366|8f10af65f1b3ea00
        // [-161.41s] 271|40003354|0.0123|00|00|100.0088|100.5432|0.0366|55c690707e2d2fa4
        // [-161.32s] 21|40003354|歐米茄|7B11|波動砲P|10045D8E|RegenHealer|750003|7DC60000|DC0E|B7D0000|1B|7B118000|0|0|0|0|0|0|0|0|0|0|72988|72988|2600|10000|||100.11|108.54|0.00|0.27|44|44|0|10000|||100.01|100.54|0.00|0.01|00003D94|0|1|00||01|7B11|7B11|1.100|8080|16a625851f8d1635
        // [-161.32s] 264|40003354|7B11|00003D94|0||||0.012|40003354|1b44144379107c84
        // [-161.32s] 26|B7D|魔法受傷加重|9.96|40003354|歐米茄|10045D8E|RegenHealer|00|72988|44|f2f3f813dd1a6875
        // [-160.38s] 30|B7D|魔法受傷加重|0.00|40003354|歐米茄|10059F54|ShieldHealer|00|73012|44|c307f3ec580338c4
        // [-151.34s] 30|B7D|魔法受傷加重|0.00|40003354|歐米茄|10045D8E|RegenHealer|00|72988|44|a5ae0445452b9cc7
        // [-103.06s] 261|Change|40003354|BNpcNameID|1DD3|1cca0a4fe9e9f394
        // [-102.47s] 21|40003354|歐米茄|7B2F|歐米茄・中火焰|1004CB37|PhysRangedDps|150003|7C8B0000|DC0E|B7D0000|1B|7B2F8000|0|0|0|0|0|0|0|0|0|0|79865|79865|10000|10000|||105.97|82.02|0.00|2.97|44|44|0|10000|||100.01|100.54|0.00|0.01|00003F03|0|1|00||01|7B2F|7B2F|1.100|8080|7e337be0df1cf049
        // [-102.47s] 264|40003354|7B2F|00003F03|0||||0.012|1004CB37|088d885596e741e5
        // [-102.47s] 26|B7D|魔法受傷加重|1.96|40003354|歐米茄|1004CB37|PhysRangedDps|00|79865|44|abf070eca6c91598
        // [-100.51s] 30|B7D|魔法受傷加重|0.00|40003354|歐米茄|1004CB37|PhysRangedDps|00|79865|44|bf5e708dde8c82ca
        // [25.48s] 261|Change|40003354|BNpcNameID|1DD4|d16ad7e8937a6216
        // [26.02s] 21|40003354|歐米茄|7B53|狙擊式波動砲|10059F54|ShieldHealer|750003|CAF90000|DC0E|B7D0000|1B|7B538000|0|0|0|0|0|0|0|0|0|0|73012|73012|10000|10000|||84.47|96.27|0.00|2.69|44|44|0|10000|||100.01|100.54|0.00|0.01|000041A1|0|1|00||01|7B53|7B53|1.100|8080|578035c7b1e77289
        // [26.02s] 264|40003354|7B53|000041A1|0||||0.012|10059F54|584d0ef03ac6184c
        // [26.02s] 26|B7D|魔法受傷加重|1.96|40003354|歐米茄|10059F54|ShieldHealer|00|73012|44|e4c98690c7cb9896
        // [27.99s] 30|B7D|魔法受傷加重|0.00|40003354|歐米茄|10059F54|ShieldHealer|00|73012|44|3f00b3d012a5e69c
        // [63.38s] 22|40003354|歐米茄|7B56|嚴重錯誤：同步|1005F413|MainTank|750003|52A0000|DC0E|B7D0000|1B|7B568000|0|0|0|0|0|0|0|0|0|0|115023|115023|8300|10000|||87.79|103.26|0.00|1.83|44|44|0|10000|||100.01|100.54|0.00|0.01|000042B3|0|2|00||01|7B56|7B56|1.100|8080|9e714898de6867b1
        world.Events.Add(63.38f, () => omega_40003354?.Cast(ActionId.CriticalSynchronizationBug, castSeconds: 0f, targetId: party.Get(state.At(0, 1))?.GameObjectId));
        // [63.38s] 22|40003354|歐米茄|7B56|嚴重錯誤：同步|10045D8E|RegenHealer|750003|321D0000|DC0E|B7D0000|1B|7B568000|0|0|0|0|0|0|0|0|0|0|72988|72988|8400|10000|||90.49|104.97|0.00|2.05|44|44|0|10000|||100.01|100.54|0.00|0.01|000042B3|1|2|00||01|7B56|7B56|1.100|8080|6970a828d40fc8b8
        world.Events.Add(63.38f, () => omega_40003354?.Cast(ActionId.CriticalSynchronizationBug, castSeconds: 0f, targetId: party.Get(state.At(2, 1))?.GameObjectId));
        // [63.38s] 264|40003354|7B56|000042B3|1|-0.015|-0.015|-0.015|0.012|1005F413|db203bf92e8877fc
        // [63.38s] 26|B7D|魔法受傷加重|1.00|40003354|歐米茄|10045D8E|RegenHealer|00|72988|44|51c115350d57e9bd
        world.Events.Add(63.38f, () => party.Get(state.At(2, 1))?.AddStatus(StatusId.MagicVulnerabilityUp, 1.000f));
        // [63.38s] 26|B7D|魔法受傷加重|0.96|40003354|歐米茄|1005F413|MainTank|00|115023|44|5a9f5cc757cf7ca9
        world.Events.Add(63.38f, () => party.Get(state.At(0, 1))?.AddStatus(StatusId.MagicVulnerabilityUp, 0.960f));
        // [64.36s] 30|B7D|魔法受傷加重|0.00|40003354|歐米茄|10045D8E|RegenHealer|00|72988|44|9ae297475b8060e2
        world.Events.Add(64.36f, () => party.Get(state.At(2, 1))?.RemoveStatus(StatusId.MagicVulnerabilityUp));
        // [64.36s] 30|B7D|魔法受傷加重|0.00|40003354|歐米茄|1005F413|MainTank|00|115023|44|8e33a4bce3afccae
        world.Events.Add(64.36f, () => party.Get(state.At(0, 1))?.RemoveStatus(StatusId.MagicVulnerabilityUp));
        // [69.37s] 21|40003354|歐米茄|7B5B|嚴重錯誤：性能|10059F54|ShieldHealer|1B|7B5B8000|0|0|0|0|0|0|0|0|0|0|0|0|0|0|40533|73012|10000|10000|||97.03|83.82|0.00|0.18|44|44|0|10000|||100.01|100.54|0.00|0.01|000042E8|0|1|00||01|7B5B|7B5B|1.100|8080|cdefe25f141abe93
        // [69.37s] 264|40003354|7B5B|000042E8|0||||0.012|10059F54|204be14e726bf9dd
        // [84.43s] 22|40003354|歐米茄|7B56|嚴重錯誤：同步|10045D8E|RegenHealer|750003|915A0000|DC0E|B7D0000|1B|7B568000|0|0|0|0|0|0|0|0|0|0|72988|72988|1200|10000|||104.12|110.99|0.00|-2.78|44|44|0|10000|||100.01|100.54|0.00|0.01|00004356|0|2|00||01|7B56|7B56|1.100|8080|82af72d8ca5b154b
        world.Events.Add(84.43f, () => omega_40003354?.Cast(ActionId.CriticalSynchronizationBug, castSeconds: 0f, targetId: party.Get(state.At(2, 1))?.GameObjectId));
        // [84.43s] 22|40003354|歐米茄|7B56|嚴重錯誤：同步|1005909E|CasterDps|750003|2D240000|DC0E|B7D0000|1B|7B568000|0|0|0|0|0|0|0|0|0|0|114747|114747|5800|10000|||105.42|109.35|-0.02|2.15|44|44|0|10000|||100.01|100.54|0.00|0.01|00004356|1|2|00||01|7B56|7B56|1.100|8080|867c451a1274cfc4
        world.Events.Add(84.43f, () => omega_40003354?.Cast(ActionId.CriticalSynchronizationBug, castSeconds: 0f, targetId: party.Get(state.At(1, 0))?.GameObjectId));
        // [84.43s] 264|40003354|7B56|00004356|1|-0.015|-0.015|-0.015|0.012|10045D8E|f55a3513af4132a9
        // [84.43s] 26|B7D|魔法受傷加重|1.00|40003354|歐米茄|1005909E|CasterDps|00|114747|44|7be2a656cacfd971
        world.Events.Add(84.43f, () => party.Get(state.At(1, 0))?.AddStatus(StatusId.MagicVulnerabilityUp, 1.000f));
        // [84.43s] 26|B7D|魔法受傷加重|0.96|40003354|歐米茄|10045D8E|RegenHealer|00|72988|44|0af77a29e562916b
        world.Events.Add(84.43f, () => party.Get(state.At(2, 1))?.AddStatus(StatusId.MagicVulnerabilityUp, 0.960f));
        // [85.42s] 30|B7D|魔法受傷加重|0.00|40003354|歐米茄|10045D8E|RegenHealer|00|72988|44|a6faf80a95c54545
        world.Events.Add(85.42f, () => party.Get(state.At(2, 1))?.RemoveStatus(StatusId.MagicVulnerabilityUp));
        // [85.42s] 30|B7D|魔法受傷加重|0.00|40003354|歐米茄|1005909E|CasterDps|00|114747|44|ec8472074ebb4913
        world.Events.Add(85.42f, () => party.Get(state.At(1, 0))?.RemoveStatus(StatusId.MagicVulnerabilityUp));
        // [105.50s] 22|40003354|歐米茄|7B57|嚴重錯誤：上溢|1005F413|MainTank|750003|0|DC0E|B7D0000|1B|7B578000|0|0|0|0|0|0|0|0|0|0|115023|115023|7400|10000|||113.69|87.11|0.00|-0.82|44|44|0|10000|||100.01|100.54|0.00|0.01|000043FA|0|2|00||01|7B57|7B57|1.100|8080|aa8dcfbd5f3e7d67
        world.Events.Add(105.50f, () => omega_40003354?.Cast(ActionId.CriticalOverflowBug, castSeconds: 0f, targetId: party.Get(state.At(0, 1))?.GameObjectId));
        // [105.50s] 22|40003354|歐米茄|7B57|嚴重錯誤：上溢|1005C8B8|OffTank|A10|F0D0000|750003|47790000|DC0E|B7D0000|1B|7B578000|0|0|0|0|0|0|0|0|79717|79717|10000|10000|||101.84|85.82|0.00|-3.04|44|44|0|10000|||100.01|100.54|0.00|0.01|000043FA|1|2|00||01|7B57|7B57|1.100|8080|3b0cf76c01fc6c94
        world.Events.Add(105.50f, () => omega_40003354?.Cast(ActionId.CriticalOverflowBug, castSeconds: 0f, targetId: party.Get(state.At(2, 0))?.GameObjectId));
        // [105.50s] 264|40003354|7B57|000043FA|1|-0.015|-0.015|-0.015|0.012|1005F413|973132e699a48ba4
        // [105.50s] 26|B7D|魔法受傷加重|1.00|40003354|歐米茄|1005C8B8|OffTank|00|79717|44|403f4c48eeab88b9
        world.Events.Add(105.50f, () => party.Get(state.At(2, 0))?.AddStatus(StatusId.MagicVulnerabilityUp, 1.000f));
        // [105.50s] 26|B7D|魔法受傷加重|0.96|40003354|歐米茄|1005F413|MainTank|00|115023|44|17deb847db57e670
        world.Events.Add(105.50f, () => party.Get(state.At(0, 1))?.AddStatus(StatusId.MagicVulnerabilityUp, 0.960f));
        // [106.48s] 30|B7D|魔法受傷加重|0.00|40003354|歐米茄|1005F413|MainTank|00|115023|44|2429e8110e26096e
        world.Events.Add(106.48f, () => party.Get(state.At(0, 1))?.RemoveStatus(StatusId.MagicVulnerabilityUp));
        // [106.48s] 30|B7D|魔法受傷加重|0.00|40003354|歐米茄|1005C8B8|OffTank|00|79717|44|7ee84df4d1517c5f
        world.Events.Add(106.48f, () => party.Get(state.At(2, 0))?.RemoveStatus(StatusId.MagicVulnerabilityUp));
        // [125.36s] 271|40003354|-1.8578|00|00|111.3709|102.7969|0.0000|b445364b82b5600e
        world.Events.Add(125.36f, () => omega_40003354?.SetPosition(new Placement(new Vector3(11.371f, 0.000f, 2.797f), -1.858f)));
        // [125.45s] 22|40003354|歐米茄|7B63|更新|1005909E|CasterDps|750003|19DA0000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|114747|114747|7800|10000|||111.35|102.77|0.00|-1.86|44|44|0|10000|||111.37|102.80|0.00|-1.86|0000448E|0|8|00||01|7B63|7B63|1.100|344E|c46a019d3571ed05
        // [125.45s] 22|40003354|歐米茄|7B63|更新|1006F2C9|MeleeDpsB|750003|22720000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|62326|73182|3300|10000|||110.86|103.07|0.00|-2.35|44|44|0|10000|||111.37|102.80|0.00|-1.86|0000448E|1|8|00||01|7B63|7B63|1.100|344E|bccc66776a430928
        // [125.45s] 22|40003354|歐米茄|7B63|更新|1004CB37|PhysRangedDps|750003|31E40000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|72464|79865|10000|10000|||111.50|105.39|0.00|-2.06|44|44|0|10000|||111.37|102.80|0.00|-1.86|0000448E|2|8|00||01|7B63|7B63|1.100|344E|12a3eed1871baa85
        // [125.45s] 22|40003354|歐米茄|7B63|更新|10059F54|ShieldHealer|750003|2FD80000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|73012|73012|8750|10000|||114.67|99.72|0.00|-1.58|44|44|0|10000|||111.37|102.80|0.00|-1.86|0000448E|3|8|00||01|7B63|7B63|1.100|344E|1f53f2bf6166dbba
        // [125.45s] 22|40003354|歐米茄|7B63|更新|1005F413|MainTank|750003|18BF0000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|112490|115023|8500|10000|||111.22|96.73|0.00|-1.32|44|44|0|10000|||111.37|102.80|0.00|-1.86|0000448E|4|8|00||01|7B63|7B63|1.100|344E|6ed55929bb3d4407
        // [125.45s] 22|40003354|歐米茄|7B63|更新|100484C3|MeleeDpsA|750003|32C40000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|79897|79897|7000|10000|||111.38|94.19|0.00|-1.12|44|44|0|10000|||111.37|102.80|0.00|-1.86|0000448E|5|8|00||01|7B63|7B63|1.100|344E|b6da427e00076cde
        // [125.45s] 22|40003354|歐米茄|7B63|更新|10045D8E|RegenHealer|750703|0|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|54538|72988|6000|10000|||86.90|112.83|0.00|-2.32|44|44|0|10000|||111.37|102.80|0.00|-1.86|0000448E|6|8|00||01|7B63|7B63|1.100|344E|ad9c41a96d472314
        // [125.45s] 22|40003354|歐米茄|7B63|更新|1005C8B8|OffTank|750003|39FA0000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|79717|79717|10000|10000|||87.79|88.24|0.00|0.84|44|44|0|10000|||111.37|102.80|0.00|-1.86|0000448E|7|8|00||01|7B63|7B63|1.100|344E|936fe140b5746f1d
        // [125.45s] 264|40003354|7B63|0000448E|1|-0.015|-0.015|-0.015|-1.858|40003354|1fe596bd894373b8
        // [125.45s] 26|DBC|魔法受傷加重|0.96|40003354|歐米茄|10045D8E|RegenHealer|02|72988|44|347c1a717a97828f
        // [125.45s] 26|9E2|破滅之印：參|0.96|40003354|歐米茄|10045D8E|RegenHealer|02|72988|44|8256a3d29cc08fcd
        // [125.45s] 26|DBC|魔法受傷加重|0.96|40003354|歐米茄|1005F413|MainTank|02|115023|44|7f8472fa0cfdd049
        // [125.45s] 26|9E2|破滅之印：參|0.96|40003354|歐米茄|1005F413|MainTank|02|115023|44|1ab64a2b79fb98e1
        // [125.45s] 26|DBC|魔法受傷加重|0.96|40003354|歐米茄|1005909E|CasterDps|02|114747|44|00007447c7d90d4b
        // [125.45s] 26|9E2|破滅之印：參|0.96|40003354|歐米茄|1005909E|CasterDps|02|114747|44|0eaf2a75a04e42d9
        // [125.45s] 26|DBC|魔法受傷加重|0.96|40003354|歐米茄|1004CB37|PhysRangedDps|02|79865|44|ee0242edb4341e0d
        // [125.45s] 26|9E2|破滅之印：參|0.96|40003354|歐米茄|1004CB37|PhysRangedDps|02|79865|44|53c1b8a329989b22
        // [125.45s] 26|DBC|魔法受傷加重|0.96|40003354|歐米茄|10059F54|ShieldHealer|02|73012|44|3fa8d218cc7f77c7
        // [125.45s] 26|9E2|破滅之印：參|0.96|40003354|歐米茄|10059F54|ShieldHealer|02|73012|44|95b30378dd5b705c
        // [125.45s] 26|DBC|魔法受傷加重|0.96|40003354|歐米茄|1005C8B8|OffTank|02|79717|44|a44e889938c2207d
        // [125.45s] 26|9E2|破滅之印：參|0.96|40003354|歐米茄|1005C8B8|OffTank|02|79717|44|f3d3fc62c0e92ea1
        // [125.45s] 26|DBC|魔法受傷加重|0.96|40003354|歐米茄|1006F2C9|MeleeDpsB|02|73182|44|5672f2fe0d4076d9
        // [125.45s] 26|9E2|破滅之印：參|0.96|40003354|歐米茄|1006F2C9|MeleeDpsB|02|73182|44|7e4e7bcd8ac53c86
        // [125.45s] 26|DBC|魔法受傷加重|0.96|40003354|歐米茄|100484C3|MeleeDpsA|02|79897|44|e9b53b7194353b7f
        // [125.45s] 26|9E2|破滅之印：參|0.96|40003354|歐米茄|100484C3|MeleeDpsA|02|79897|44|da67feb03b9c61de
        // [126.43s] 30|DBC|魔法受傷加重|0.00|40003354|歐米茄|10045D8E|RegenHealer|02|72988|44|717d1c307edc26a6
        // [126.43s] 30|9E2|破滅之印：參|0.00|40003354|歐米茄|10045D8E|RegenHealer|02|72988|44|6da8e2f6c143befc
        // [126.43s] 30|DBC|魔法受傷加重|0.00|40003354|歐米茄|1005F413|MainTank|02|115023|44|0f8d05ab057b9c0a
        // [126.43s] 30|9E2|破滅之印：參|0.00|40003354|歐米茄|1005F413|MainTank|02|115023|44|9ebca5e698134237
        // [126.43s] 30|DBC|魔法受傷加重|0.00|40003354|歐米茄|1005909E|CasterDps|02|114747|44|1d154638d1dfebd6
        // [126.43s] 30|9E2|破滅之印：參|0.00|40003354|歐米茄|1005909E|CasterDps|02|114747|44|599e0073db418c59
        // [126.43s] 30|DBC|魔法受傷加重|0.00|40003354|歐米茄|1004CB37|PhysRangedDps|02|79865|44|97aa8837fb149f08
        // [126.43s] 30|9E2|破滅之印：參|0.00|40003354|歐米茄|1004CB37|PhysRangedDps|02|79865|44|9aa50e291d1fc38a
        // [126.43s] 30|DBC|魔法受傷加重|0.00|40003354|歐米茄|10059F54|ShieldHealer|02|73012|44|cc61cbf3071f8194
        // [126.43s] 30|9E2|破滅之印：參|0.00|40003354|歐米茄|10059F54|ShieldHealer|02|73012|44|1acf5319ad719b73
        // [126.43s] 30|DBC|魔法受傷加重|0.00|40003354|歐米茄|1005C8B8|OffTank|02|79717|44|672be11f419a4d6a
        // [126.43s] 30|9E2|破滅之印：參|0.00|40003354|歐米茄|1005C8B8|OffTank|02|79717|44|cb09e30d845ee5c5
        // [126.43s] 30|DBC|魔法受傷加重|0.00|40003354|歐米茄|1006F2C9|MeleeDpsB|02|73182|44|f3628352870f04b9
        // [126.43s] 30|9E2|破滅之印：參|0.00|40003354|歐米茄|1006F2C9|MeleeDpsB|02|73182|44|9bd550f355c4ae8f
        // [126.43s] 30|DBC|魔法受傷加重|0.00|40003354|歐米茄|100484C3|MeleeDpsA|02|79897|44|ffc3816da6c360a4
        // [126.43s] 30|9E2|破滅之印：參|0.00|40003354|歐米茄|100484C3|MeleeDpsA|02|79897|44|d97a7a5c8791aca6
        // [126.57s] 21|40003354|歐米茄|7B57|嚴重錯誤：上溢|10045D8E|RegenHealer|750003|45010000|DC0E|B7D0000|1B|7B578000|0|0|0|0|0|0|0|0|0|0|55267|72988|6000|10000|||86.90|112.83|0.00|2.35|44|44|0|10000|||111.37|102.80|0.00|-1.86|0000449C|0|1|00||01|7B57|7B57|1.100|344E|d844189c735e3fc3
        world.Events.Add(126.57f, () => omega_40003354?.Cast(ActionId.CriticalOverflowBug, castSeconds: 0f, targetId: party.Get(state.At(2, 1))?.GameObjectId));
        // [126.57s] 264|40003354|7B57|0000449C|0||||-1.858|10045D8E|21ff10c887f64ca2
        // [126.57s] 26|B7D|魔法受傷加重|0.96|40003354|歐米茄|10045D8E|RegenHealer|00|72988|44|55b099a00f267096
        world.Events.Add(126.57f, () => party.Get(state.At(2, 1))?.AddStatus(StatusId.MagicVulnerabilityUp, 0.960f));
        // [127.55s] 30|B7D|魔法受傷加重|0.00|40003354|歐米茄|10045D8E|RegenHealer|00|72988|44|ab3df4e6f97f2128
        world.Events.Add(127.55f, () => party.Get(state.At(2, 1))?.RemoveStatus(StatusId.MagicVulnerabilityUp));
        // [169.37s] 21|40003354|歐米茄|7B6D|探測式波動砲|10045D8E|RegenHealer|750003|B4540000|DC0E|B7D0000|100000E|9E60000|1B|7B6D8000|0|0|0|0|0|0|0|0|72988|72988|1200|10000|||98.58|118.84|0.00|3.07|44|44|0|10000|||111.37|102.80|0.00|-1.86|000045E0|0|1|00||01|7B6D|7B6D|1.100|344E|a3e4f2e38a9b1929
        // [monitors are their own scenario] world.Events.Add(169.37f, () => omega_40003354?.Cast(ActionId.OversampledWaveCannonAoe, castSeconds: 0f, targetId: party.Get(state.At(2, 1))?.GameObjectId));
        // [169.37s] 264|40003354|7B6D|000045E0|0||||-1.858|10045D8E|ea621721d0d959f6
        // [169.37s] 26|B7D|魔法受傷加重|4.96|40003354|歐米茄|10045D8E|RegenHealer|00|72988|44|521b8efc358ecf10
        // [monitors are their own scenario] world.Events.Add(169.37f, () => party.Get(state.At(2, 1))?.AddStatus(StatusId.MagicVulnerabilityUp, 4.960f));
        // [170.00s] 30|B7D|魔法受傷加重|0.00|40003354|歐米茄|10045D8E|RegenHealer|00|72988|44|2d8724e969a94da7
        // [monitors are their own scenario] world.Events.Add(170.00f, () => party.Get(state.At(2, 1))?.RemoveStatus(StatusId.MagicVulnerabilityUp));
    }

    private void Run_Omega_40003355()
    {
        SimEnemy? omega_40003355 = null;
        // [-384.94s] 261|Add|40003355|BNpcID|233C|BNpcNameID|1E0F|CastTargetID|E0000000|CurrentWorldID|65535|Heading|0.0000|Level|1|MaxHP|44|Name|歐米茄|NPCTargetID|E0000000|PosX|100.0000|PosY|90.0000|PosZ|0.0000|Radius|0.5000|Type|2|WorldID|65535|7b097402d93de8ef
        // [-103.06s] 261|Change|40003355|BNpcNameID|1DD3|Name|歐米茄|a4d7f37bc88ffa5d
        // [-103.06s] 261|Change|40003355|BNpcNameID|1DD3|Name|歐米茄|470df03a334516fa
        // [-103.06s] 03|40003355|歐米茄|00|1|0000|00||7635|9020|44|44|0|10000|||100.00|87.00|0.00|0.00|b9540092e7442656
        world.Events.Add(0f, () => omega_40003355 = world.SpawnEnemy(new EnemySpawnConfig(BNpcBaseId: BNpcBaseId.OmegaHelper, NameId: BNpcNameId.OmegaM_1DD3, Level: 1, Targetable: false, EnemyList: EnemyListMode.Never, IsVisible: false, Placement: new Placement(new Vector3(0.000f, 0.000f, -13.000f), 0.000f))));  // spawned at -103.06s, before this window opens; hoisted so the helper exists
        // [-102.47s] 21|40003355|歐米茄|7B2F|歐米茄・中火焰|10045D8E|RegenHealer|150003|6E360000|DC0E|B7D0000|1B|7B2F8000|0|0|0|0|0|0|0|0|0|0|72988|72988|10000|10000|||93.53|118.25|0.00|-0.23|44|44|0|10000|||100.00|87.00|0.00|0.00|00003EFF|0|1|00||01|7B2F|7B2F|1.100|7FFF|7d538126081ba794
        // [-102.47s] 264|40003355|7B2F|00003EFF|0||||0.000|10045D8E|950e96ed4d6e9034
        // [-102.47s] 26|B7D|魔法受傷加重|1.96|40003355|歐米茄|10045D8E|RegenHealer|00|72988|44|37393484bef71c41
        // [-100.51s] 30|B7D|魔法受傷加重|0.00|40003355|歐米茄|10045D8E|RegenHealer|00|72988|44|1bf58978cdfacd1b
        // [25.48s] 261|Change|40003355|BNpcNameID|1DD4|a65a6c0b12623d8a
        // [25.48s] 261|Change|40003355|BNpcNameID|1DD4|d7dbc53f5e8970ac
        // [26.02s] 22|40003355|歐米茄|7B54|狙擊式大功率波動砲|1004CB37|PhysRangedDps|750003|DF730000|DC0E|B7D0000|1B|7B548000|0|0|0|0|0|0|0|0|0|0|79865|79865|10000|10000|||111.27|86.93|0.00|0.50|44|44|0|10000|||100.00|87.00|0.00|0.00|0000419F|0|2|00||01|7B54|7B54|1.100|7FFF|162eb5a1e1892af3
        // [26.02s] 22|40003355|歐米茄|7B54|狙擊式大功率波動砲|1006F2C9|MeleeDpsB|750003|D0470000|DC0E|B7D0000|1B|7B548000|0|0|0|0|0|0|0|0|0|0|73182|73182|4500|10000|||112.09|88.22|0.00|0.24|44|44|0|10000|||100.00|87.00|0.00|0.00|0000419F|1|2|00||01|7B54|7B54|1.100|7FFF|b0727b9cb4a326f2
        // [26.02s] 264|40003355|7B54|0000419F|1|-0.015|-0.015|-0.015|0.000|1004CB37|17cf17af9103ce15
        // [26.02s] 26|B7D|魔法受傷加重|1.96|40003355|歐米茄|1004CB37|PhysRangedDps|00|79865|44|786cdae2e9c4dada
        // [26.02s] 26|B7D|魔法受傷加重|1.96|40003355|歐米茄|1006F2C9|MeleeDpsB|00|73182|44|cedc3a83f022644a
        // [27.99s] 30|B7D|魔法受傷加重|0.00|40003355|歐米茄|1004CB37|PhysRangedDps|00|79865|44|ce0767ffe85c218a
        // [27.99s] 30|B7D|魔法受傷加重|0.00|40003355|歐米茄|1006F2C9|MeleeDpsB|00|73182|44|72e8ca7e6b86db00
        // [53.31s] 271|40003355|-1.5709|00|00|114.0000|100.0000|0.0000|b0c6f8dbc520f227
        world.Events.Add(53.31f, () => omega_40003355?.SetPosition(new Placement(new Vector3(14.000f, 0.000f, 0.000f), -1.571f)));
        // [53.40s] 20|40003355|歐米茄|7B60|潛在錯誤：性能|40003355|歐米茄|9.700|114.00|100.00|0.00|-1.57|4610b151a4b7a148
        world.Events.Add(53.40f, () => omega_40003355?.Cast(ActionId.LatentDefectPerformance, targetLocation: new Vector3(13.970f, -0.015f, -0.008f), castSeconds: 9.700f, targetId: omega_40003355?.GameObjectId));
        // [53.03s] 261|Change|40003355|CastBuffID|31584|CastDurationCurrent|0.0379|CastDurationMax|9.7000|CastTargetID|40003355|IsCasting1|1|IsCasting2|1|5a010b64ec1a14f9
        // [63.38s] 21|40003355|歐米茄|7B60|潛在錯誤：性能|1005909E|CasterDps|3|0|E|D6B0000|1B|7B608000|0|0|0|0|0|0|0|0|0|0|110413|114747|3200|10000|||115.65|101.46|0.00|-1.66|44|44|0|10000|||114.00|100.00|0.00|-1.57|000042B4|0|1|00||01|7B60|7B60|1.100|3FFF|88098593b64eaf88
        // [63.38s] 264|40003355|7B60|000042B4|0||||-1.571|40003355|0a1b49c4274c9194
        // [62.94s] 261|Change|40003355|CastBuffID|0|CastDurationCurrent|0.0000|CastDurationMax|0.0000|CastTargetID|E0000000|IsCasting1|0|IsCasting2|0|5c8ffdf2dc793e0f
        // [64.00s] 26|D6B|潛在錯誤：效能|10.00|40003355|歐米茄|1005909E|CasterDps|00|114747|44|74f0e29a2eaaae91
        // [69.37s] 21|40003355|歐米茄|7B5B|嚴重錯誤：性能|1005909E|CasterDps|1B|7B5B8000|0|0|0|0|0|0|0|0|0|0|0|0|0|0|78096|114747|4200|10000|||113.94|100.11|0.00|-1.58|44|44|0|10000|||114.00|100.00|0.00|-1.57|000042E6|0|1|00||01|7B5B|7B5B|1.100|3FFF|cc10cdee245c8a22
        // [69.37s] 264|40003355|7B5B|000042E6|0||||-1.571|1005909E|a5b523a2128c0330
        // [69.37s] 30|D6B|潛在錯誤：效能|0.00|40003355|歐米茄|1005909E|CasterDps|00|114747|44|e477e9b6ec9d8bd9
        // [74.37s] 271|40003355|0.0000|00|00|100.0000|86.0000|0.0000|256f0432c104a133
        world.Events.Add(74.37f, () => omega_40003355?.SetPosition(new Placement(new Vector3(0.000f, 0.000f, -14.000f), 0.000f)));
        // [74.46s] 20|40003355|歐米茄|7B60|潛在錯誤：性能|40003355|歐米茄|9.700|100.00|86.00|0.00|0.00|5fce0f27187906b9
        world.Events.Add(74.46f, () => omega_40003355?.Cast(ActionId.LatentDefectPerformance, targetLocation: new Vector3(-0.008f, -0.015f, -14.015f), castSeconds: 9.700f, targetId: omega_40003355?.GameObjectId));
        // [74.11s] 261|Change|40003355|CastBuffID|31584|CastDurationCurrent|0.0120|CastDurationMax|9.7000|CastTargetID|40003355|IsCasting1|1|IsCasting2|1|76cf605e9f32a797
        // [84.43s] 21|40003355|歐米茄|7B60|潛在錯誤：性能|100484C3|MeleeDpsA|3|0|E|D6B0000|1B|7B608000|0|0|0|0|0|0|0|0|0|0|79897|79897|4200|10000|||99.93|84.18|0.00|0.00|44|44|0|10000|||100.00|86.00|0.00|0.00|00004357|0|1|00||01|7B60|7B60|1.100|7FFF|10e5a1710c0183d1
        // [84.43s] 264|40003355|7B60|00004357|0||||0.000|40003355|00b7ab9adffcaaa2
        // [84.05s] 261|Change|40003355|CastBuffID|0|CastDurationCurrent|0.0000|CastDurationMax|0.0000|CastTargetID|E0000000|IsCasting1|0|IsCasting2|0|caaa19e4c1a2e096
        // [85.06s] 26|D6B|潛在錯誤：效能|10.00|40003355|歐米茄|100484C3|MeleeDpsA|00|79897|44|5318b962666b7dd3
        // [92.53s] 30|D6B|潛在錯誤：效能|0.00|40003355|歐米茄|100484C3|MeleeDpsA|00|79897|44|f583e048ae1bba89
        // [95.43s] 271|40003355|-2.3563|00|00|109.8995|109.8995|0.0000|28ec019e4375150e
        world.Events.Add(95.43f, () => omega_40003355?.SetPosition(new Placement(new Vector3(9.900f, 0.000f, 9.900f), -2.356f)));
        // [95.52s] 20|40003355|歐米茄|7B60|潛在錯誤：性能|40003355|歐米茄|9.700|109.90|109.90|0.00|-2.36|12875fb57d51077f
        world.Events.Add(95.52f, () => omega_40003355?.Cast(ActionId.LatentDefectPerformance, targetLocation: new Vector3(9.880f, -0.015f, 9.880f), castSeconds: 9.700f, targetId: omega_40003355?.GameObjectId));
        // [95.09s] 261|Change|40003355|CastBuffID|31584|CastDurationCurrent|0.0137|CastDurationMax|9.7000|CastTargetID|40003355|IsCasting1|1|IsCasting2|1|723dc0438f977452
        // [105.50s] 21|40003355|歐米茄|7B60|潛在錯誤：性能|1006F2C9|MeleeDpsB|3|0|E|D6B0000|1B|7B608000|0|0|0|0|0|0|0|0|0|0|73182|73182|1450|10000|||110.39|109.65|0.00|-0.08|44|44|0|10000|||109.90|109.90|0.00|-2.36|000043FB|0|1|00||01|7B60|7B60|1.100|1FFF|8e28dc98e17754c1
        // [105.50s] 264|40003355|7B60|000043FB|0||||-2.356|40003355|a11fe8db73bc44d7
        // [105.07s] 261|Change|40003355|CastBuffID|0|CastDurationCurrent|0.0000|CastDurationMax|0.0000|CastTargetID|E0000000|IsCasting1|0|IsCasting2|0|d01c83006c0599c0
        // [106.12s] 26|D6B|潛在錯誤：效能|10.00|40003355|歐米茄|1006F2C9|MeleeDpsB|00|73182|44|5778877cf638dbc7
        // [113.90s] 30|D6B|潛在錯誤：效能|0.00|40003355|歐米茄|1006F2C9|MeleeDpsB|00|73182|44|c08c854d72d3cfbd
        // [116.50s] 271|40003355|0.7854|00|00|90.1005|90.1005|0.0000|59953651b83243dc
        world.Events.Add(116.50f, () => omega_40003355?.SetPosition(new Placement(new Vector3(-9.900f, 0.000f, -9.900f), 0.785f)));
        // [116.59s] 20|40003355|歐米茄|7B60|潛在錯誤：性能|40003355|歐米茄|9.700|90.10|90.10|0.00|0.79|d00b275813e76a89
        world.Events.Add(116.59f, () => omega_40003355?.Cast(ActionId.LatentDefectPerformance, targetLocation: new Vector3(-9.926f, -0.015f, -9.926f), castSeconds: 9.700f, targetId: omega_40003355?.GameObjectId));
        // [116.22s] 261|Change|40003355|CastBuffID|31584|CastDurationCurrent|0.0269|CastDurationMax|9.7000|CastTargetID|40003355|IsCasting1|1|IsCasting2|1|9bfeb8f443786c2c
        // [126.57s] 21|40003355|歐米茄|7B60|潛在錯誤：性能|1005C8B8|OffTank|3|0|E|D6B0000|1B|7B608000|0|0|0|0|0|0|0|0|0|0|62387|79717|10000|10000|||87.79|88.24|0.00|0.84|44|44|0|10000|||90.10|90.10|0.00|0.79|0000449E|0|1|00||01|7B60|7B60|1.100|9FFF|a37446e3c443599a
        // [126.57s] 264|40003355|7B60|0000449E|0||||0.785|40003355|d3cb1a472febe78d
        // [126.26s] 261|Change|40003355|CastBuffID|0|CastDurationCurrent|0.0000|CastDurationMax|0.0000|CastTargetID|E0000000|IsCasting1|0|IsCasting2|0|6fadfc7f8b3b4e1b
        // [127.19s] 26|D6B|潛在錯誤：效能|10.00|40003355|歐米茄|1005C8B8|OffTank|00|79717|44|eed871cd6f1e47d0
        // [136.90s] 30|D6B|潛在錯誤：效能|0.00|40003355|歐米茄|1005C8B8|OffTank|00|79717|44|3597217596677dc4
        // [169.37s] 22|40003355|歐米茄|7B6D|探測式波動砲|1005909E|CasterDps|750003|AFA24006|DC000014|B7D0000|1B|7B6D8000|0|0|0|0|0|0|0|0|0|0|114747|114747|7200|10000|||107.84|94.22|0.00|0.17|44|44|0|10000|||90.10|90.10|0.00|0.79|000045DC|0|2|00||01|7B6D|7B6D|1.100|9FFF|907b4d1f0d9cc282
        // [monitors are their own scenario] world.Events.Add(169.37f, () => omega_40003355?.Cast(ActionId.OversampledWaveCannonAoe, castSeconds: 0f, targetId: party.Get(state.At(1, 0))?.GameObjectId));
        // [169.37s] 22|40003355|歐米茄|7B6D|探測式波動砲|10059F54|ShieldHealer|750003|1710400B|DC000014|B7D0000|1B|7B6D8000|0|0|0|0|0|0|0|0|0|0|73012|73012|5950|10000|||103.87|89.49|0.00|-0.36|44|44|0|10000|||90.10|90.10|0.00|0.79|000045DC|1|2|00||01|7B6D|7B6D|1.100|9FFF|cca844fff7ae1d5b
        // [monitors are their own scenario] world.Events.Add(169.37f, () => omega_40003355?.Cast(ActionId.OversampledWaveCannonAoe, castSeconds: 0f, targetId: party.Get(state.At(1, 1))?.GameObjectId));
        // [169.37s] 264|40003355|7B6D|000045DC|1|-0.015|-0.015|-0.015|0.785|1005909E|e6d9a49b4266e3ba
        // [169.37s] 26|9D7|死亡宣告|2.96|40003355|歐米茄|10059F54|ShieldHealer|00|73012|44|4a6823c305964c37
        // [monitors are their own scenario] world.Events.Add(169.37f, () => party.Get(state.At(1, 1))?.AddStatus(StatusId.Doom, 2.960f));
        // [169.37s] 26|9D7|死亡宣告|2.96|40003355|歐米茄|1005909E|CasterDps|00|114747|44|fbe542998fbeabd8
        // [monitors are their own scenario] world.Events.Add(169.37f, () => party.Get(state.At(1, 0))?.AddStatus(StatusId.Doom, 2.960f));
        // [170.00s] 30|9D7|死亡宣告|0.00|40003355|歐米茄|10059F54|ShieldHealer|00|73012|44|8795a55a722ee28c
        // [monitors are their own scenario] world.Events.Add(170.00f, () => party.Get(state.At(1, 1))?.RemoveStatus(StatusId.Doom));
        // [170.00s] 30|9D7|死亡宣告|0.00|40003355|歐米茄|1005909E|CasterDps|00|114747|44|62efcd2376d0f370
        // [monitors are their own scenario] world.Events.Add(170.00f, () => party.Get(state.At(1, 0))?.RemoveStatus(StatusId.Doom));
        // [172.01s] 25|1005909E|CasterDps|40003355|歐米茄|41261cad142e6594
    }

    private void Run_Omega_40003356_1()
    {
        SimEnemy? omega_40003356_1 = null;
        // [25.57s] 03|40003356|歐米茄|00|1|0000|00||7636|9020|44|44|0|10000|||100.00|100.00|0.00|0.00|82a797ea1f3b854d
        world.Events.Add(25.57f, () => omega_40003356_1 = world.SpawnEnemy(new EnemySpawnConfig(BNpcBaseId: BNpcBaseId.OmegaHelper, NameId: BNpcNameId.OmegaFinal, Level: 1, Targetable: false, EnemyList: EnemyListMode.Never, IsVisible: false, Placement: new Placement(new Vector3(0.000f, 0.000f, 0.000f), 0.000f))));
        // [26.02s] 22|40003356|歐米茄|7B54|狙擊式大功率波動砲|1005909E|CasterDps|750003|85230000|DC0E|B7D0000|1B|7B548000|0|0|0|0|0|0|0|0|0|0|114747|114747|4800|10000|||89.55|85.70|0.00|-0.54|44|44|0|10000|||100.00|100.00|0.00|0.00|000041A0|0|2|00||01|7B54|7B54|1.100|7FFF|657e30c92f4d2cd8
        // [26.02s] 22|40003356|歐米茄|7B54|狙擊式大功率波動砲|1005F413|MainTank|750003|5E7A0000|DC0E|B7D0000|1B|7B548000|0|0|0|0|0|0|0|0|0|0|115023|115023|8900|10000|||88.34|88.49|0.00|-0.56|44|44|0|10000|||100.00|100.00|0.00|0.00|000041A0|1|2|00||01|7B54|7B54|1.100|7FFF|33fbf713b5d69ec2
        // [26.02s] 264|40003356|7B54|000041A0|1|-0.015|-0.015|-0.015|0.000|1005909E|3c896e635a5a0ad6
        // [26.02s] 26|B7D|魔法受傷加重|1.96|40003356|歐米茄|1005F413|MainTank|00|115023|44|d8c530089132033a
        // [26.02s] 26|B7D|魔法受傷加重|1.96|40003356|歐米茄|1005909E|CasterDps|00|114747|44|0e230f3740e880aa
        // [27.99s] 30|B7D|魔法受傷加重|0.00|40003356|歐米茄|1005F413|MainTank|00|115023|44|7366bdbbea796230
        // [27.99s] 30|B7D|魔法受傷加重|0.00|40003356|歐米茄|1005909E|CasterDps|00|114747|44|32fd35d69eaebe9b
        // [53.31s] 271|40003356|0.0000|00|00|100.0000|86.0000|0.0000|782162d0ce4bc6cb
        world.Events.Add(53.31f, () => omega_40003356_1?.SetPosition(new Placement(new Vector3(0.000f, 0.000f, -14.000f), 0.000f)));
        // [53.40s] 20|40003356|歐米茄|7B60|潛在錯誤：性能|40003356|歐米茄|9.700|100.00|86.00|0.00|0.00|ba5c65b007dacbdb
        world.Events.Add(53.40f, () => omega_40003356_1?.Cast(ActionId.LatentDefectPerformance, targetLocation: new Vector3(-0.008f, -0.015f, -14.015f), castSeconds: 9.700f, targetId: omega_40003356_1?.GameObjectId));
        // [53.03s] 261|Change|40003356|CastBuffID|31584|CastDurationCurrent|0.0379|CastDurationMax|9.7000|CastTargetID|40003356|IsCasting1|1|IsCasting2|1|a83a763549ff9629
        // [63.38s] 21|40003356|歐米茄|7B60|潛在錯誤：性能|10059F54|ShieldHealer|3|0|E|D6B0000|1B|7B608000|0|0|0|0|0|0|0|0|0|0|73012|73012|9550|10000|||102.31|83.63|0.00|-1.26|44|44|0|10000|||100.00|86.00|0.00|0.00|000042B5|0|1|00||01|7B60|7B60|1.100|7FFF|9d206939ec6e122c
        // [63.38s] 264|40003356|7B60|000042B5|0||||0.000|40003356|a12c80d79cd3a152
        // [62.94s] 261|Change|40003356|CastBuffID|0|CastDurationCurrent|0.0000|CastDurationMax|0.0000|CastTargetID|E0000000|IsCasting1|0|IsCasting2|0|3f7d14cb98fb7055
        // [64.00s] 26|D6B|潛在錯誤：效能|10.00|40003356|歐米茄|10059F54|ShieldHealer|00|73012|44|b5d8f6af2738191c
        // [69.37s] 21|40003356|歐米茄|7B5A|嚴重錯誤：下溢|1005F413|MainTank|1B|7B5A8000|0|0|0|0|0|0|0|0|0|0|0|0|0|0|115023|115023|8700|10000|||87.79|103.26|0.00|1.83|44|44|0|10000|||100.00|86.00|0.00|0.00|000042E7|0|1|00||01|7B5A|7B5A|1.100|7FFF|7a74eceb45993136
        // [69.37s] 264|40003356|7B5A|000042E7|0||||0.000|1005F413|42b8ccaa1591987b
        // [69.37s] 30|D6B|潛在錯誤：效能|0.00|40003356|歐米茄|10059F54|ShieldHealer|00|73012|44|fb4633362e11f95b
        // [74.37s] 271|40003356|1.5708|00|00|86.0000|100.0000|0.0000|dbabf426116a6b00
        world.Events.Add(74.37f, () => omega_40003356_1?.SetPosition(new Placement(new Vector3(-14.000f, 0.000f, 0.000f), 1.571f)));
        // [74.46s] 20|40003356|歐米茄|7B60|潛在錯誤：性能|40003356|歐米茄|9.700|86.00|100.00|0.00|1.57|59c1569136382094
        world.Events.Add(74.46f, () => omega_40003356_1?.Cast(ActionId.LatentDefectPerformance, targetLocation: new Vector3(-14.015f, -0.015f, -0.008f), castSeconds: 9.700f, targetId: omega_40003356_1?.GameObjectId));
        // [74.11s] 261|Change|40003356|CastBuffID|31584|CastDurationCurrent|0.0120|CastDurationMax|9.7000|CastTargetID|40003356|IsCasting1|1|IsCasting2|1|777243a3e371b0d7
        // [84.43s] 21|40003356|歐米茄|7B60|潛在錯誤：性能|1004CB37|PhysRangedDps|3|0|E|D6B0000|1B|7B608000|0|0|0|0|0|0|0|0|0|0|79865|79865|10000|10000|||83.05|99.90|0.00|1.57|44|44|0|10000|||86.00|100.00|0.00|1.57|00004358|0|1|00||01|7B60|7B60|1.100|BFFF|ead3bd252e1713d6
        // [84.43s] 264|40003356|7B60|00004358|0||||1.571|40003356|79046efb6e86432b
        // [84.05s] 261|Change|40003356|CastBuffID|0|CastDurationCurrent|0.0000|CastDurationMax|0.0000|CastTargetID|E0000000|IsCasting1|0|IsCasting2|0|b349354ed2ea3d35
        // [85.06s] 26|D6B|潛在錯誤：效能|10.00|40003356|歐米茄|1004CB37|PhysRangedDps|00|79865|44|bd57e4720b89268a
        // [92.53s] 21|40003356|歐米茄|7B5B|嚴重錯誤：性能|100484C3|MeleeDpsA|1B|7B5B8000|0|0|0|0|0|0|0|0|0|0|0|0|0|0|35507|79897|4800|10000|||105.79|87.20|-0.02|-0.21|44|44|0|10000|||86.00|100.00|0.00|1.57|0000439C|0|1|00||01|7B5B|7B5B|1.100|BFFF|f1386c32088eb2e9
        // [92.53s] 264|40003356|7B5B|0000439C|0||||1.571|100484C3|7a2c04a5ec392a21
        // [93.24s] 30|D6B|潛在錯誤：效能|0.00|40003356|歐米茄|1004CB37|PhysRangedDps|00|79865|44|e3a812a653a48a2e
        // [95.43s] 271|40003356|-0.7855|00|00|109.8995|90.1005|0.0000|1607562660c10f22
        world.Events.Add(95.43f, () => omega_40003356_1?.SetPosition(new Placement(new Vector3(9.900f, 0.000f, -9.900f), -0.785f)));
        // [95.52s] 20|40003356|歐米茄|7B60|潛在錯誤：性能|40003356|歐米茄|9.700|109.90|90.10|0.00|-0.79|fd352c9fabb62681
        world.Events.Add(95.52f, () => omega_40003356_1?.Cast(ActionId.LatentDefectPerformance, targetLocation: new Vector3(9.880f, -0.015f, -9.926f), castSeconds: 9.700f, targetId: omega_40003356_1?.GameObjectId));
        // [95.09s] 261|Change|40003356|CastBuffID|31584|CastDurationCurrent|0.0137|CastDurationMax|9.7000|CastTargetID|40003356|IsCasting1|1|IsCasting2|1|d8e946f7758ff615
        // [105.50s] 21|40003356|歐米茄|7B60|潛在錯誤：性能|1005F413|MainTank|3|0|E|D6B0000|1B|7B608000|0|0|0|0|0|0|0|0|0|0|115023|115023|7400|10000|||113.69|87.11|0.00|-0.82|44|44|0|10000|||109.90|90.10|0.00|-0.79|000043FC|0|1|00||01|7B60|7B60|1.100|5FFF|cf814f1ff38b7eda
        // [105.50s] 264|40003356|7B60|000043FC|0||||-0.785|40003356|c6cf628325dd95fb
        // [105.07s] 261|Change|40003356|CastBuffID|0|CastDurationCurrent|0.0000|CastDurationMax|0.0000|CastTargetID|E0000000|IsCasting1|0|IsCasting2|0|1df2d501a0b296c2
        // [106.12s] 26|D6B|潛在錯誤：效能|10.00|40003356|歐米茄|1005F413|MainTank|00|115023|44|48244e5185e90664
        // [113.86s] 30|D6B|潛在錯誤：效能|0.00|40003356|歐米茄|1005F413|MainTank|00|115023|44|1bfae10475d3bf1e
        // [116.50s] 271|40003356|2.3562|00|00|90.1005|109.8995|0.0000|72438e61171107ab
        world.Events.Add(116.50f, () => omega_40003356_1?.SetPosition(new Placement(new Vector3(-9.900f, 0.000f, 9.900f), 2.356f)));
        // [116.59s] 20|40003356|歐米茄|7B60|潛在錯誤：性能|40003356|歐米茄|9.700|90.10|109.90|0.00|2.36|aa03ad7a36cef626
        world.Events.Add(116.59f, () => omega_40003356_1?.Cast(ActionId.LatentDefectPerformance, targetLocation: new Vector3(-9.926f, -0.015f, 9.880f), castSeconds: 9.700f, targetId: omega_40003356_1?.GameObjectId));
        // [116.22s] 261|Change|40003356|CastBuffID|31584|CastDurationCurrent|0.0269|CastDurationMax|9.7000|CastTargetID|40003356|IsCasting1|1|IsCasting2|1|ec88272642cea4fe
        // [126.57s] 21|40003356|歐米茄|7B60|潛在錯誤：性能|10045D8E|RegenHealer|3|0|E|D6B0000|1B|7B608000|0|0|0|0|0|0|0|0|0|0|55267|72988|6000|10000|||86.90|112.83|0.00|2.35|44|44|0|10000|||90.10|109.90|0.00|2.36|0000449F|0|1|00||01|7B60|7B60|1.100|DFFF|75ce355e4a7bb89b
        // [126.57s] 264|40003356|7B60|0000449F|0||||2.356|40003356|fcc863c03c020eee
        // [126.26s] 261|Change|40003356|CastBuffID|0|CastDurationCurrent|0.0000|CastDurationMax|0.0000|CastTargetID|E0000000|IsCasting1|0|IsCasting2|0|4f7f871a1f026cb0
        // [127.19s] 26|D6B|潛在錯誤：效能|10.00|40003356|歐米茄|10045D8E|RegenHealer|00|72988|44|d7aa190604765df4
        // [135.02s] 30|D6B|潛在錯誤：效能|0.00|40003356|歐米茄|10045D8E|RegenHealer|00|72988|44|844289e1c46b6ba3
        // [169.37s] 22|40003356|歐米茄|7B6D|探測式波動砲|10059F54|ShieldHealer|750003|D5C0400A|DC000014|B7D0000|114|9E60000|1B|7B6D8000|0|0|0|0|0|0|0|0|73012|73012|5950|10000|||103.87|89.49|0.00|-0.36|44|44|0|10000|||90.10|109.90|0.00|2.36|000045DD|0|2|00||01|7B6D|7B6D|1.100|DFFF|beaa9aa24956e1b7
        // [monitors are their own scenario] world.Events.Add(169.37f, () => omega_40003356_1?.Cast(ActionId.OversampledWaveCannonAoe, castSeconds: 0f, targetId: party.Get(state.At(1, 1))?.GameObjectId));
        // [169.37s] 22|40003356|歐米茄|7B6D|探測式波動砲|1005909E|CasterDps|750003|F9D44006|DC000014|B7D0000|114|9E60000|1B|7B6D8000|0|0|0|0|0|0|0|0|114747|114747|7200|10000|||107.84|94.22|0.00|0.17|44|44|0|10000|||90.10|109.90|0.00|2.36|000045DD|1|2|00||01|7B6D|7B6D|1.100|DFFF|988ae2566fe373ef
        // [monitors are their own scenario] world.Events.Add(169.37f, () => omega_40003356_1?.Cast(ActionId.OversampledWaveCannonAoe, castSeconds: 0f, targetId: party.Get(state.At(1, 0))?.GameObjectId));
        // [169.37s] 264|40003356|7B6D|000045DD|1|-0.015|-0.015|-0.015|2.356|10059F54|d70695334b89ce94
        // [172.01s] 25|10059F54|ShieldHealer|40003356|歐米茄|f364cdad7345fe7c
    }

    private void Run_Omega_40003351()
    {
        SimEnemy? omega_40003351 = null;
        // [-384.84s] 272|40003351|E0000000|0000|00|1eff6065c7216edb
        // [-384.94s] 03|40003351|歐米茄|00|1|0000|00||7695|9020|44|44|0|10000|||100.00|90.00|0.00|0.00|f9ee18fd75a53d51
        world.Events.Add(0f, () => omega_40003351 = world.SpawnEnemy(new EnemySpawnConfig(BNpcBaseId: BNpcBaseId.OmegaHelper, NameId: BNpcNameId.OmegaBeetle, Level: 1, Targetable: false, EnemyList: EnemyListMode.Never, IsVisible: false, Placement: new Placement(new Vector3(0.000f, 0.000f, -10.000f), 0.000f))));  // spawned at -384.94s, before this window opens; hoisted so the helper exists
        // [-384.94s] 261|Add|40003351|BNpcID|233C|BNpcNameID|1E0F|CastTargetID|E0000000|CurrentWorldID|65535|Heading|0.0000|Level|1|MaxHP|44|Name|歐米茄|NPCTargetID|E0000000|PosX|100.0000|PosY|90.0000|PosZ|0.0000|Radius|0.5000|Type|2|WorldID|65535|02636e4ae79c8b74
        // [-199.56s] 20|40003351|歐米茄|7B0C|導彈命中P|E0000000||2.700|100.00|90.00|0.00|0.00|f14e4ecccb96d59f
        // [-199.96s] 261|Change|40003351|CastBuffID|31500|CastDurationCurrent|0.0122|CastDurationMax|2.7000|CastGroundTargetX|111.3145|CastGroundTargetY|100.8773|CastGroundTargetZ|-0.0153|IsCasting1|1|IsCasting2|1|48c6414182478898
        // [-196.56s] 21|40003351|歐米茄|7B0C|導彈命中P|E0000000||0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|||||||||||44|44|0|10000|||100.00|90.00|0.00|0.00|00003C36|0|0|00||01|7B0C|7B0C|0.600|7FFF|14958db48bbe16fc
        // [-196.56s] 264|40003351|7B0C|00003C36|1|111.315|100.877|-0.015|0.000|E0000000|0b1905a2578b5f9c
        // [-197.03s] 261|Change|40003351|CastBuffID|0|CastDurationCurrent|0.0000|CastDurationMax|0.0000|IsCasting1|0|IsCasting2|0|100c97defbd50826
        // [-195.54s] 20|40003351|歐米茄|7B0C|導彈命中P|E0000000||2.700|100.00|90.00|0.00|0.00|16e4f4051f2ba4fe
        // [-195.96s] 261|Change|40003351|CastBuffID|31500|CastDurationCurrent|0.0099|CastDurationMax|2.7000|CastGroundTargetX|104.4785|CastGroundTargetY|109.6055|IsCasting1|1|IsCasting2|1|b224e80e16b8c620
        // [-192.54s] 21|40003351|歐米茄|7B0C|導彈命中P|E0000000||0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|||||||||||44|44|0|10000|||100.00|90.00|0.00|0.00|00003C63|0|0|00||01|7B0C|7B0C|0.600|7FFF|f8b58c353ec160e7
        // [-192.54s] 264|40003351|7B0C|00003C63|1|104.479|109.606|-0.015|0.000|E0000000|81b3f6b57e5a29f8
        // [-192.92s] 261|Change|40003351|CastBuffID|0|CastDurationCurrent|0.0000|CastDurationMax|0.0000|IsCasting1|0|IsCasting2|0|c6586927cbcc993c
        // [-191.56s] 20|40003351|歐米茄|7B0C|導彈命中P|E0000000||2.700|100.00|90.00|0.00|0.00|2eb24097382f5659
        // [-191.98s] 261|Change|40003351|CastBuffID|31500|CastDurationCurrent|0.0381|CastDurationMax|2.7000|CastGroundTargetX|107.2556|CastGroundTargetY|91.3557|IsCasting1|1|IsCasting2|1|c50bf12359dc4ce1
        // [-188.56s] 21|40003351|歐米茄|7B0C|導彈命中P|E0000000||0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|||||||||||44|44|0|10000|||100.00|90.00|0.00|0.00|00003C98|0|0|00||01|7B0C|7B0C|0.600|7FFF|8d4627283b16a4f0
        // [-188.56s] 264|40003351|7B0C|00003C98|1|107.256|91.356|-0.015|0.000|E0000000|6a381eb39fba90af
        // [-188.95s] 261|Change|40003351|CastBuffID|0|CastDurationCurrent|0.0000|CastDurationMax|0.0000|IsCasting1|0|IsCasting2|0|2f83bcce2691a227
        // [-187.53s] 20|40003351|歐米茄|7B0C|導彈命中P|E0000000||2.700|100.00|90.00|0.00|0.00|1232dfdbfbf1217d
        // [-188.05s] 261|Change|40003351|CastBuffID|31500|CastDurationCurrent|0.0150|CastDurationMax|2.7000|CastGroundTargetX|89.0669|CastGroundTargetY|98.1613|IsCasting1|1|IsCasting2|1|8e6817fd75375a28
        // [-184.54s] 21|40003351|歐米茄|7B0C|導彈命中P|E0000000||0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|||||||||||44|44|0|10000|||100.00|90.00|0.00|0.00|00003CCC|0|0|00||01|7B0C|7B0C|0.600|7FFF|05ef338f14291009
        // [-184.54s] 264|40003351|7B0C|00003CCC|1|89.067|98.161|-0.015|0.000|E0000000|507362ab074fb8df
        // [-185.01s] 261|Change|40003351|CastBuffID|0|CastDurationCurrent|0.0000|CastDurationMax|0.0000|IsCasting1|0|IsCasting2|0|d2573e2bda7fd4c0
        // [-183.56s] 20|40003351|歐米茄|7B0C|導彈命中P|E0000000||2.700|100.00|90.00|0.00|0.00|3e8b1259ced41cea
        // [-183.97s] 261|Change|40003351|CastBuffID|31500|CastDurationCurrent|0.0136|CastDurationMax|2.7000|CastGroundTargetX|97.1847|CastGroundTargetY|89.9519|IsCasting1|1|IsCasting2|1|a25e68f0711cbbf8
        // [-180.56s] 21|40003351|歐米茄|7B0C|導彈命中P|E0000000||0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|||||||||||44|44|0|10000|||100.00|90.00|0.00|0.00|00003CFF|0|0|00||01|7B0C|7B0C|0.600|7FFF|d0e2235017b24faf
        // [-180.56s] 264|40003351|7B0C|00003CFF|1|97.185|89.952|-0.015|0.000|E0000000|6da91ca4b834cb62
        // [-180.98s] 261|Change|40003351|CastBuffID|0|CastDurationCurrent|0.0000|CastDurationMax|0.0000|IsCasting1|0|IsCasting2|0|6d8c558b8ed48c3f
        // [-103.06s] 261|Change|40003351|BNpcNameID|1DD3|885f034e57e2ace7
        // [-102.47s] 21|40003351|歐米茄|7B2F|歐米茄・中火焰|10059F54|ShieldHealer|150003|72310000|DC0E|B7D0000|1B|7B2F8000|0|0|0|0|0|0|0|0|0|0|73012|73012|9350|10000|||105.58|118.36|0.00|0.10|44|44|0|10000|||100.00|90.00|0.00|0.00|00003F01|0|1|00||01|7B2F|7B2F|1.100|7FFF|f4138a9a61dc95cc
        // [-102.47s] 264|40003351|7B2F|00003F01|0||||0.000|10059F54|a2d77d4e462052be
        // [-102.47s] 26|B7D|魔法受傷加重|1.96|40003351|歐米茄|10059F54|ShieldHealer|00|73012|44|89946cd8069efbe6
        // [-100.51s] 30|B7D|魔法受傷加重|0.00|40003351|歐米茄|10059F54|ShieldHealer|00|73012|44|6497a051f9b180f6
        // [62.84s] 261|Change|40003351|BNpcNameID|1DD4|e69e445e054e7edc
        // [63.38s] 22|40003351|歐米茄|7B56|嚴重錯誤：同步|1006F2C9|MeleeDpsB|750003|3A130000|DC0E|B7D0000|1B|7B568000|0|0|0|0|0|0|0|0|0|0|73182|73182|3650|10000|||96.33|111.50|0.00|2.83|44|44|0|10000|||100.00|90.00|0.00|0.00|000042B2|0|2|00||01|7B56|7B56|1.100|7FFF|63dd6f580cc3d6fb
        world.Events.Add(63.38f, () => omega_40003351?.Cast(ActionId.CriticalSynchronizationBug, castSeconds: 0f, targetId: party.Get(state.At(0, 0))?.GameObjectId));
        // [63.38s] 22|40003351|歐米茄|7B56|嚴重錯誤：同步|1005C8B8|OffTank|A10|F0D0000|750003|41E90000|DC0E|B7D0000|1B|7B568000|0|0|0|0|0|0|0|0|79717|79717|10000|10000|||94.47|109.70|0.00|2.63|44|44|0|10000|||100.00|90.00|0.00|0.00|000042B2|1|2|00||01|7B56|7B56|1.100|7FFF|29c8a623aba56652
        world.Events.Add(63.38f, () => omega_40003351?.Cast(ActionId.CriticalSynchronizationBug, castSeconds: 0f, targetId: party.Get(state.At(2, 0))?.GameObjectId));
        // [63.38s] 264|40003351|7B56|000042B2|1|-0.015|-0.015|-0.015|0.000|1006F2C9|16d063fa24799fa0
        // [63.38s] 26|B7D|魔法受傷加重|1.00|40003351|歐米茄|1005C8B8|OffTank|00|79717|44|5dcf140292109bbc
        world.Events.Add(63.38f, () => party.Get(state.At(2, 0))?.AddStatus(StatusId.MagicVulnerabilityUp, 1.000f));
        // [63.38s] 26|B7D|魔法受傷加重|0.96|40003351|歐米茄|1006F2C9|MeleeDpsB|00|73182|44|fa1341f7c01b7fa3
        world.Events.Add(63.38f, () => party.Get(state.At(0, 0))?.AddStatus(StatusId.MagicVulnerabilityUp, 0.960f));
        // [64.36s] 30|B7D|魔法受傷加重|0.00|40003351|歐米茄|1005C8B8|OffTank|00|79717|44|2229e34ae4d47856
        world.Events.Add(64.36f, () => party.Get(state.At(2, 0))?.RemoveStatus(StatusId.MagicVulnerabilityUp));
        // [64.36s] 30|B7D|魔法受傷加重|0.00|40003351|歐米茄|1006F2C9|MeleeDpsB|00|73182|44|e988fc36f385682e
        world.Events.Add(64.36f, () => party.Get(state.At(0, 0))?.RemoveStatus(StatusId.MagicVulnerabilityUp));
        // [84.43s] 22|40003351|歐米茄|7B57|嚴重錯誤：上溢|100484C3|MeleeDpsA|750003|A71E0000|DC0E|B7D0000|1B|7B578000|0|0|0|0|0|0|0|0|0|0|79897|79897|4200|10000|||99.93|84.18|0.00|0.00|44|44|0|10000|||100.00|90.00|0.00|0.00|00004355|0|2|00||01|7B57|7B57|1.100|7FFF|7bdf4d48a47c6c20
        world.Events.Add(84.43f, () => omega_40003351?.Cast(ActionId.CriticalOverflowBug, castSeconds: 0f, targetId: party.Get(state.At(3, 1))?.GameObjectId));
        // [84.43s] 22|40003351|歐米茄|7B57|嚴重錯誤：上溢|1005F413|MainTank|750003|54250000|DC0E|B7D0000|1B|7B578000|0|0|0|0|0|0|0|0|0|0|115023|115023|10000|10000|||107.13|90.48|-0.01|-0.65|44|44|0|10000|||100.00|90.00|0.00|0.00|00004355|1|2|00||01|7B57|7B57|1.100|7FFF|14e9b2403b4a55fa
        world.Events.Add(84.43f, () => omega_40003351?.Cast(ActionId.CriticalOverflowBug, castSeconds: 0f, targetId: party.Get(state.At(0, 1))?.GameObjectId));
        // [84.43s] 264|40003351|7B57|00004355|1|-0.015|-0.015|-0.015|0.000|100484C3|22601d302aaca42b
        // [84.43s] 26|B7D|魔法受傷加重|1.00|40003351|歐米茄|1005F413|MainTank|00|115023|44|d5cd12642cf94c9f
        world.Events.Add(84.43f, () => party.Get(state.At(0, 1))?.AddStatus(StatusId.MagicVulnerabilityUp, 1.000f));
        // [84.43s] 26|B7D|魔法受傷加重|0.96|40003351|歐米茄|100484C3|MeleeDpsA|00|79897|44|ab9bc049520c4b17
        world.Events.Add(84.43f, () => party.Get(state.At(3, 1))?.AddStatus(StatusId.MagicVulnerabilityUp, 0.960f));
        // [85.42s] 30|B7D|魔法受傷加重|0.00|40003351|歐米茄|1005F413|MainTank|00|115023|44|46ab1289090aedac
        world.Events.Add(85.42f, () => party.Get(state.At(0, 1))?.RemoveStatus(StatusId.MagicVulnerabilityUp));
        // [85.42s] 30|B7D|魔法受傷加重|0.00|40003351|歐米茄|100484C3|MeleeDpsA|00|79897|44|4ee8eddb2d578542
        world.Events.Add(85.42f, () => party.Get(state.At(3, 1))?.RemoveStatus(StatusId.MagicVulnerabilityUp));
        // [105.50s] 22|40003351|歐米茄|7B57|嚴重錯誤：上溢|1006F2C9|MeleeDpsB|750003|3AB80000|DC0E|B7D0000|1B|7B578000|0|0|0|0|0|0|0|0|0|0|73182|73182|1450|10000|||110.39|109.65|0.00|-0.08|44|44|0|10000|||100.00|90.00|0.00|0.00|000043F9|0|2|00||01|7B57|7B57|1.100|7FFF|59b67806da052258
        world.Events.Add(105.50f, () => omega_40003351?.Cast(ActionId.CriticalOverflowBug, castSeconds: 0f, targetId: party.Get(state.At(0, 0))?.GameObjectId));
        // [105.50s] 22|40003351|歐米茄|7B57|嚴重錯誤：上溢|10045D8E|RegenHealer|750003|53870000|DC0E|B7D0000|1B|7B578000|0|0|0|0|0|0|0|0|0|0|72988|72988|8400|10000|||105.80|116.93|0.00|1.49|44|44|0|10000|||100.00|90.00|0.00|0.00|000043F9|1|2|00||01|7B57|7B57|1.100|7FFF|28892e06408c0943
        world.Events.Add(105.50f, () => omega_40003351?.Cast(ActionId.CriticalOverflowBug, castSeconds: 0f, targetId: party.Get(state.At(2, 1))?.GameObjectId));
        // [105.50s] 264|40003351|7B57|000043F9|1|-0.015|-0.015|-0.015|0.000|1006F2C9|e311e342b7ac13d5
        // [105.50s] 26|B7D|魔法受傷加重|1.00|40003351|歐米茄|10045D8E|RegenHealer|00|72988|44|c40a09d705110331
        world.Events.Add(105.50f, () => party.Get(state.At(2, 1))?.AddStatus(StatusId.MagicVulnerabilityUp, 1.000f));
        // [105.50s] 26|B7D|魔法受傷加重|0.96|40003351|歐米茄|1006F2C9|MeleeDpsB|00|73182|44|6adf2e8cfec1beae
        world.Events.Add(105.50f, () => party.Get(state.At(0, 0))?.AddStatus(StatusId.MagicVulnerabilityUp, 0.960f));
        // [106.48s] 30|B7D|魔法受傷加重|0.00|40003351|歐米茄|10045D8E|RegenHealer|00|72988|44|0c167dad4a9cdfe9
        world.Events.Add(106.48f, () => party.Get(state.At(2, 1))?.RemoveStatus(StatusId.MagicVulnerabilityUp));
        // [106.48s] 30|B7D|魔法受傷加重|0.00|40003351|歐米茄|1006F2C9|MeleeDpsB|00|73182|44|ee0eb8cfacf43986
        world.Events.Add(106.48f, () => party.Get(state.At(0, 0))?.RemoveStatus(StatusId.MagicVulnerabilityUp));
        // [126.57s] 22|40003351|歐米茄|7B56|嚴重錯誤：同步|100484C3|MeleeDpsA|750003|6D480000|DC0E|B7D0000|1B|7B568000|0|0|0|0|0|0|0|0|0|0|64840|79897|7000|10000|||111.38|94.19|0.00|-1.12|44|44|0|10000|||100.00|90.00|0.00|0.00|0000449B|0|2|00||01|7B56|7B56|1.100|7FFF|98e243b7a9925d15
        world.Events.Add(126.57f, () => omega_40003351?.Cast(ActionId.CriticalSynchronizationBug, castSeconds: 0f, targetId: party.Get(state.At(3, 1))?.GameObjectId));
        // [126.57s] 22|40003351|歐米茄|7B56|嚴重錯誤：同步|1005F413|MainTank|750003|36F50000|DC0E|B7D0000|1B|7B568000|0|0|0|0|0|0|0|0|0|0|106206|115023|8700|10000|||111.22|96.73|0.00|-1.32|44|44|0|10000|||100.00|90.00|0.00|0.00|0000449B|1|2|00||01|7B56|7B56|1.100|7FFF|ff2059e68d9a17e7
        world.Events.Add(126.57f, () => omega_40003351?.Cast(ActionId.CriticalSynchronizationBug, castSeconds: 0f, targetId: party.Get(state.At(0, 1))?.GameObjectId));
        // [126.57s] 264|40003351|7B56|0000449B|1|-0.015|-0.015|-0.015|0.000|100484C3|73f682b8ef0d9c3c
        // [126.57s] 26|B7D|魔法受傷加重|0.96|40003351|歐米茄|1005F413|MainTank|00|115023|44|7c7d1f3f943eb593
        world.Events.Add(126.57f, () => party.Get(state.At(0, 1))?.AddStatus(StatusId.MagicVulnerabilityUp, 0.960f));
        // [126.57s] 26|B7D|魔法受傷加重|0.96|40003351|歐米茄|100484C3|MeleeDpsA|00|79897|44|b28191ae152482ff
        world.Events.Add(126.57f, () => party.Get(state.At(3, 1))?.AddStatus(StatusId.MagicVulnerabilityUp, 0.960f));
        // [127.55s] 30|B7D|魔法受傷加重|0.00|40003351|歐米茄|1005F413|MainTank|00|115023|44|a7c3aa82df9a6322
        world.Events.Add(127.55f, () => party.Get(state.At(0, 1))?.RemoveStatus(StatusId.MagicVulnerabilityUp));
        // [127.55s] 30|B7D|魔法受傷加重|0.00|40003351|歐米茄|100484C3|MeleeDpsA|00|79897|44|52cb181032d69b8d
        world.Events.Add(127.55f, () => party.Get(state.At(3, 1))?.RemoveStatus(StatusId.MagicVulnerabilityUp));
        // [169.37s] 22|40003351|歐米茄|7B6D|探測式波動砲|1005909E|CasterDps|750003|BB74007|DC000014|B7D0000|114|9E60000|1B|7B6D8000|0|0|0|0|0|0|0|0|114747|114747|7200|10000|||107.84|94.22|0.00|0.17|44|44|0|10000|||100.00|90.00|0.00|0.00|000045DE|0|2|00||01|7B6D|7B6D|1.100|7FFF|57957475b0e81e9b
        // [monitors are their own scenario] world.Events.Add(169.37f, () => omega_40003351?.Cast(ActionId.OversampledWaveCannonAoe, castSeconds: 0f, targetId: party.Get(state.At(1, 0))?.GameObjectId));
        // [169.37s] 22|40003351|歐米茄|7B6D|探測式波動砲|10059F54|ShieldHealer|750003|56B0400B|DC000014|B7D0000|114|9E60000|1B|7B6D8000|0|0|0|0|0|0|0|0|73012|73012|5950|10000|||103.87|89.49|0.00|-0.36|44|44|0|10000|||100.00|90.00|0.00|0.00|000045DE|1|2|00||01|7B6D|7B6D|1.100|7FFF|f4a67e2ed52806ff
        // [monitors are their own scenario] world.Events.Add(169.37f, () => omega_40003351?.Cast(ActionId.OversampledWaveCannonAoe, castSeconds: 0f, targetId: party.Get(state.At(1, 1))?.GameObjectId));
        // [169.37s] 264|40003351|7B6D|000045DE|1|-0.015|-0.015|-0.015|0.000|1005909E|45cbe79dd37cfbf7
    }

    private void Run_Omega_4000334F()
    {
        SimEnemy? omega_4000334F = null;
        // [-384.84s] 272|4000334F|E0000000|0000|00|b66c2951f9602179
        // [-384.94s] 03|4000334F|歐米茄|00|1|0000|00||7695|9020|44|44|0|10000|||100.00|90.00|0.00|0.00|26a7de7d6ad56d63
        world.Events.Add(0f, () => omega_4000334F = world.SpawnEnemy(new EnemySpawnConfig(BNpcBaseId: BNpcBaseId.OmegaHelper, NameId: BNpcNameId.OmegaBeetle, Level: 1, Targetable: false, EnemyList: EnemyListMode.Never, IsVisible: false, Placement: new Placement(new Vector3(0.000f, 0.000f, -10.000f), 0.000f))));  // spawned at -384.94s, before this window opens; hoisted so the helper exists
        // [-384.94s] 261|Add|4000334F|BNpcID|233C|BNpcNameID|1E0F|CastTargetID|E0000000|CurrentWorldID|65535|Heading|0.0000|Level|1|MaxHP|44|Name|歐米茄|NPCTargetID|E0000000|PosX|100.0000|PosY|90.0000|PosZ|0.0000|Radius|0.5000|Type|2|WorldID|65535|2eff83a4fbc6259d
        // [-199.56s] 20|4000334F|歐米茄|7B0C|導彈命中P|E0000000||2.700|100.00|90.00|0.00|0.00|2efdbdfaeb5fece9
        // [-199.96s] 261|Change|4000334F|CastBuffID|31500|CastDurationCurrent|0.0122|CastDurationMax|2.7000|CastGroundTargetX|110.8872|CastGroundTargetY|100.9078|CastGroundTargetZ|-0.0153|IsCasting1|1|IsCasting2|1|1acaf5ca76d483a5
        // [-196.56s] 21|4000334F|歐米茄|7B0C|導彈命中P|E0000000||0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|||||||||||44|44|0|10000|||100.00|90.00|0.00|0.00|00003C30|0|0|00||01|7B0C|7B0C|0.600|7FFF|1d78727bf5a89346
        // [-196.56s] 264|4000334F|7B0C|00003C30|1|110.887|100.908|-0.015|0.000|E0000000|5ec78e8f47052911
        // [-197.03s] 261|Change|4000334F|CastBuffID|0|CastDurationCurrent|0.0000|CastDurationMax|0.0000|IsCasting1|0|IsCasting2|0|126ef0d9619163c4
        // [-195.54s] 20|4000334F|歐米茄|7B0C|導彈命中P|E0000000||2.700|100.00|90.00|0.00|0.00|e6760fcf1cb08355
        // [-195.96s] 261|Change|4000334F|CastBuffID|31500|CastDurationCurrent|0.0099|CastDurationMax|2.7000|CastGroundTargetX|96.0250|CastGroundTargetY|90.0740|IsCasting1|1|IsCasting2|1|081b260c0c5361f0
        // [-192.54s] 21|4000334F|歐米茄|7B0C|導彈命中P|E0000000||0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|||||||||||44|44|0|10000|||100.00|90.00|0.00|0.00|00003C5E|0|0|00||01|7B0C|7B0C|0.600|7FFF|868336b544c90c7f
        // [-192.54s] 264|4000334F|7B0C|00003C5E|1|96.025|90.074|-0.015|0.000|E0000000|1ce410cfc96252fa
        // [-192.92s] 261|Change|4000334F|CastBuffID|0|CastDurationCurrent|0.0000|CastDurationMax|0.0000|IsCasting1|0|IsCasting2|0|b92237e40de58900
        // [-191.56s] 20|4000334F|歐米茄|7B0C|導彈命中P|E0000000||2.700|100.00|90.00|0.00|0.00|69ad5138e6340d8c
        // [-191.98s] 261|Change|4000334F|CastBuffID|31500|CastDurationCurrent|0.0381|CastDurationMax|2.7000|CastGroundTargetX|107.2556|CastGroundTargetY|91.7219|IsCasting1|1|IsCasting2|1|9b9c8160b2a48cee
        // [-188.56s] 21|4000334F|歐米茄|7B0C|導彈命中P|E0000000||0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|||||||||||44|44|0|10000|||100.00|90.00|0.00|0.00|00003C93|0|0|00||01|7B0C|7B0C|0.600|7FFF|71f1d57ba7633bfd
        // [-188.56s] 264|4000334F|7B0C|00003C93|1|107.256|91.722|-0.015|0.000|E0000000|bf26ff19d9acd678
        // [-188.95s] 261|Change|4000334F|CastBuffID|0|CastDurationCurrent|0.0000|CastDurationMax|0.0000|IsCasting1|0|IsCasting2|0|10abe374856cf00c
        // [-187.53s] 20|4000334F|歐米茄|7B0C|導彈命中P|E0000000||2.700|100.00|90.00|0.00|0.00|595b42a2eed4b050
        // [-188.05s] 261|Change|4000334F|CastBuffID|31500|CastDurationCurrent|0.0150|CastDurationMax|2.7000|CastGroundTargetX|110.7957|CastGroundTargetY|102.5253|IsCasting1|1|IsCasting2|1|38bd247c14c58213
        // [-184.54s] 21|4000334F|歐米茄|7B0C|導彈命中P|E0000000||0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|||||||||||44|44|0|10000|||100.00|90.00|0.00|0.00|00003CC7|0|0|00||01|7B0C|7B0C|0.600|7FFF|10de8ab2e437c67a
        // [-184.54s] 264|4000334F|7B0C|00003CC7|1|110.796|102.525|-0.015|0.000|E0000000|cf6249be7c1159f7
        // [-185.01s] 261|Change|4000334F|CastBuffID|0|CastDurationCurrent|0.0000|CastDurationMax|0.0000|IsCasting1|0|IsCasting2|0|7079e48954145170
        // [-183.56s] 20|4000334F|歐米茄|7B0C|導彈命中P|E0000000||2.700|100.00|90.00|0.00|0.00|b494a8b177f8477a
        // [-183.97s] 261|Change|4000334F|CastBuffID|31500|CastDurationCurrent|0.0136|CastDurationMax|2.7000|CastGroundTargetX|96.9406|CastGroundTargetY|89.0363|IsCasting1|1|IsCasting2|1|b50ba22d23566fdd
        // [-180.56s] 21|4000334F|歐米茄|7B0C|導彈命中P|E0000000||0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|||||||||||44|44|0|10000|||100.00|90.00|0.00|0.00|00003CFA|0|0|00||01|7B0C|7B0C|0.600|7FFF|0c6b3944e8a450d3
        // [-180.56s] 264|4000334F|7B0C|00003CFA|1|96.941|89.036|-0.015|0.000|E0000000|43cf2eb980829ee0
        // [-180.98s] 261|Change|4000334F|CastBuffID|0|CastDurationCurrent|0.0000|CastDurationMax|0.0000|IsCasting1|0|IsCasting2|0|aed7d18e2e10b464
        // [168.84s] 261|Change|4000334F|BNpcNameID|1DD4|02594cca135ccdaf
        // [169.37s] 22|4000334F|歐米茄|7B6D|探測式波動砲|1005C8B8|OffTank|A10|F0D0000|750003|ADC30000|DC0E|B7D0000|100000E|9E60000|1B|7B6D8000|0|0|0|0|0|0|79717|79717|10000|10000|||103.59|100.64|-0.02|1.14|44|44|0|10000|||100.00|90.00|0.00|0.00|000045D8|0|2|00||01|7B6D|7B6D|1.100|7FFF|0b79ca9e78ab2156
        // [monitors are their own scenario] world.Events.Add(169.37f, () => omega_4000334F?.Cast(ActionId.OversampledWaveCannonAoe, castSeconds: 0f, targetId: party.Get(state.At(2, 0))?.GameObjectId));
        // [169.37s] 22|4000334F|歐米茄|7B6D|探測式波動砲|100484C3|MeleeDpsA|750003|BA640000|DC0E|B7D0000|100000E|9E60000|1B|7B6D8000|0|0|0|0|0|0|0|0|79897|79897|10000|10000|||104.69|102.50|0.00|-1.09|44|44|0|10000|||100.00|90.00|0.00|0.00|000045D8|1|2|00||01|7B6D|7B6D|1.100|7FFF|e95a01b1fed2a7e6
        // [monitors are their own scenario] world.Events.Add(169.37f, () => omega_4000334F?.Cast(ActionId.OversampledWaveCannonAoe, castSeconds: 0f, targetId: party.Get(state.At(3, 1))?.GameObjectId));
        // [169.37s] 264|4000334F|7B6D|000045D8|1|-0.015|-0.015|-0.015|0.000|1005C8B8|d7a19f47d3ae4eeb
        // [169.37s] 26|B7D|魔法受傷加重|4.96|4000334F|歐米茄|1005C8B8|OffTank|00|79717|44|e7f7adca112eee2a
        // [monitors are their own scenario] world.Events.Add(169.37f, () => party.Get(state.At(2, 0))?.AddStatus(StatusId.MagicVulnerabilityUp, 4.960f));
        // [169.37s] 26|B7D|魔法受傷加重|4.96|4000334F|歐米茄|100484C3|MeleeDpsA|00|79897|44|9b66b641bd15fae2
        // [monitors are their own scenario] world.Events.Add(169.37f, () => party.Get(state.At(3, 1))?.AddStatus(StatusId.MagicVulnerabilityUp, 4.960f));
        // [170.00s] 30|B7D|魔法受傷加重|0.00|4000334F|歐米茄|100484C3|MeleeDpsA|00|79897|44|97d51a0241b30aa6
        // [monitors are their own scenario] world.Events.Add(170.00f, () => party.Get(state.At(3, 1))?.RemoveStatus(StatusId.MagicVulnerabilityUp));
        // [170.04s] 30|B7D|魔法受傷加重|0.00|4000334F|歐米茄|1005C8B8|OffTank|00|79717|44|26e769d47127fab5
        // [monitors are their own scenario] world.Events.Add(170.04f, () => party.Get(state.At(2, 0))?.RemoveStatus(StatusId.MagicVulnerabilityUp));
    }

    private void Run_Omega_40003350()
    {
        SimEnemy? omega_40003350 = null;
        // [-384.84s] 272|40003350|E0000000|0000|00|db62ee28fc3482f4
        // [-384.94s] 03|40003350|歐米茄|00|1|0000|00||7695|9020|44|44|0|10000|||100.00|90.00|0.00|0.00|7af26b78e5fa3aa6
        world.Events.Add(0f, () => omega_40003350 = world.SpawnEnemy(new EnemySpawnConfig(BNpcBaseId: BNpcBaseId.OmegaHelper, NameId: BNpcNameId.OmegaBeetle, Level: 1, Targetable: false, EnemyList: EnemyListMode.Never, IsVisible: false, Placement: new Placement(new Vector3(0.000f, 0.000f, -10.000f), 0.000f))));  // spawned at -384.94s, before this window opens; hoisted so the helper exists
        // [-384.94s] 261|Add|40003350|BNpcID|233C|BNpcNameID|1E0F|CastTargetID|E0000000|CurrentWorldID|65535|Heading|0.0000|Level|1|MaxHP|44|Name|歐米茄|NPCTargetID|E0000000|PosX|100.0000|PosY|90.0000|PosZ|0.0000|Radius|0.5000|Type|2|WorldID|65535|8c7fb91651ee11a1
        // [-199.56s] 20|40003350|歐米茄|7B0C|導彈命中P|E0000000||2.700|100.00|90.00|0.00|0.00|7874d639f5078ce7
        // [-199.96s] 261|Change|40003350|CastBuffID|31500|CastDurationCurrent|0.0122|CastDurationMax|2.7000|CastGroundTargetX|111.4061|CastGroundTargetY|101.2130|CastGroundTargetZ|-0.0153|IsCasting1|1|IsCasting2|1|50330016089687e2
        // [-196.56s] 21|40003350|歐米茄|7B0C|導彈命中P|E0000000||0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|||||||||||44|44|0|10000|||100.00|90.00|0.00|0.00|00003C32|0|0|00||01|7B0C|7B0C|0.600|7FFF|7ec36de63ca295eb
        // [-196.56s] 264|40003350|7B0C|00003C32|1|111.406|101.213|-0.015|0.000|E0000000|e4852eea6fe18f13
        // [-197.03s] 261|Change|40003350|CastBuffID|0|CastDurationCurrent|0.0000|CastDurationMax|0.0000|IsCasting1|0|IsCasting2|0|a6017d454524acb4
        // [-195.54s] 20|40003350|歐米茄|7B0C|導彈命中P|E0000000||2.700|100.00|90.00|0.00|0.00|d76c0d56966e5422
        // [-195.96s] 261|Change|40003350|CastBuffID|31500|CastDurationCurrent|0.0099|CastDurationMax|2.7000|CastGroundTargetX|104.6311|CastGroundTargetY|110.7041|IsCasting1|1|IsCasting2|1|bc063a2993586b49
        // [-192.54s] 21|40003350|歐米茄|7B0C|導彈命中P|E0000000||0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|||||||||||44|44|0|10000|||100.00|90.00|0.00|0.00|00003C5F|0|0|00||01|7B0C|7B0C|0.600|7FFF|f3cd6b7e35ecef9f
        // [-192.92s] 261|Change|40003350|CastBuffID|0|CastDurationCurrent|0.0000|CastDurationMax|0.0000|IsCasting1|0|IsCasting2|0|02b4b516408e6d0f
        // [-192.54s] 264|40003350|7B0C|00003C5F|1|104.631|110.704|-0.015|0.000|E0000000|44b807138ceb1ecb
        // [-191.56s] 20|40003350|歐米茄|7B0C|導彈命中P|E0000000||2.700|100.00|90.00|0.00|0.00|5ec47edd49313692
        // [-191.98s] 261|Change|40003350|CastBuffID|31500|CastDurationCurrent|0.0381|CastDurationMax|2.7000|CastGroundTargetX|93.1868|CastGroundTargetY|109.0562|IsCasting1|1|IsCasting2|1|03b7a1a8d7fb2cae
        // [-188.56s] 21|40003350|歐米茄|7B0C|導彈命中P|E0000000||0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|||||||||||44|44|0|10000|||100.00|90.00|0.00|0.00|00003C94|0|0|00||01|7B0C|7B0C|0.600|7FFF|3ef2c531d3cf2abf
        // [-188.56s] 264|40003350|7B0C|00003C94|1|93.187|109.056|-0.015|0.000|E0000000|2636bf8409808fff
        // [-188.95s] 261|Change|40003350|CastBuffID|0|CastDurationCurrent|0.0000|CastDurationMax|0.0000|IsCasting1|0|IsCasting2|0|b0daa476027229d0
        // [-187.53s] 20|40003350|歐米茄|7B0C|導彈命中P|E0000000||2.700|100.00|90.00|0.00|0.00|ec8cce67179ebc7d
        // [-188.05s] 261|Change|40003350|CastBuffID|31500|CastDurationCurrent|0.0150|CastDurationMax|2.7000|CastGroundTargetX|92.1797|CastGroundTargetY|99.4735|IsCasting1|1|IsCasting2|1|9dee15eaec1695b0
        // [-184.54s] 21|40003350|歐米茄|7B0C|導彈命中P|E0000000||0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|||||||||||44|44|0|10000|||100.00|90.00|0.00|0.00|00003CC8|0|0|00||01|7B0C|7B0C|0.600|7FFF|dfb79d5973f09556
        // [-184.54s] 264|40003350|7B0C|00003CC8|1|92.180|99.474|-0.015|0.000|E0000000|9d6430c29f13f309
        // [-185.01s] 261|Change|40003350|CastBuffID|0|CastDurationCurrent|0.0000|CastDurationMax|0.0000|IsCasting1|0|IsCasting2|0|b87405fc36441ad8
        // [-183.56s] 20|40003350|歐米茄|7B0C|導彈命中P|E0000000||2.700|100.00|90.00|0.00|0.00|b23c63a3789d42ce
        // [-183.97s] 261|Change|40003350|CastBuffID|31500|CastDurationCurrent|0.0136|CastDurationMax|2.7000|CastGroundTargetX|97.3373|CastGroundTargetY|89.1890|IsCasting1|1|IsCasting2|1|02ea127a5bb3014d
        // [-180.56s] 21|40003350|歐米茄|7B0C|導彈命中P|E0000000||0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|||||||||||44|44|0|10000|||100.00|90.00|0.00|0.00|00003CFB|0|0|00||01|7B0C|7B0C|0.600|7FFF|2221e0f36483ff7a
        // [-180.56s] 264|40003350|7B0C|00003CFB|1|97.337|89.189|-0.015|0.000|E0000000|c48cf796a95daceb
        // [-180.98s] 261|Change|40003350|CastBuffID|0|CastDurationCurrent|0.0000|CastDurationMax|0.0000|IsCasting1|0|IsCasting2|0|6e340641552466f5
        // [168.84s] 261|Change|40003350|BNpcNameID|1DD4|f39750a703317839
        // [169.37s] 22|40003350|歐米茄|7B6D|探測式波動砲|100484C3|MeleeDpsA|750003|CB00400B|DC000014|B7D0000|1B|7B6D8000|0|0|0|0|0|0|0|0|0|0|79897|79897|10000|10000|||104.69|102.50|0.00|-1.09|44|44|0|10000|||100.00|90.00|0.00|0.00|000045D9|0|2|00||01|7B6D|7B6D|1.100|7FFF|627ba94f30d767ff
        // [monitors are their own scenario] world.Events.Add(169.37f, () => omega_40003350?.Cast(ActionId.OversampledWaveCannonAoe, castSeconds: 0f, targetId: party.Get(state.At(3, 1))?.GameObjectId));
        // [169.37s] 22|40003350|歐米茄|7B6D|探測式波動砲|1005C8B8|OffTank|750003|B4C0400B|DC000014|B7D0000|1B|7B6D8000|0|0|0|0|0|0|0|0|0|0|79717|79717|10000|10000|||103.59|100.64|-0.02|1.14|44|44|0|10000|||100.00|90.00|0.00|0.00|000045D9|1|2|00||01|7B6D|7B6D|1.100|7FFF|ef8057d9005ecb14
        // [monitors are their own scenario] world.Events.Add(169.37f, () => omega_40003350?.Cast(ActionId.OversampledWaveCannonAoe, castSeconds: 0f, targetId: party.Get(state.At(2, 0))?.GameObjectId));
        // [169.37s] 264|40003350|7B6D|000045D9|1|-0.015|-0.015|-0.015|0.000|100484C3|754a8c0dd776ab8d
        // [169.37s] 26|9D7|死亡宣告|2.96|40003350|歐米茄|1005C8B8|OffTank|00|79717|44|134983d91fab41b7
        // [monitors are their own scenario] world.Events.Add(169.37f, () => party.Get(state.At(2, 0))?.AddStatus(StatusId.Doom, 2.960f));
        // [169.37s] 26|9D7|死亡宣告|2.96|40003350|歐米茄|100484C3|MeleeDpsA|00|79897|44|917a385d1aec922d
        // [monitors are their own scenario] world.Events.Add(169.37f, () => party.Get(state.At(3, 1))?.AddStatus(StatusId.Doom, 2.960f));
        // [170.00s] 30|9D7|死亡宣告|0.00|40003350|歐米茄|100484C3|MeleeDpsA|00|79897|44|cc74d5713a7421b5
        // [monitors are their own scenario] world.Events.Add(170.00f, () => party.Get(state.At(3, 1))?.RemoveStatus(StatusId.Doom));
        // [170.04s] 30|9D7|死亡宣告|0.00|40003350|歐米茄|1005C8B8|OffTank|00|79717|44|ebf46e6837937d1c
        // [monitors are their own scenario] world.Events.Add(170.04f, () => party.Get(state.At(2, 0))?.RemoveStatus(StatusId.Doom));
        // [172.01s] 25|100484C3|MeleeDpsA|40003350|歐米茄|0ea4a67ffc750437
        // [172.05s] 25|1005C8B8|OffTank|40003350|歐米茄|47e469b776e19759
    }
}
