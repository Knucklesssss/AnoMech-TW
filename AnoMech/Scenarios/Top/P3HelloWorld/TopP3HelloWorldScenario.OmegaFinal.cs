using System;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Map;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.Top.TopConstants;

namespace AnoMech.Scenarios.Top.P3HelloWorld;

public sealed partial class TopP3HelloWorldScenario
{
    private void Run_Omega_40003437()
    {
        SimEnemy? omega_40003437 = null;
        // [4.04s] 272|40003437|E0000000|0000|00|18f01304ac20d7bc
        // [3.67s] 03|40003437|歐米茄|00|5A|0000|00||7636|15717|11125976|11125976|10000|10000|||100.00|100.00|0.00|0.00|b742bd5ccd04f067
        world.Events.Add(3.67f, () => omega_40003437 = world.SpawnEnemy(new EnemySpawnConfig(BNpcBaseId: BNpcBaseId.OmegaFinal, NameId: BNpcNameId.OmegaFinal, Level: 90, Targetable: false, EnemyList: EnemyListMode.Never, IsVisible: false, Placement: new Placement(new Vector3(0.000f, 0.000f, 0.000f), 0.000f))));
        // The parser suppresses Heading, so the recording carries no facing at all and the
        // boss would otherwise keep its spawn rotation of 0, which points south. It holds
        // north for this whole phase.
        world.Events.Add(3.8f, () => omega_40003437?.SetPosition(new Placement(new Vector3(0f, 0f, 0f), MathF.PI)));
        // [3.67s] 261|Add|40003437|BNpcID|3D65|BNpcNameID|1DD4|CastTargetID|E0000000|CurrentMP|10000|CurrentWorldID|65535|Heading|0.0000|Level|90|MaxHP|11125976|MaxMP|10000|ModelStatus|18432|Name|歐米茄|NPCTargetID|E0000000|PosX|100.0000|PosY|100.0000|PosZ|0.0000|Radius|12.5020|Type|2|WorldID|65535|87abb5f439ebe0b1
        // [3.67s] 261|Change|40003437|ModelStatus|16384|ce9a83d84c7b1f08
        world.Events.Add(3.67f, () => omega_40003437?.SetVisible(false));
        // [13.07s] 21|40003437|歐米茄|7B4C|unknown_7b4c|40003437|歐米茄|1B|7B4C8000|0|0|0|0|0|0|0|0|0|0|0|0|0|0|11125976|11125976|10000|10000|||100.00|100.00|0.00|0.00|11125976|11125976|10000|10000|||100.00|100.00|0.00|0.00|0000418C|0|1|00||01|7B4C|7B4C|3.100|7FFF|b2456b95b33f4aa4
        world.Events.Add(13.07f, () => omega_40003437?.Cast(ActionId.Unknown7b4c, castSeconds: 0f, targetId: omega_40003437?.GameObjectId));
        // [13.07s] 264|40003437|7B4C|0000418C|0||||0.000|40003437|6b4b07cbeb3775e1
        // [12.64s] 261|Change|40003437|ModelStatus|0|6c8066f18cf5808d
        world.Events.Add(12.64f, () => omega_40003437?.SetVisible(true));
        // [30.09s] 34|40003437|歐米茄|40003437|歐米茄|01|2c7a21db55b7a1c3
        world.Events.Add(30.09f, () => omega_40003437?.SetTargetable(true));
        // [30.94s] 270|40003437|-0.7863|0000|005A|99.9923|99.9923|-0.0153|0e570548684008bc
        world.Events.Add(30.94f, () => omega_40003437?.SetPosition(new Vector3(-0.008f, -0.015f, -0.008f)));
        // [34.17s] 267|40003437|800375AC|1DD4|8BE1|6000|0|2|0|0|f938bfb1947d7e3b
        // [34.25s] 20|40003437|歐米茄|7B55|Hello, World|40003437|歐米茄|4.700|99.99|99.99|0.00|-3.11|c4831a814167a9a8
        world.Events.Add(34.25f, () => omega_40003437?.Cast(ActionId.HelloWorld, targetLocation: new Vector3(-0.008f, -0.015f, -0.008f), castSeconds: 4.700f, targetId: omega_40003437?.GameObjectId));
        // [33.77s] 261|Change|40003437|CastBuffID|31573|CastDurationCurrent|0.0126|CastDurationMax|4.7000|CastTargetID|40003437|Heading|-3.1099|IsCasting1|1|IsCasting2|1|ca058c314c393aac
        // [39.22s] 22|40003437|歐米茄|7B55|Hello, World|10059F54|ShieldHealer|750003|D1790000|1B|7B558000|0|0|0|0|0|0|0|0|0|0|0|0|73012|73012|9800|10000|||93.80|99.60|0.00|0.96|10418479|11125976|10000|10000|||99.99|99.99|0.00|-3.11|00004203|0|8|00||01|7B55|7B55|3.100|014B|105b7dcf591e82ab
        // [39.22s] 22|40003437|歐米茄|7B55|Hello, World|1006F2C9|MeleeDpsB|750003|CC530000|1B|7B558000|0|0|0|0|0|0|0|0|0|0|0|0|73182|73182|3500|10000|||107.62|100.02|0.00|-1.58|10418479|11125976|10000|10000|||99.99|99.99|0.00|-3.11|00004203|1|8|00||01|7B55|7B55|3.100|014B|35e2a8eab2747038
        world.Events.Add(39.22f, () => omega_40003437?.Cast(ActionId.HelloWorld, castSeconds: 0f, targetId: party.Get(state.At(0, 0))?.GameObjectId));
        // [39.22s] 22|40003437|歐米茄|7B55|Hello, World|1004CB37|PhysRangedDps|750003|E2630000|1B|7B558000|0|0|0|0|0|0|0|0|0|0|0|0|79865|79865|10000|10000|||94.22|94.07|0.00|0.77|10418479|11125976|10000|10000|||99.99|99.99|0.00|-3.11|00004203|2|8|00||01|7B55|7B55|3.100|014B|3675a5833af980a5
        world.Events.Add(39.22f, () => omega_40003437?.Cast(ActionId.HelloWorld, castSeconds: 0f, targetId: party.Get(state.At(3, 0))?.GameObjectId));
        // [39.22s] 22|40003437|歐米茄|7B55|Hello, World|1005909E|CasterDps|750003|76410000|1B|7B558000|0|0|0|0|0|0|0|0|0|0|0|0|114747|114747|5000|10000|||99.69|91.05|0.00|0.03|10418479|11125976|10000|10000|||99.99|99.99|0.00|-3.11|00004203|3|8|00||01|7B55|7B55|3.100|014B|dd8643e9e72c2bd6
        world.Events.Add(39.22f, () => omega_40003437?.Cast(ActionId.HelloWorld, castSeconds: 0f, targetId: party.Get(state.At(1, 0))?.GameObjectId));
        // [39.22s] 22|40003437|歐米茄|7B55|Hello, World|1005F413|MainTank|750003|71450000|1B|7B558000|0|0|0|0|0|0|0|0|0|0|0|0|115023|115023|10000|10000|||101.18|109.61|0.00|2.72|10418479|11125976|10000|10000|||99.99|99.99|0.00|-3.11|00004203|4|8|00||01|7B55|7B55|3.100|014B|e30d0f306afaf427
        world.Events.Add(39.22f, () => omega_40003437?.Cast(ActionId.HelloWorld, castSeconds: 0f, targetId: party.Get(state.At(0, 1))?.GameObjectId));
        // [39.22s] 22|40003437|歐米茄|7B55|Hello, World|10045D8E|RegenHealer|750003|D3260000|1B|7B558000|0|0|0|0|0|0|0|0|0|0|0|0|68637|72988|8400|10000|||107.17|93.00|0.00|-0.78|10418479|11125976|10000|10000|||99.99|99.99|0.00|-3.11|00004203|5|8|00||01|7B55|7B55|3.100|014B|39ee286049ed5909
        world.Events.Add(39.22f, () => omega_40003437?.Cast(ActionId.HelloWorld, castSeconds: 0f, targetId: party.Get(state.At(2, 1))?.GameObjectId));
        // [39.22s] 22|40003437|歐米茄|7B55|Hello, World|1005C8B8|OffTank|750003|F0C50000|1B|7B558000|0|0|0|0|0|0|0|0|0|0|0|0|79717|79717|10000|10000|||95.40|110.06|0.00|3.08|10418479|11125976|10000|10000|||99.99|99.99|0.00|-3.11|00004203|6|8|00||01|7B55|7B55|3.100|014B|e8983472d9779669
        world.Events.Add(39.22f, () => omega_40003437?.Cast(ActionId.HelloWorld, castSeconds: 0f, targetId: party.Get(state.At(2, 0))?.GameObjectId));
        // [39.22s] 22|40003437|歐米茄|7B55|Hello, World|100484C3|MeleeDpsA|750003|F3290000|1B|7B558000|0|0|0|0|0|0|0|0|0|0|0|0|62084|79897|10000|10000|||108.74|109.38|0.00|-2.40|10418479|11125976|10000|10000|||99.99|99.99|0.00|-3.11|00004203|7|8|00||01|7B55|7B55|3.100|014B|a2f6e6819f8625e8
        world.Events.Add(39.22f, () => omega_40003437?.Cast(ActionId.HelloWorld, castSeconds: 0f, targetId: party.Get(state.At(3, 1))?.GameObjectId));
        // [39.22s] 264|40003437|7B55|00004203|1|-0.015|-0.015|-0.015|-3.110|40003437|2efc3e756ce7dad6
        // [38.75s] 261|Change|40003437|CastBuffID|0|CastDurationCurrent|0.0000|CastDurationMax|0.0000|CastTargetID|E0000000|IsCasting1|0|IsCasting2|0|3eaa08d0837e1413
        // [41.68s] 26|7AD|發動技能待命III|30.00|40003437|歐米茄|4000343C|后型自走人偶|01|75827|11125976|baf15a0af8785302
        // [42.31s] 21|40003437|歐米茄|7C00|unknown_7c00|1005909E|CasterDps|730003|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|97220|114747|6600|10000|||100.27|91.26|0.00|-0.03|10080698|11125976|10000|10000|||99.99|99.99|0.00|-3.11|0000421F|0|1|00||01|7C00|7C00|0.100|014B|c1469a9dea77787e
        world.Events.Add(42.31f, () => omega_40003437?.Cast(ActionId.Unknown7c00, castSeconds: 0f, targetId: party.Get(state.At(1, 0))?.GameObjectId));
        // [42.31s] 264|40003437|7C00|0000421F|0||||-3.110|1005909E|8cf6773a671bd197
        // [42.35s] 25|100484C3|MeleeDpsA|40003437|歐米茄|67ecc0e2cfdf5c8a
        // [44.28s] 30|7AD|發動技能待命III|0.00|40003437|歐米茄|4000343C|后型自走人偶|01|75827|11125976|9a8f8a854632ed0c
        // [44.99s] 26|7AE|發動技能待命IV|30.00|40003437|歐米茄|4000343C|后型自走人偶|01|75827|11125976|a6ac2963a6504263
        // [45.31s] 21|40003437|歐米茄|7C00|unknown_7c00|1005909E|CasterDps|730003|3F3F0000|0|0|0|0|0|0|0|0|0|0|0|0|0|0|101186|114747|3800|10000|||100.27|91.26|0.00|-0.03|9819079|11125976|10000|10000|||99.99|99.99|0.00|3.11|00004236|0|1|00||01|7C00|7C00|0.100|FE9C|941e1689d5817c78
        world.Events.Add(45.31f, () => omega_40003437?.Cast(ActionId.Unknown7c00, castSeconds: 0f, targetId: party.Get(state.At(1, 0))?.GameObjectId));
        // [45.31s] 264|40003437|7C00|00004236|0||||3.108|1005909E|03af6750e2ef47bd
        // [46.96s] 30|7AE|發動技能待命IV|0.00|40003437|歐米茄|4000343C|后型自走人偶|01|75827|11125976|2ff0fef8645f695b
        // [48.35s] 21|40003437|歐米茄|7C00|unknown_7c00|1005909E|CasterDps|730003|97330000|0|0|0|0|0|0|0|0|0|0|0|0|0|0|105303|114747|4000|10000|||101.21|89.16|0.00|-0.11|9443242|11125976|10000|10000|||99.99|99.99|0.00|3.02|0000424A|0|1|00||01|7C00|7C00|0.100|FB6F|b6d0744713a3c1c3
        world.Events.Add(48.35f, () => omega_40003437?.Cast(ActionId.Unknown7c00, castSeconds: 0f, targetId: party.Get(state.At(1, 0))?.GameObjectId));
        // [48.35s] 264|40003437|7C00|0000424A|0||||3.030|1005909E|d399b7b209b140aa
        // [51.39s] 21|40003437|歐米茄|7C00|unknown_7c00|1005909E|CasterDps|730003|66E50000|0|0|0|0|0|0|0|0|0|0|0|0|0|0|72505|114747|1800|10000|||101.18|88.94|0.00|-0.11|9208113|11125976|10000|10000|||99.99|99.99|0.00|3.03|0000425E|0|1|00||01|7C00|7C00|0.100|FB8C|dba80118d284da14
        world.Events.Add(51.39f, () => omega_40003437?.Cast(ActionId.Unknown7c00, castSeconds: 0f, targetId: party.Get(state.At(1, 0))?.GameObjectId));
        // [51.39s] 264|40003437|7C00|0000425E|0||||3.032|1005909E|a14c30e183353d09
        // [53.40s] 20|40003437|歐米茄|7B6F|潛在錯誤|40003437|歐米茄|8.700|99.99|99.99|0.00|3.03|cea147247240a4b7
        world.Events.Add(53.40f, () => omega_40003437?.Cast(ActionId.LatentDefect, targetLocation: new Vector3(-0.008f, -0.015f, -0.008f), castSeconds: 8.700f, targetId: omega_40003437?.GameObjectId));
        // [52.92s] 261|Change|40003437|CastBuffID|31599|CastDurationCurrent|0.0128|CastDurationMax|8.7000|CastTargetID|40003437|Heading|3.0324|IsCasting1|1|IsCasting2|1|70f10907c8d4380c
        // [62.39s] 21|40003437|歐米茄|7B6F|潛在錯誤|40003437|歐米茄|1B|7B6F8000|0|0|0|0|0|0|0|0|0|0|0|0|0|0|8507069|11125976|10000|10000|||99.99|99.99|0.00|3.03|8507069|11125976|10000|10000|||99.99|99.99|0.00|3.03|000042A7|0|1|00||01|7B6F|7B6F|4.100|FB8C|eb596a39160d92fd
        // [62.39s] 264|40003437|7B6F|000042A7|0||||3.032|40003437|d7012998d40c30d3
        // [61.87s] 261|Change|40003437|CastDurationCurrent|8.9997|IsCasting1|0|3634b6d09c9ec98e
        // [66.55s] 21|40003437|歐米茄|7C00|unknown_7c00|1005909E|CasterDps|F1730006|5B910000|0|0|0|0|0|0|0|0|0|0|0|0|0|0|85357|114747|3400|10000|||113.94|100.11|0.00|-1.58|8246249|11125976|10000|10000|||99.99|99.99|0.00|3.03|000042D0|0|1|00||01|7C00|7C00|0.100|CD77|c46748fe7209d2da
        world.Events.Add(66.55f, () => omega_40003437?.Cast(ActionId.Unknown7c00, castSeconds: 0f, targetId: party.Get(state.At(1, 0))?.GameObjectId));
        // [66.55s] 264|40003437|7C00|000042D0|0||||1.901|1005909E|47ead089a28226b8
        // [69.59s] 21|40003437|歐米茄|7C00|unknown_7c00|1005909E|CasterDps|730003|545B0000|0|0|0|0|0|0|0|0|0|0|0|0|0|0|78096|114747|4200|10000|||113.94|100.11|0.00|-1.58|8079467|11125976|10000|10000|||99.99|99.99|0.00|1.56|000042EA|0|1|00||01|7C00|7C00|0.100|BF9C|e6f1d3c28f8f2560
        world.Events.Add(69.59f, () => omega_40003437?.Cast(ActionId.Unknown7c00, castSeconds: 0f, targetId: party.Get(state.At(1, 0))?.GameObjectId));
        // [69.59s] 264|40003437|7C00|000042EA|0||||1.561|1005909E|7e3907ec1bb26218
        // [72.63s] 21|40003437|歐米茄|7C00|unknown_7c00|1005909E|CasterDps|730003|4D470000|0|0|0|0|0|0|0|0|0|0|0|0|0|0|88518|114747|4400|10000|||113.94|100.11|0.00|-1.58|7905827|11125976|10000|10000|||99.99|99.99|0.00|1.56|00004303|0|1|00||01|7C00|7C00|0.100|BF9C|f0dfc3677a6a89f1
        world.Events.Add(72.63f, () => omega_40003437?.Cast(ActionId.Unknown7c00, castSeconds: 0f, targetId: party.Get(state.At(1, 0))?.GameObjectId));
        // [72.63s] 264|40003437|7C00|00004303|0||||1.561|1005909E|f0972f7dc8e2f847
        // [74.46s] 20|40003437|歐米茄|7B6F|潛在錯誤|40003437|歐米茄|8.700|99.99|99.99|0.00|1.56|dc2641d05111ce7a
        world.Events.Add(74.46f, () => omega_40003437?.Cast(ActionId.LatentDefect, targetLocation: new Vector3(-0.008f, -0.015f, -0.008f), castSeconds: 8.700f, targetId: omega_40003437?.GameObjectId));
        // [74.11s] 261|Change|40003437|CastDurationCurrent|0.0120|Heading|1.5613|IsCasting1|1|2fae9d346e544576
        // [75.13s] 26|7AD|發動技能待命III|30.00|40003437|歐米茄|40003467|后型自走人偶|01|75827|11125976|09b28e4c610fb3dd
        // [78.00s] 30|7AD|發動技能待命III|0.00|40003437|歐米茄|40003467|后型自走人偶|01|75827|11125976|da7deb7c0969628a
        // [78.71s] 26|7AE|發動技能待命IV|30.00|40003437|歐米茄|40003467|后型自走人偶|01|75827|11125976|d90402b4e95e4d24
        // [80.68s] 30|7AE|發動技能待命IV|0.00|40003437|歐米茄|40003467|后型自走人偶|01|75827|11125976|503a6ce0469db9c1
        // [83.45s] 21|40003437|歐米茄|7B6F|潛在錯誤|40003437|歐米茄|1B|7B6F8000|0|0|0|0|0|0|0|0|0|0|0|0|0|0|7240485|11125976|10000|10000|||99.99|99.99|0.00|1.56|7240485|11125976|10000|10000|||99.99|99.99|0.00|1.56|0000434C|0|1|00||01|7B6F|7B6F|4.100|BF9C|01732a371b911b09
        // [83.45s] 264|40003437|7B6F|0000434C|0||||1.561|40003437|5818ed8b86f77f48
        // [83.01s] 261|Change|40003437|CastDurationCurrent|9.0006|IsCasting1|0|7424cf15ce23cbfa
        // [87.78s] 21|40003437|歐米茄|7C00|unknown_7c00|1005909E|CasterDps|730003|65FA0000|0|0|0|0|0|0|0|0|0|0|0|0|0|0|114747|114747|6600|10000|||98.64|114.91|0.00|-1.70|6999716|11125976|10000|10000|||99.99|99.99|0.00|1.40|00004375|0|1|00||01|7C00|7C00|0.100|79E9|9976bcb8c58700c6
        world.Events.Add(87.78f, () => omega_40003437?.Cast(ActionId.Unknown7c00, castSeconds: 0f, targetId: party.Get(state.At(1, 0))?.GameObjectId));
        // [87.78s] 264|40003437|7C00|00004375|0||||-0.149|1005909E|e38901aa25d3d6cf
        // [90.83s] 21|40003437|歐米茄|7C00|unknown_7c00|1005909E|CasterDps|730003|8C720000|0|0|0|0|0|0|0|0|0|0|0|0|0|0|109767|114747|6800|10000|||97.61|114.52|0.00|2.98|6813504|11125976|10000|10000|||99.99|99.99|0.00|-0.15|00004390|0|1|00||01|7C00|7C00|0.100|7971|f678706cd89d2163
        world.Events.Add(90.83f, () => omega_40003437?.Cast(ActionId.Unknown7c00, castSeconds: 0f, targetId: party.Get(state.At(1, 0))?.GameObjectId));
        // [90.83s] 264|40003437|7C00|00004390|0||||-0.161|1005909E|a52937fcfd8827f8
        // [93.87s] 21|40003437|歐米茄|7C00|unknown_7c00|1005909E|CasterDps|730003|7C210000|0|0|0|0|0|0|0|0|0|0|0|0|0|0|78745|114747|7000|10000|||97.61|114.52|0.00|2.98|6632968|11125976|10000|10000|||99.99|99.99|0.00|-0.16|000043A6|0|1|00||01|7C00|7C00|0.100|7971|6542b2a05244a059
        world.Events.Add(93.87f, () => omega_40003437?.Cast(ActionId.Unknown7c00, castSeconds: 0f, targetId: party.Get(state.At(1, 0))?.GameObjectId));
        // [93.87s] 264|40003437|7C00|000043A6|0||||-0.161|1005909E|b9d557c20e915945
        // [94.68s] 261|Change|40003437|CastBuffID|0|CastDurationCurrent|0.0000|CastDurationMax|0.0000|CastTargetID|E0000000|Heading|-1.7227|IsCasting2|0|PosX|99.9923|PosY|99.9923|PosZ|0.0000|63cd74ff28d3ca37
        // [95.52s] 20|40003437|歐米茄|7B6F|潛在錯誤|40003437|歐米茄|8.700|99.99|99.99|0.00|-2.42|f8038d4fedaaf418
        world.Events.Add(95.52f, () => omega_40003437?.Cast(ActionId.LatentDefect, targetLocation: new Vector3(-0.008f, -0.015f, -0.008f), castSeconds: 8.700f, targetId: omega_40003437?.GameObjectId));
        // [96.02s] 261|Change|40003437|CastBuffID|31599|CastDurationCurrent|0.9224|CastDurationMax|8.7000|CastTargetID|40003437|IsCasting1|1|IsCasting2|1|74869707330fdf1e
        // [104.52s] 21|40003437|歐米茄|7B6F|潛在錯誤|40003437|歐米茄|1B|7B6F8000|0|0|0|0|0|0|0|0|0|0|0|0|0|0|5947154|11125976|10000|10000|||99.99|99.99|0.00|-2.42|5947154|11125976|10000|10000|||99.99|99.99|0.00|-2.42|000043F3|0|1|00||01|7B6F|7B6F|4.100|1D37|2ed5b8d9fca79dc9
        // [104.52s] 264|40003437|7B6F|000043F3|0||||-2.425|40003437|4cf2c9ddb8955163
        // [104.13s] 261|Change|40003437|CastDurationCurrent|8.9995|IsCasting1|0|cddf227824b759b8
        // [108.76s] 270|40003437|2.3346|0000|005A|100.4196|99.5651|-0.0153|c14c04d28ac42a75
        world.Events.Add(108.76f, () => omega_40003437?.SetPosition(new Vector3(0.420f, -0.015f, -0.435f)));
        // [109.03s] 21|40003437|歐米茄|7C00|unknown_7c00|1005F413|MainTank|730003|144A0000|0|0|0|0|0|0|0|0|0|0|0|0|0|0|111421|115023|6600|10000|||111.25|89.19|0.00|-0.81|5715911|11125976|10000|10000|||100.20|99.79|0.00|3.13|00004419|0|1|00||01|7C00|7C00|0.100|DF1E|021407dc388986e7
        world.Events.Add(109.03f, () => omega_40003437?.Cast(ActionId.Unknown7c00, castSeconds: 0f, targetId: party.Get(state.At(0, 1))?.GameObjectId));
        // [109.03s] 264|40003437|7C00|00004419|0||||2.335|1005F413|7525c19e5179cf34
        // [112.07s] 21|40003437|歐米茄|7C00|unknown_7c00|1005F413|MainTank|EC730005|42080000|0|0|0|0|0|0|0|0|0|0|0|0|0|0|106044|115023|6800|10000|||111.25|89.19|0.00|-0.81|5601843|11125976|10000|10000|||100.42|99.57|0.00|2.33|0000442C|0|1|00||01|7C00|7C00|0.100|DF1E|e1a32dd56d27970f
        world.Events.Add(112.07f, () => omega_40003437?.Cast(ActionId.Unknown7c00, castSeconds: 0f, targetId: party.Get(state.At(0, 1))?.GameObjectId));
        // [112.07s] 264|40003437|7C00|0000442C|0||||2.335|1005F413|0375c497df0134e8
        // [115.11s] 21|40003437|歐米茄|7C00|unknown_7c00|1005F413|MainTank|EC730005|4FC60000|0|0|0|0|0|0|0|0|0|0|0|0|0|0|104557|115023|6000|10000|||111.25|89.19|0.00|-0.81|5347850|11125976|10000|10000|||100.42|99.57|0.00|2.33|00004444|0|1|00||01|7C00|7C00|0.100|DF1E|539e1e5f32fad6aa
        world.Events.Add(115.11f, () => omega_40003437?.Cast(ActionId.Unknown7c00, castSeconds: 0f, targetId: party.Get(state.At(0, 1))?.GameObjectId));
        // [115.11s] 264|40003437|7C00|00004444|0||||2.335|1005F413|f7c0bf02f6df8cfe
        // [116.59s] 20|40003437|歐米茄|7B6F|潛在錯誤|40003437|歐米茄|8.700|100.42|99.57|0.00|2.33|0c652374f58b1094
        world.Events.Add(116.59f, () => omega_40003437?.Cast(ActionId.LatentDefect, targetLocation: new Vector3(0.420f, -0.015f, -0.435f), castSeconds: 8.700f, targetId: omega_40003437?.GameObjectId));
        // [116.22s] 261|Change|40003437|CastDurationCurrent|0.0139|Heading|2.3346|IsCasting1|1|PosX|100.4196|PosY|99.5651|PosZ|0.0000|70da484071b3ce7d
        // [122.67s] 26|7AD|發動技能待命III|30.00|40003437|歐米茄|40003478|后型自走人偶|01|75827|11125976|83e3e8323a685c06
        // [124.91s] 30|7AD|發動技能待命III|0.00|40003437|歐米茄|40003478|后型自走人偶|01|75827|11125976|92e75ffe3eae7e06
        // [125.58s] 21|40003437|歐米茄|7B6F|潛在錯誤|40003437|歐米茄|1B|7B6F8000|0|0|0|0|0|0|0|0|0|0|0|0|0|0|4724631|11125976|10000|10000|||100.42|99.57|0.00|2.33|4724631|11125976|10000|10000|||100.42|99.57|0.00|2.33|00004493|0|1|00||01|7B6F|7B6F|4.100|DF1E|94cfaa82c1b3ec33
        // [125.58s] 264|40003437|7B6F|00004493|0||||2.335|40003437|47237477d55f65eb
        // [125.21s] 261|Change|40003437|CastDurationCurrent|8.9918|IsCasting1|0|688a4d2f230cb67c
        // [125.63s] 26|7AE|發動技能待命IV|30.00|40003437|歐米茄|40003478|后型自走人偶|01|75827|11125976|bd867609fb8a46ef
        // [127.19s] 21|40003437|歐米茄|7C00|unknown_7c00|1005F413|MainTank|EC730005|3D240000|0|0|0|0|0|0|0|0|0|0|0|0|0|0|114009|115023|9100|10000|||111.22|96.73|0.00|-1.32|4576225|11125976|10000|10000|||100.42|99.57|0.00|2.33|000044A9|0|1|00||01|7C00|7C00|2.535|DF1E|8c1bb6ae5887ba20
        world.Events.Add(127.19f, () => omega_40003437?.Cast(ActionId.Unknown7c00, castSeconds: 0f, targetId: party.Get(state.At(0, 1))?.GameObjectId));
        // [127.19s] 264|40003437|7C00|000044A9|0||||2.335|1005F413|2c1ba0a18320f833
        // [127.59s] 30|7AE|發動技能待命IV|0.00|40003437|歐米茄|40003478|后型自走人偶|01|75827|11125976|39874ab3db4f9123
        // [130.24s] 21|40003437|歐米茄|7C00|unknown_7c00|1005F413|MainTank|730003|522A0000|0|0|0|0|0|0|0|0|0|0|0|0|0|0|110008|115023|9700|10000|||110.24|96.01|0.00|-2.63|4390635|11125976|10000|10000|||100.42|99.57|0.00|1.99|000044BD|0|1|00||01|7C00|7C00|0.100|D059|d3723e07d6d87d12
        world.Events.Add(130.24f, () => omega_40003437?.Cast(ActionId.Unknown7c00, castSeconds: 0f, targetId: party.Get(state.At(0, 1))?.GameObjectId));
        // [130.24s] 264|40003437|7C00|000044BD|0||||1.972|1005F413|1b8c4d8ed3216bd9
        // [133.28s] 21|40003437|歐米茄|7C00|unknown_7c00|1005F413|MainTank|730003|1BB50000|0|0|0|0|0|0|0|0|0|0|0|0|0|0|94909|115023|8900|10000|||104.45|86.58|0.00|-0.30|4230684|11125976|10000|10000|||100.42|99.57|0.00|2.84|000044D3|0|1|00||01|7C00|7C00|0.100|F3C5|46c3789b5ed9b939
        world.Events.Add(133.28f, () => omega_40003437?.Cast(ActionId.Unknown7c00, castSeconds: 0f, targetId: party.Get(state.At(0, 1))?.GameObjectId));
        // [133.28s] 264|40003437|7C00|000044D3|0||||2.842|1005F413|19b3c45d28a07bd8
        // [136.32s] 21|40003437|歐米茄|7C00|unknown_7c00|1005F413|MainTank|730003|605F0000|0|0|0|0|0|0|0|0|0|0|0|0|0|0|101270|115023|9100|10000|||103.17|87.80|0.00|-0.88|4031662|11125976|10000|10000|||100.42|99.57|0.00|2.92|000044E9|0|1|00||01|7C00|7C00|0.100|F798|2942613b9e0bb493
        world.Events.Add(136.32f, () => omega_40003437?.Cast(ActionId.Unknown7c00, castSeconds: 0f, targetId: party.Get(state.At(0, 1))?.GameObjectId));
        // [136.32s] 264|40003437|7C00|000044E9|0||||2.935|1005F413|8d7b6f8a63b28c03
        // [139.36s] 21|40003437|歐米茄|7C00|unknown_7c00|1005F413|MainTank|F1730006|53460000|0|0|0|0|0|0|0|0|0|0|0|0|0|0|100552|115023|10000|10000|||104.54|95.91|0.00|-0.81|3865399|11125976|10000|10000|||100.42|99.57|0.00|2.30|000044FE|0|1|00||01|7C00|7C00|0.100|DD5E|da9d30f3d9e4fff2
        world.Events.Add(139.36f, () => omega_40003437?.Cast(ActionId.Unknown7c00, castSeconds: 0f, targetId: party.Get(state.At(0, 1))?.GameObjectId));
        // [139.36s] 264|40003437|7C00|000044FE|0||||2.292|1005F413|639a83e8a8c32432
        // [139.76s] 20|40003437|歐米茄|7B64|嚴重錯誤|40003437|歐米茄|7.700|100.42|99.57|0.00|2.29|b8814ffa6754163a
        world.Events.Add(139.76f, () => omega_40003437?.Cast(ActionId.CriticalError, targetLocation: new Vector3(0.420f, -0.015f, -0.435f), castSeconds: 7.700f, targetId: omega_40003437?.GameObjectId));
        // [139.33s] 261|Change|40003437|CastBuffID|31588|CastDurationCurrent|0.0125|CastDurationMax|7.7000|Heading|2.2917|IsCasting1|1|5bbc361258d3708b
        // [140.25s] 261|Change|40003437|CastDurationCurrent|0.9309|NPCTargetID|1005909E|cdd2f7891d88e7f2
        // [147.73s] 22|40003437|歐米茄|7B64|嚴重錯誤|10045D8E|RegenHealer|750003|C0AF0000|DC0E|B7D0000|1B|7B648000|0|0|0|0|0|0|0|0|0|0|72988|72988|8400|10000|||102.79|100.07|0.00|3.11|3002072|11125976|10000|10000|||100.42|99.57|0.00|2.29|00004533|0|8|00||01|7B64|7B64|3.100|DD5E|cd711d4d318c5dce
        // [147.73s] 22|40003437|歐米茄|7B64|嚴重錯誤|1004CB37|PhysRangedDps|750003|D7C30000|DC0E|B7D0000|1B|7B648000|0|0|0|0|0|0|0|0|0|0|79865|79865|10000|10000|||100.30|102.65|0.00|3.11|3002072|11125976|10000|10000|||100.42|99.57|0.00|2.29|00004533|1|8|00||01|7B64|7B64|3.100|DD5E|37ebb7985cb80a95
        world.Events.Add(147.73f, () => omega_40003437?.Cast(ActionId.CriticalError, castSeconds: 0f, targetId: party.Get(state.At(3, 0))?.GameObjectId));
        // [147.73s] 22|40003437|歐米茄|7B64|嚴重錯誤|1006F2C9|MeleeDpsB|750003|89F30000|DC0E|B7D0000|1B|7B648000|0|0|0|0|0|0|0|0|0|0|73182|73182|2300|10000|||96.54|99.90|0.00|1.66|3002072|11125976|10000|10000|||100.42|99.57|0.00|2.29|00004533|2|8|00||01|7B64|7B64|3.100|DD5E|3403eb286a772787
        world.Events.Add(147.73f, () => omega_40003437?.Cast(ActionId.CriticalError, castSeconds: 0f, targetId: party.Get(state.At(0, 0))?.GameObjectId));
        // [147.73s] 22|40003437|歐米茄|7B64|嚴重錯誤|10059F54|ShieldHealer|750003|39570000|DC0E|B7D0000|1B|7B648000|0|0|0|0|0|0|0|0|0|0|73012|73012|7650|10000|||101.82|95.72|0.00|-0.36|3002072|11125976|10000|10000|||100.42|99.57|0.00|2.29|00004533|3|8|00||01|7B64|7B64|3.100|DD5E|4e28b2634aeb5021
        world.Events.Add(147.73f, () => omega_40003437?.Cast(ActionId.CriticalError, castSeconds: 0f, targetId: party.Get(state.At(1, 1))?.GameObjectId));
        // [147.73s] 22|40003437|歐米茄|7B64|嚴重錯誤|100484C3|MeleeDpsA|750003|BF9F0000|DC0E|B7D0000|1B|7B648000|0|0|0|0|0|0|0|0|0|0|79897|79897|8400|10000|||96.88|99.05|0.00|-1.71|3002072|11125976|10000|10000|||100.42|99.57|0.00|2.29|00004533|4|8|00||01|7B64|7B64|3.100|DD5E|e3bd3b1360270ecf
        world.Events.Add(147.73f, () => omega_40003437?.Cast(ActionId.CriticalError, castSeconds: 0f, targetId: party.Get(state.At(3, 1))?.GameObjectId));
        // [147.73s] 22|40003437|歐米茄|7B64|嚴重錯誤|1005F413|MainTank|750003|474C0000|DC0E|B7D0000|1B|7B648000|0|0|0|0|0|0|0|0|0|0|115023|115023|9200|10000|||105.61|95.05|-0.02|-0.86|3002072|11125976|10000|10000|||100.42|99.57|0.00|2.29|00004533|5|8|00||01|7B64|7B64|3.100|DD5E|c8b81f506e700972
        world.Events.Add(147.73f, () => omega_40003437?.Cast(ActionId.CriticalError, castSeconds: 0f, targetId: party.Get(state.At(0, 1))?.GameObjectId));
        // [147.73s] 22|40003437|歐米茄|7B64|嚴重錯誤|1005909E|CasterDps|750003|5AE70000|DC0E|B7D0000|1B|7B648000|0|0|0|0|0|0|0|0|0|0|114747|114747|5200|10000|||101.24|91.43|0.00|-1.00|3002072|11125976|10000|10000|||100.42|99.57|0.00|2.29|00004533|6|8|00||01|7B64|7B64|3.100|DD5E|a28fe73aa85200d3
        world.Events.Add(147.73f, () => omega_40003437?.Cast(ActionId.CriticalError, castSeconds: 0f, targetId: party.Get(state.At(1, 0))?.GameObjectId));
        // [147.73s] 22|40003437|歐米茄|7B64|嚴重錯誤|1005C8B8|OffTank|750003|D6AB0000|DC0E|B7D0000|1B|7B648000|0|0|0|0|0|0|0|0|0|0|79717|79717|10000|10000|||90.59|95.93|0.00|1.22|3002072|11125976|10000|10000|||100.42|99.57|0.00|2.29|00004533|7|8|00||01|7B64|7B64|3.100|DD5E|0d8f4b996b242f9e
        world.Events.Add(147.73f, () => omega_40003437?.Cast(ActionId.CriticalError, castSeconds: 0f, targetId: party.Get(state.At(2, 0))?.GameObjectId));
        // [147.73s] 264|40003437|7B64|00004533|1|-0.015|-0.015|-0.015|2.292|40003437|130fbe19da2d9867
        // [147.32s] 261|Change|40003437|CastBuffID|0|CastDurationCurrent|0.0000|CastDurationMax|0.0000|CastTargetID|E0000000|IsCasting1|0|IsCasting2|0|5ab365950d0567bb
        // [147.73s] 26|B7D|魔法受傷加重|1.00|40003437|歐米茄|10045D8E|RegenHealer|00|72988|11125976|7cd849fb0137e48c
        world.Events.Add(147.73f, () => party.Get(state.At(2, 1))?.AddStatus(StatusId.MagicVulnerabilityUp, 1.000f));
        // [147.73s] 26|B7D|魔法受傷加重|1.00|40003437|歐米茄|1005F413|MainTank|00|115023|11125976|5d48cfc1c6b27702
        world.Events.Add(147.73f, () => party.Get(state.At(0, 1))?.AddStatus(StatusId.MagicVulnerabilityUp, 1.000f));
        // [147.73s] 26|B7D|魔法受傷加重|1.00|40003437|歐米茄|1005909E|CasterDps|00|114747|11125976|59a7cf1722cf8d92
        world.Events.Add(147.73f, () => party.Get(state.At(1, 0))?.AddStatus(StatusId.MagicVulnerabilityUp, 1.000f));
        // [147.73s] 26|B7D|魔法受傷加重|1.00|40003437|歐米茄|1004CB37|PhysRangedDps|00|79865|11125976|eda38d7c68e29cf3
        world.Events.Add(147.73f, () => party.Get(state.At(3, 0))?.AddStatus(StatusId.MagicVulnerabilityUp, 1.000f));
        // [147.73s] 26|B7D|魔法受傷加重|1.00|40003437|歐米茄|10059F54|ShieldHealer|00|73012|11125976|af0efb150da0fb10
        world.Events.Add(147.73f, () => party.Get(state.At(1, 1))?.AddStatus(StatusId.MagicVulnerabilityUp, 1.000f));
        // [147.73s] 26|B7D|魔法受傷加重|1.00|40003437|歐米茄|1005C8B8|OffTank|00|79717|11125976|f99dd370699d391e
        world.Events.Add(147.73f, () => party.Get(state.At(2, 0))?.AddStatus(StatusId.MagicVulnerabilityUp, 1.000f));
        // [147.73s] 26|B7D|魔法受傷加重|1.00|40003437|歐米茄|1006F2C9|MeleeDpsB|00|73182|11125976|b09fb0999e9041aa
        world.Events.Add(147.73f, () => party.Get(state.At(0, 0))?.AddStatus(StatusId.MagicVulnerabilityUp, 1.000f));
        // [147.73s] 26|B7D|魔法受傷加重|1.00|40003437|歐米茄|100484C3|MeleeDpsA|00|79897|11125976|4360609773c1ed9f
        world.Events.Add(147.73f, () => party.Get(state.At(3, 1))?.AddStatus(StatusId.MagicVulnerabilityUp, 1.000f));
        // [148.76s] 30|B7D|魔法受傷加重|0.00|40003437|歐米茄|10045D8E|RegenHealer|00|72988|11125976|3ad67fc5b330ab0a
        world.Events.Add(148.76f, () => party.Get(state.At(2, 1))?.RemoveStatus(StatusId.MagicVulnerabilityUp));
        // [148.76s] 30|B7D|魔法受傷加重|0.00|40003437|歐米茄|1005F413|MainTank|00|115023|11125976|87119fa59da6247e
        world.Events.Add(148.76f, () => party.Get(state.At(0, 1))?.RemoveStatus(StatusId.MagicVulnerabilityUp));
        // [148.76s] 30|B7D|魔法受傷加重|0.00|40003437|歐米茄|1005909E|CasterDps|00|114747|11125976|c84a9b69acf20582
        world.Events.Add(148.76f, () => party.Get(state.At(1, 0))?.RemoveStatus(StatusId.MagicVulnerabilityUp));
        // [148.76s] 30|B7D|魔法受傷加重|0.00|40003437|歐米茄|1004CB37|PhysRangedDps|00|79865|11125976|379e54919676cb1b
        world.Events.Add(148.76f, () => party.Get(state.At(3, 0))?.RemoveStatus(StatusId.MagicVulnerabilityUp));
        // [148.76s] 30|B7D|魔法受傷加重|0.00|40003437|歐米茄|10059F54|ShieldHealer|00|73012|11125976|28708cd7b7d7edb2
        world.Events.Add(148.76f, () => party.Get(state.At(1, 1))?.RemoveStatus(StatusId.MagicVulnerabilityUp));
        // [148.76s] 30|B7D|魔法受傷加重|0.00|40003437|歐米茄|1005C8B8|OffTank|00|79717|11125976|b7555dae35c756ad
        world.Events.Add(148.76f, () => party.Get(state.At(2, 0))?.RemoveStatus(StatusId.MagicVulnerabilityUp));
        // [148.76s] 30|B7D|魔法受傷加重|0.00|40003437|歐米茄|1006F2C9|MeleeDpsB|00|73182|11125976|39510a0b981cf4d6
        world.Events.Add(148.76f, () => party.Get(state.At(0, 0))?.RemoveStatus(StatusId.MagicVulnerabilityUp));
        // [148.76s] 30|B7D|魔法受傷加重|0.00|40003437|歐米茄|100484C3|MeleeDpsA|00|79897|11125976|d8aef4c1bc1e029f
        world.Events.Add(148.76f, () => party.Get(state.At(3, 1))?.RemoveStatus(StatusId.MagicVulnerabilityUp));
        // [151.44s] 21|40003437|歐米茄|7C00|unknown_7c00|1005909E|CasterDps|730003|7EDD0000|0|0|0|0|0|0|0|0|0|0|0|0|0|0|114698|114747|5400|10000|||100.48|91.98|0.00|-0.09|2802538|11125976|10000|10000|||100.42|99.57|0.00|3.13|00004550|0|1|00||01|7C00|7C00|0.100|FFA8|2d2f747408557528
        // [monitors are their own scenario] world.Events.Add(151.44f, () => omega_40003437?.Cast(ActionId.Unknown7c00, castSeconds: 0f, targetId: party.Get(state.At(1, 0))?.GameObjectId));
        // [151.44s] 264|40003437|7C00|00004550|0||||3.133|1005909E|7ec4b83c2345515d
        // [154.48s] 21|40003437|歐米茄|7C00|unknown_7c00|1005909E|CasterDps|730003|8EF00000|0|0|0|0|0|0|0|0|0|0|0|0|0|0|95442|114747|6200|10000|||97.52|93.39|0.00|0.20|2565428|11125976|10000|10000|||100.42|99.57|0.00|-2.71|00004569|0|1|00||01|7C00|7C00|0.100|13BE|f7a4b01610c567f3
        // [monitors are their own scenario] world.Events.Add(154.48f, () => omega_40003437?.Cast(ActionId.Unknown7c00, castSeconds: 0f, targetId: party.Get(state.At(1, 0))?.GameObjectId));
        // [154.48s] 264|40003437|7C00|00004569|0||||-2.657|1005909E|ade420bd6a4d6cd5
        // [157.53s] 21|40003437|歐米茄|7C00|unknown_7c00|1005909E|CasterDps|730003|9AE70000|0|0|0|0|0|0|0|0|0|0|0|0|0|0|91647|114747|6400|10000|||96.85|93.77|0.00|0.55|2308198|11125976|10000|10000|||100.42|99.57|0.00|-2.59|0000457F|0|1|00||01|7C00|7C00|0.100|166C|85accaf55e8cc55a
        // [monitors are their own scenario] world.Events.Add(157.53f, () => omega_40003437?.Cast(ActionId.Unknown7c00, castSeconds: 0f, targetId: party.Get(state.At(1, 0))?.GameObjectId));
        // [157.53s] 264|40003437|7C00|0000457F|0||||-2.591|1005909E|9c2a9cc47b6cf916
        // [157.93s] 22|40003437|歐米茄|7B46|unknown_7b46|40003437|歐米茄|1B|7B468000|0|0|0|0|0|0|0|0|0|0|0|0|0|0|2308198|11125976|10000|10000|||100.42|99.57|0.00|-2.59|2308198|11125976|10000|10000|||100.42|99.57|0.00|-2.59|00004585|0|1|00||01|7B46|7B46|1.100|5F1F|7bc3e688855b95c9
        // [monitors are their own scenario] world.Events.Add(157.93f, () => omega_40003437?.Cast(ActionId.Unknown7b46, castSeconds: 0f, targetId: omega_40003437?.GameObjectId));
        // [157.93s] 264|40003437|7B46|00004585|1|99.992|99.992|-0.015|-0.807|E0000000|31db7b7f80c57023
        // [158.51s] 270|40003437|-0.8069|0000|005A|99.9923|99.9923|0.0457|4af65b616cc1e500
        // [monitors are their own scenario] world.Events.Add(158.51f, () => omega_40003437?.SetPosition(new Vector3(-0.008f, 0.046f, -0.008f)));
        // [159.31s] 20|40003437|歐米茄|7B6B|探測式波動砲|40003437|歐米茄|9.700|99.99|99.99|0.00|-1.07|936f47f328705215
        // [monitors are their own scenario] world.Events.Add(159.31f, () => omega_40003437?.Cast(ActionId.OversampledWaveCannon, targetLocation: new Vector3(-0.008f, 0.046f, -0.008f), castSeconds: 9.700f, targetId: omega_40003437?.GameObjectId));
        // [158.92s] 261|Change|40003437|CastBuffID|31595|CastDurationCurrent|0.0502|CastDurationMax|9.7000|CastTargetID|40003437|Heading|-1.2090|IsCasting1|1|IsCasting2|1|PosX|99.9923|PosY|99.9923|PosZ|0.0000|8519a233ff9d480e
        // [159.49s] 261|Change|40003437|CastDurationCurrent|0.5881|Heading|3.1416|PosX|99.9923|PosY|99.9923|PosZ|0.0000|495395e783ba891a
        // [169.28s] 21|40003437|歐米茄|7B6B|探測式波動砲|40003437|歐米茄|1B|7B6B8000|0|0|0|0|0|0|0|0|0|0|0|0|0|0|1311596|11125976|10000|10000|||99.99|99.99|0.00|3.14|1311596|11125976|10000|10000|||99.99|99.99|0.00|3.14|000045D7|0|1|00||01|7B6B|7B6B|3.100|FFFF|9f761ada63f543fa
        // [169.28s] 264|40003437|7B6B|000045D7|0||||3.142|40003437|e38cfb3bcd8c08ff
        // [168.84s] 261|Change|40003437|CastBuffID|0|CastDurationCurrent|0.0000|CastDurationMax|0.0000|CastTargetID|E0000000|IsCasting1|0|IsCasting2|0|4f433555a7ccb61d
        // [173.40s] 21|40003437|歐米茄|7C00|unknown_7c00|1005F413|MainTank|730003|701C0000|0|0|0|0|0|0|0|0|0|0|0|0|0|0|115023|115023|9600|10000|||90.29|97.47|0.00|-2.08|1249715|11125976|10000|10000|||99.99|99.99|0.00|-1.81|000045E8|0|1|00||01|7C00|7C00|0.100|345B|874f4e7f0f687c79
        // [monitors are their own scenario] world.Events.Add(173.40f, () => omega_40003437?.Cast(ActionId.Unknown7c00, castSeconds: 0f, targetId: party.Get(state.At(0, 1))?.GameObjectId));
        // [173.40s] 264|40003437|7C00|000045E8|0||||-1.857|1005F413|5f0166c21c814321
        // [175.23s] 20|40003437|歐米茄|7B48|離子流出|40003437|歐米茄|9.700|99.99|99.99|0.00|-1.86|b6901b67254e636f
        // [monitors are their own scenario] world.Events.Add(175.23f, () => omega_40003437?.Cast(ActionId.IonEfflux, targetLocation: new Vector3(-0.008f, 0.046f, -0.008f), castSeconds: 9.700f, targetId: omega_40003437?.GameObjectId));
        // [174.77s] 261|Change|40003437|CastBuffID|31560|CastDurationCurrent|0.0254|CastDurationMax|9.7000|CastTargetID|40003437|Heading|-1.8566|IsCasting1|1|IsCasting2|1|e5178fa449b56827
        // [185.20s] 22|40003437|歐米茄|7B48|離子流出|1005F413|MainTank|3|967F4098|1B|7B488000|0|0|0|0|0|0|0|0|0|0|0|0|104447|115023|10000|10000|||87.95|95.80|0.00|-0.32|1109071|11125976|10000|10000|||99.99|99.99|0.00|-1.86|000045FB|0|2|00||01|7B48|7B48|3.100|345B|9468979048699dd7
        // [185.20s] 22|40003437|歐米茄|7B48|離子流出|1006F2C9|MeleeDpsB|3|967F4098|1B|7B488000|0|0|0|0|0|0|0|0|0|0|0|0|73182|73182|1700|10000|||88.98|106.58|0.00|2.11|1109071|11125976|10000|10000|||99.99|99.99|0.00|-1.86|000045FB|1|2|00||01|7B48|7B48|3.100|345B|db3ca11f4140daed
        // [monitors are their own scenario] world.Events.Add(185.20f, () => omega_40003437?.Cast(ActionId.IonEfflux, castSeconds: 0f, targetId: party.Get(state.At(0, 0))?.GameObjectId));
        // [185.20s] 264|40003437|7B48|000045FB|1|-0.015|-0.015|-0.015|-1.857|40003437|4a6268d0d216c8e4
        // [185.20s] 34|40003437|歐米茄|40003437|歐米茄|00|731fe3317df9f778
        // [monitors are their own scenario] world.Events.Add(185.20f, () => omega_40003437?.SetTargetable(false));
        // [184.80s] 261|Change|40003437|CastBuffID|0|CastDurationCurrent|0.0000|CastDurationMax|0.0000|CastTargetID|E0000000|IsCasting1|0|IsCasting2|0|8fa5d25ca9688b04
    }

    private void Run_Omega_40003358_1()
    {
        SimEnemy? omega_40003358_1 = null;
        // [6.90s] 271|40003358|0.0000|00|00|100.0000|100.0000|0.0000|2d046a6034c286d5
        world.Events.Add(6.90f, () => omega_40003358_1?.SetPosition(new Placement(new Vector3(0.000f, 0.000f, 0.000f), 0.000f)));
        // [6.56s] 03|40003358|歐米茄|00|1|0000|00||7636|9020|44|44|0|10000|||100.00|100.00|0.00|0.00|6fbb3f23f7e99d7f
        world.Events.Add(6.56f, () => omega_40003358_1 = world.SpawnEnemy(new EnemySpawnConfig(BNpcBaseId: BNpcBaseId.OmegaHelper, NameId: BNpcNameId.OmegaFinal, Level: 1, Targetable: false, EnemyList: EnemyListMode.Never, IsVisible: false, Placement: new Placement(new Vector3(0.000f, 0.000f, 0.000f), 0.000f))));
        // [6.99s] 20|40003358|歐米茄|7B4F|速射式波動砲|E0000000||4.700|100.00|100.00|0.00|0.00|5de19d0b9c5b9a46
        world.Events.Add(6.99f, () => omega_40003358_1?.Cast(ActionId.RapidFireWaveCannon, targetLocation: new Vector3(-0.008f, -0.015f, -0.008f), castSeconds: 4.700f, fireDelay: 0.26f));
        // [6.56s] 261|Change|40003358|CastBuffID|31567|CastDurationCurrent|0.0125|CastDurationMax|4.7000|CastGroundTargetX|99.9923|CastGroundTargetY|99.9923|IsCasting1|1|IsCasting2|1|51ed1b2e6fc81316
        // [11.95s] 21|40003358|歐米茄|7B4F|速射式波動砲|E0000000||0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|||||||||||44|44|0|10000|||100.00|100.00|0.00|0.00|0000418B|0|0|00||01|7B4F|7B4F|2.100|7FFF|2b94ef7b82ade1a7
        // [11.95s] 264|40003358|7B4F|0000418B|1|99.992|99.992|-0.015|0.000|E0000000|aec9d170b9e7644a
        // [11.52s] 261|Change|40003358|CastBuffID|0|CastDurationCurrent|0.0000|CastDurationMax|0.0000|IsCasting1|0|IsCasting2|0|0c9d6799d3b7771d
        // [14.05s] 21|40003358|歐米茄|7B50|速射式波動砲|E0000000||0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|||||||||||44|44|0|10000|||100.00|100.00|0.00|0.00|0000418D|0|0|00||01|7B50|7B50|2.100|7FFF|6bf22606005271ab
        world.Events.Add(14.05f, () => omega_40003358_1?.Cast(ActionId.RapidFireWaveCannon_7B50, castSeconds: 0f));
        // [14.05s] 264|40003358|7B50|0000418D|1|-0.015|-0.015|-0.015|0.000|40003358|2244a7ff06616a58
        // [16.10s] 21|40003358|歐米茄|7B51|速射式波動砲|E0000000||0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|||||||||||44|44|0|10000|||100.00|100.00|0.00|0.00|0000418F|0|0|00||01|7B51|7B51|2.100|7FFF|d187802e58ddbfd1
        world.Events.Add(16.10f, () => omega_40003358_1?.Cast(ActionId.RapidFireWaveCannon_7B51, castSeconds: 0f));
        // [16.10s] 264|40003358|7B51|0000418F|1|-0.015|-0.015|-0.015|0.000|40003358|a28c16a8742e1384
        // [18.16s] 21|40003358|歐米茄|7B52|速射式波動砲|E0000000||0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|||||||||||44|44|0|10000|||100.00|100.00|0.00|0.00|00004191|0|0|00||01|7B52|7B52|2.100|7FFF|d813f17d6af6ba47
        world.Events.Add(18.16f, () => omega_40003358_1?.Cast(ActionId.RapidFireWaveCannon_7B52, castSeconds: 0f));
        // [18.16s] 264|40003358|7B52|00004191|1|-0.015|-0.015|-0.015|0.000|40003358|52d7f6dad6989155
        // [22.23s] 21|40003358|歐米茄|7B50|速射式波動砲|E0000000||0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|||||||||||44|44|0|10000|||100.00|100.00|0.00|0.00|00004196|0|0|00||01|7B50|7B50|2.100|7FFF|c8f8eec0f9bd5780
        world.Events.Add(22.23f, () => omega_40003358_1?.Cast(ActionId.RapidFireWaveCannon_7B50, castSeconds: 0f));
        // [22.23s] 264|40003358|7B50|00004196|1|-0.015|-0.015|-0.015|0.000|40003358|964a435533c61941
        // [24.28s] 21|40003358|歐米茄|7B51|速射式波動砲|E0000000||0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|||||||||||44|44|0|10000|||100.00|100.00|0.00|0.00|0000419C|0|0|00||01|7B51|7B51|2.100|7FFF|c870cedb25a2f93e
        world.Events.Add(24.28f, () => omega_40003358_1?.Cast(ActionId.RapidFireWaveCannon_7B51, castSeconds: 0f));
        // [24.28s] 264|40003358|7B51|0000419C|1|-0.015|-0.015|-0.015|0.000|40003358|4a78e5ea0190f1ce
        // [26.33s] 21|40003358|歐米茄|7B52|速射式波動砲|E0000000||0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|||||||||||44|44|0|10000|||100.00|100.00|0.00|0.00|000041A3|0|0|00||01|7B52|7B52|2.100|7FFF|33f85a46424c68bb
        world.Events.Add(26.33f, () => omega_40003358_1?.Cast(ActionId.RapidFireWaveCannon_7B52, castSeconds: 0f));
        // [26.33s] 264|40003358|7B52|000041A3|1|-0.015|-0.015|-0.015|0.000|40003358|960861e9f16fea5e
        // [53.31s] 271|40003358|3.1415|00|00|100.0000|114.0000|0.0000|3a9c2db4103898ab
        world.Events.Add(53.31f, () => omega_40003358_1?.SetPosition(new Placement(new Vector3(0.000f, 0.000f, 14.000f), 3.142f)));
        // [53.40s] 20|40003358|歐米茄|7B5F|潛在錯誤：下溢|40003358|歐米茄|9.700|100.00|114.00|0.00|3.14|c2c0cf75c9d18989
        world.Events.Add(53.40f, () => omega_40003358_1?.Cast(ActionId.LatentDefectUnderflow, targetLocation: new Vector3(-0.008f, -0.015f, 13.970f), castSeconds: 9.700f, targetId: omega_40003358_1?.GameObjectId));
        // [53.03s] 261|Change|40003358|CastBuffID|31583|CastDurationCurrent|0.0379|CastDurationMax|9.7000|CastTargetID|40003358|IsCasting1|1|IsCasting2|1|c633dffe9d145468
        // [63.38s] 21|40003358|歐米茄|7B5F|潛在錯誤：下溢|1006F2C9|MeleeDpsB|3|0|E|DC80000|1B|7B5F8000|0|0|0|0|0|0|0|0|0|0|73182|73182|3650|10000|||96.33|111.50|0.00|2.83|44|44|0|10000|||100.00|114.00|0.00|3.14|000042B6|0|1|00||01|7B5F|7B5F|1.100|FFFE|394e48986a8c1efc
        // [62.94s] 261|Change|40003358|CastBuffID|0|CastDurationCurrent|0.0000|CastDurationMax|0.0000|CastTargetID|E0000000|IsCasting1|0|IsCasting2|0|d43304a1b462ae3c
        // [63.38s] 264|40003358|7B5F|000042B6|0||||3.141|40003358|0104b8bf8a226928
        // [64.00s] 26|DC8|潛在錯誤：下溢|10.00|40003358|歐米茄|1006F2C9|MeleeDpsB|00|73182|44|15b0190fb4887ed1
        // [65.07s] 271|40003358|0.8574|00|00|96.5028|111.4818|0.0000|08e4f8ef4ba15490
        world.Events.Add(65.07f, () => omega_40003358_1?.SetPosition(new Placement(new Vector3(-3.497f, 0.000f, 11.482f), 0.857f)));
        // [65.16s] 22|40003358|歐米茄|7B63|更新|1006F2C9|MeleeDpsB|750003|C2A0000|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|58315|73182|3950|10000|||96.33|111.50|0.00|2.83|44|44|0|10000|||96.50|111.48|0.00|0.86|000042C2|0|8|00||01|7B63|7B63|1.100|A2EE|72be5b3276f5fc94
        // [65.16s] 22|40003358|歐米茄|7B63|更新|1005C8B8|OffTank|750003|BFD0000|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|62844|79717|10000|10000|||95.37|110.48|-0.02|0.97|44|44|0|10000|||96.50|111.48|0.00|0.86|000042C2|1|8|00||01|7B63|7B63|1.100|A2EE|05fbe83874793705
        // [65.16s] 22|40003358|歐米茄|7B63|更新|10045D8E|RegenHealer|750003|B3E0000|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|60159|72988|8400|10000|||88.01|103.37|0.00|-2.39|44|44|0|10000|||96.50|111.48|0.00|0.86|000042C2|2|8|00||01|7B63|7B63|1.100|A2EE|4186f192bc0a41e9
        // [65.16s] 22|40003358|歐米茄|7B63|更新|1005F413|MainTank|750003|67C0000|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|113701|115023|9300|10000|||87.79|103.26|0.00|1.83|44|44|0|10000|||96.50|111.48|0.00|0.86|000042C2|3|8|00||01|7B63|7B63|1.100|A2EE|8da2979d4cf863df
        // [65.16s] 22|40003358|歐米茄|7B63|更新|100484C3|MeleeDpsA|750003|D130000|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|47964|79897|3000|10000|||113.20|103.80|0.00|-1.89|44|44|0|10000|||96.50|111.48|0.00|0.86|000042C2|4|8|00||01|7B63|7B63|1.100|A2EE|123e970c5e69ae0f
        // [65.16s] 22|40003358|歐米茄|7B63|更新|1005909E|CasterDps|750003|6220000|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|95133|114747|3200|10000|||114.07|100.20|0.00|-2.00|44|44|0|10000|||96.50|111.48|0.00|0.86|000042C2|5|8|00||01|7B63|7B63|1.100|A2EE|2974103aa044d123
        // [65.16s] 22|40003358|歐米茄|7B63|更新|10059F54|ShieldHealer|750003|B820000|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|58842|73012|9600|10000|||100.24|86.78|0.00|-0.47|44|44|0|10000|||96.50|111.48|0.00|0.86|000042C2|6|8|00||01|7B63|7B63|1.100|A2EE|ac49181df09ed529
        // [65.16s] 22|40003358|歐米茄|7B63|更新|1004CB37|PhysRangedDps|750003|CD40000|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|59279|79865|10000|10000|||95.37|88.68|0.00|0.85|44|44|0|10000|||96.50|111.48|0.00|0.86|000042C2|7|8|00||01|7B63|7B63|1.100|A2EE|bd7077f9553e5ea2
        // [65.16s] 264|40003358|7B63|000042C2|1|-0.015|-0.015|-0.015|0.857|40003358|354d2105566b2f9d
        // [68.29s] 271|40003358|0.3851|00|00|106.6345|86.8749|0.0000|27b3021732849c09
        world.Events.Add(68.29f, () => omega_40003358_1?.SetPosition(new Placement(new Vector3(6.635f, 0.000f, -13.125f), 0.385f)));
        // [68.38s] 22|40003358|歐米茄|7B63|更新|1004CB37|PhysRangedDps|750003|0|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|64778|79865|10000|10000|||107.28|87.12|0.00|0.39|44|44|0|10000|||106.63|86.87|0.00|0.39|000042DA|0|8|00||01|7B63|7B63|1.100|8FB0|abf1d46b05c23bbb
        // [68.38s] 22|40003358|歐米茄|7B63|更新|100484C3|MeleeDpsA|750003|0|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|46395|79897|3200|10000|||110.83|95.32|0.00|-2.16|44|44|0|10000|||106.63|86.87|0.00|0.39|000042DA|1|8|00||01|7B63|7B63|1.100|8FB0|c0f3dfa20de2be88
        // [68.38s] 22|40003358|歐米茄|7B63|更新|10059F54|ShieldHealer|750003|0|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|55846|73012|10000|10000|||99.90|86.86|0.00|0.03|44|44|0|10000|||106.63|86.87|0.00|0.39|000042DA|2|8|00||01|7B63|7B63|1.100|8FB0|026a61917d68d0b3
        // [68.38s] 22|40003358|歐米茄|7B63|更新|1005909E|CasterDps|750003|0|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|82071|114747|3400|10000|||113.94|100.11|0.00|-1.58|44|44|0|10000|||106.63|86.87|0.00|0.39|000042DA|3|8|00||01|7B63|7B63|1.100|8FB0|7b6445274cf150bc
        // [68.38s] 22|40003358|歐米茄|7B63|更新|10045D8E|RegenHealer|750003|0|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|55384|72988|7600|10000|||89.55|95.34|0.00|1.15|44|44|0|10000|||106.63|86.87|0.00|0.39|000042DA|4|8|00||01|7B63|7B63|1.100|8FB0|6dd2565fc4c4564b
        // [68.38s] 22|40003358|歐米茄|7B63|更新|1005F413|MainTank|750003|0|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|113626|115023|9500|10000|||87.79|103.26|0.00|1.83|44|44|0|10000|||106.63|86.87|0.00|0.39|000042DA|5|8|00||01|7B63|7B63|1.100|8FB0|16456a4b983d4bbd
        // [68.38s] 22|40003358|歐米茄|7B63|更新|1005C8B8|OffTank|750003|0|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|57428|79717|10000|10000|||104.60|112.23|0.00|1.73|44|44|0|10000|||106.63|86.87|0.00|0.39|000042DA|6|8|00||01|7B63|7B63|1.100|8FB0|5ad65261d80ae051
        // [68.38s] 22|40003358|歐米茄|7B63|更新|1006F2C9|MeleeDpsB|750003|0|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|45542|73182|3750|10000|||96.33|111.50|0.00|2.83|44|44|0|10000|||106.63|86.87|0.00|0.39|000042DA|7|8|00||01|7B63|7B63|1.100|8FB0|629998e43acc3a9f
        // [68.38s] 264|40003358|7B63|000042DA|1|-0.015|-0.015|-0.015|0.385|40003358|7a2ebeb9bbf68aad
        // [69.37s] 30|DC8|潛在錯誤：下溢|0.00|40003358|歐米茄|1006F2C9|MeleeDpsB|00|73182|44|d282bbc5752d31bf
        // [74.37s] 271|40003358|-1.5709|00|00|114.0000|100.0000|0.0000|0457c0f88b76b9a3
        world.Events.Add(74.37f, () => omega_40003358_1?.SetPosition(new Placement(new Vector3(14.000f, 0.000f, 0.000f), -1.571f)));
        // [74.46s] 20|40003358|歐米茄|7B5F|潛在錯誤：下溢|40003358|歐米茄|9.700|114.00|100.00|0.00|-1.57|f0ebee8d9f2786f9
        world.Events.Add(74.46f, () => omega_40003358_1?.Cast(ActionId.LatentDefectUnderflow, targetLocation: new Vector3(13.970f, -0.015f, -0.008f), castSeconds: 9.700f, targetId: omega_40003358_1?.GameObjectId));
        // [74.11s] 261|Change|40003358|CastBuffID|31583|CastDurationCurrent|0.0120|CastDurationMax|9.7000|CastTargetID|40003358|IsCasting1|1|IsCasting2|1|34ec9bb22ae1d072
        // [84.43s] 21|40003358|歐米茄|7B5F|潛在錯誤：下溢|1005C8B8|OffTank|3|0|E|DC80000|1B|7B5F8000|0|0|0|0|0|0|0|0|0|0|79717|79717|10000|10000|||111.53|103.29|0.00|-1.85|44|44|0|10000|||114.00|100.00|0.00|-1.57|00004359|0|1|00||01|7B5F|7B5F|1.100|3FFF|362e4e8dec545e9c
        // [84.43s] 264|40003358|7B5F|00004359|0||||-1.571|40003358|2f7e86176f17f37f
        // [84.05s] 261|Change|40003358|CastBuffID|0|CastDurationCurrent|0.0000|CastDurationMax|0.0000|CastTargetID|E0000000|IsCasting1|0|IsCasting2|0|2c343a2b938b50f4
        // [85.06s] 26|DC8|潛在錯誤：下溢|10.00|40003358|歐米茄|1005C8B8|OffTank|00|79717|44|5638371b4635e38d
        // [85.64s] 271|40003358|-0.7016|00|00|104.6466|110.6272|0.0000|a68d077e4027cd12
        world.Events.Add(85.64f, () => omega_40003358_1?.SetPosition(new Placement(new Vector3(4.647f, 0.000f, 10.627f), -0.702f)));
        // [85.73s] 22|40003358|歐米茄|7B63|更新|1005909E|CasterDps|750003|5B20000|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|103191|114747|5800|10000|||105.21|109.87|0.00|-0.30|44|44|0|10000|||104.65|110.63|0.00|-0.70|00004365|0|8|00||01|7B63|7B63|1.100|636A|b8e183aef4f37bd7
        // [85.73s] 22|40003358|歐米茄|7B63|更新|10045D8E|RegenHealer|750003|C320000|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|35778|72988|1200|10000|||104.12|110.99|0.00|-2.78|44|44|0|10000|||104.65|110.63|0.00|-0.70|00004365|1|8|00||01|7B63|7B63|1.100|636A|971852c51b7b58c2
        // [85.73s] 22|40003358|歐米茄|7B63|更新|1005C8B8|OffTank|750003|B690000|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|40094|79717|10000|10000|||111.53|103.29|0.00|-1.85|44|44|0|10000|||104.65|110.63|0.00|-0.70|00004365|2|8|00||01|7B63|7B63|1.100|636A|2847bc5d11c82383
        // [85.73s] 22|40003358|歐米茄|7B63|更新|10059F54|ShieldHealer|750003|C0B0000|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|46704|73012|8700|10000|||111.38|103.09|0.00|2.34|44|44|0|10000|||104.65|110.63|0.00|-0.70|00004365|3|8|00||01|7B63|7B63|1.100|636A|2552ad36d8de702a
        // [85.73s] 22|40003358|歐米茄|7B63|更新|1006F2C9|MeleeDpsB|750003|C210000|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|35689|73182|3250|10000|||87.56|106.88|0.00|3.02|44|44|0|10000|||104.65|110.63|0.00|-0.70|00004365|4|8|00||01|7B63|7B63|1.100|636A|a35b4f31645fe7cc
        // [85.73s] 22|40003358|歐米茄|7B63|更新|1004CB37|PhysRangedDps|750003|CA90000|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|38064|79865|10000|10000|||85.90|100.04|0.00|1.54|44|44|0|10000|||104.65|110.63|0.00|-0.70|00004365|5|8|00||01|7B63|7B63|1.100|636A|99bc18091bc7b4d4
        // [85.73s] 22|40003358|歐米茄|7B63|更新|1005F413|MainTank|750003|64E0000|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|98265|115023|10000|10000|||105.46|89.56|0.00|-1.93|44|44|0|10000|||104.65|110.63|0.00|-0.70|00004365|6|8|00||01|7B63|7B63|1.100|636A|3bdbf61e2f64ddb3
        // [85.73s] 22|40003358|歐米茄|7B63|更新|100484C3|MeleeDpsA|750003|CD50000|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|40686|79897|4400|10000|||99.93|84.18|0.00|0.00|44|44|0|10000|||104.65|110.63|0.00|-0.70|00004365|7|8|00||01|7B63|7B63|1.100|636A|3e200449d4374c66
        // [85.73s] 264|40003358|7B63|00004365|1|-0.015|-0.015|-0.015|-0.702|40003358|8349c4c13f671c75
        // [88.86s] 271|40003358|2.3268|00|00|92.1329|94.2319|0.0000|d157994cd702e1c7
        world.Events.Add(88.86f, () => omega_40003358_1?.SetPosition(new Placement(new Vector3(-7.867f, 0.000f, -5.768f), 2.327f)));
        // [88.95s] 22|40003358|歐米茄|7B63|更新|1006F2C9|MeleeDpsB|750003|B620000|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|48020|73182|3450|10000|||91.48|94.82|0.00|2.33|44|44|0|10000|||92.13|94.23|0.00|2.33|00004380|0|8|00||01|7B63|7B63|1.100|DECD|bec9b00d44a9b242
        // [88.95s] 22|40003358|歐米茄|7B63|更新|1005F413|MainTank|750003|6090000|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|115023|115023|9000|10000|||96.50|87.22|0.00|-0.65|44|44|0|10000|||92.13|94.23|0.00|2.33|00004380|1|8|00||01|7B63|7B63|1.100|DECD|9924e917dd105bd5
        // [88.95s] 22|40003358|歐米茄|7B63|更新|1004CB37|PhysRangedDps|750003|C660000|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|67745|79865|10000|10000|||86.20|100.05|0.00|1.58|44|44|0|10000|||92.13|94.23|0.00|2.33|00004380|2|8|00||01|7B63|7B63|1.100|DECD|0e89a29d25628797
        // [88.95s] 22|40003358|歐米茄|7B63|更新|100484C3|MeleeDpsA|750003|CE20000|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|31347|79897|4600|10000|||99.93|84.18|0.00|0.00|44|44|0|10000|||92.13|94.23|0.00|2.33|00004380|3|8|00||01|7B63|7B63|1.100|DECD|76763dc025ff73bb
        // [88.95s] 22|40003358|歐米茄|7B63|更新|10045D8E|RegenHealer|750003|B800000|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|64904|72988|0|10000|||104.12|110.99|0.00|-2.78|44|44|0|10000|||92.13|94.23|0.00|2.33|00004380|4|8|00||01|7B63|7B63|1.100|DECD|cc5c518cc5409677
        // [88.95s] 22|40003358|歐米茄|7B63|更新|1005909E|CasterDps|750003|5D40000|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|98891|114747|6600|10000|||97.76|114.79|0.00|2.99|44|44|0|10000|||92.13|94.23|0.00|2.33|00004380|5|8|00||01|7B63|7B63|1.100|DECD|ae8df2c36c0fc52e
        // [88.95s] 22|40003358|歐米茄|7B63|更新|10059F54|ShieldHealer|750003|BC20000|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|37081|73012|8900|10000|||114.03|94.10|0.00|-1.38|44|44|0|10000|||92.13|94.23|0.00|2.33|00004380|6|8|00||01|7B63|7B63|1.100|DECD|ece62c64651b72ea
        // [88.95s] 22|40003358|歐米茄|7B63|更新|1005C8B8|OffTank|750003|BFC0000|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|69081|79717|10000|10000|||113.48|105.55|0.00|-1.96|44|44|0|10000|||92.13|94.23|0.00|2.33|00004380|7|8|00||01|7B63|7B63|1.100|DECD|a8969802ea8cbd02
        // [88.95s] 264|40003358|7B63|00004380|1|-0.015|-0.015|-0.015|2.327|40003358|3db97630a4c33f65
        // [92.12s] 21|40003358|歐米茄|7B5A|嚴重錯誤：下溢|10045D8E|RegenHealer|1B|7B5A8000|0|0|0|0|0|0|0|0|0|0|0|0|0|0|50871|72988|0|10000|||104.12|110.99|0.00|-2.78|44|44|0|10000|||92.13|94.23|0.00|2.33|00004399|0|1|00||01|7B5A|7B5A|1.100|DECD|e9a8b0acc5eda0a9
        // [92.12s] 264|40003358|7B5A|00004399|0||||2.327|10045D8E|3615b56bc28e7660
        // [92.12s] 30|DC8|潛在錯誤：下溢|0.00|40003358|歐米茄|1005C8B8|OffTank|00|79717|44|2a40b5671abd12fa
        // [93.24s] 21|40003358|歐米茄|7B5B|嚴重錯誤：性能|1004CB37|PhysRangedDps|1B|7B5B8000|0|0|0|0|0|0|0|0|0|0|0|0|0|0|53084|79865|10000|10000|||85.44|100.05|0.00|1.58|44|44|0|10000|||92.13|94.23|0.00|2.33|000043A2|0|1|00||01|7B5B|7B5B|1.100|DECD|99ffab599624ad22
        // [93.24s] 264|40003358|7B5B|000043A2|0||||2.327|1004CB37|b05b6a2110d2cd80
        // [95.43s] 271|40003358|2.3562|00|00|90.1005|109.8995|0.0000|7ecffdf267de976c
        world.Events.Add(95.43f, () => omega_40003358_1?.SetPosition(new Placement(new Vector3(-9.900f, 0.000f, 9.900f), 2.356f)));
        // [95.52s] 20|40003358|歐米茄|7B5F|潛在錯誤：下溢|40003358|歐米茄|9.700|90.10|109.90|0.00|2.36|c0fcf21deaeac0e3
        world.Events.Add(95.52f, () => omega_40003358_1?.Cast(ActionId.LatentDefectUnderflow, targetLocation: new Vector3(-9.926f, -0.015f, 9.880f), castSeconds: 9.700f, targetId: omega_40003358_1?.GameObjectId));
        // [95.09s] 261|Change|40003358|CastBuffID|31583|CastDurationCurrent|0.0137|CastDurationMax|9.7000|CastTargetID|40003358|IsCasting1|1|IsCasting2|1|03585eee153e3932
        // [105.50s] 21|40003358|歐米茄|7B5F|潛在錯誤：下溢|1005909E|CasterDps|3|0|E|DC80000|1B|7B5F8000|0|0|0|0|0|0|0|0|0|0|114747|114747|5400|10000|||88.06|105.79|0.00|-2.75|44|44|0|10000|||90.10|109.90|0.00|2.36|000043FD|0|1|00||01|7B5F|7B5F|1.100|DFFF|331c1e3fa3e20a5a
        // [105.50s] 264|40003358|7B5F|000043FD|0||||2.356|40003358|765698937bfa9755
        // [105.07s] 261|Change|40003358|CastBuffID|0|CastDurationCurrent|0.0000|CastDurationMax|0.0000|CastTargetID|E0000000|IsCasting1|0|IsCasting2|0|edf42cc29b4c92ce
        // [106.12s] 26|DC8|潛在錯誤：下溢|10.00|40003358|歐米茄|1005909E|CasterDps|00|114747|44|f8acf650546d9cab
        // [106.88s] 271|40003358|0.0420|00|00|87.9330|103.6197|0.0000|be62f692b778d2b0
        world.Events.Add(106.88f, () => omega_40003358_1?.SetPosition(new Placement(new Vector3(-12.067f, 0.000f, 3.620f), 0.042f)));
        // [106.97s] 22|40003358|歐米茄|7B63|更新|1004CB37|PhysRangedDps|750003|A970000|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|57722|79865|10000|10000|||87.89|103.20|0.00|1.86|44|44|0|10000|||87.93|103.62|0.00|0.04|00004408|0|8|00||01|7B63|7B63|1.100|81B6|231954eb814c9eb3
        // [106.97s] 22|40003358|歐米茄|7B63|更新|1005909E|CasterDps|750003|0|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|114747|114747|5400|10000|||87.94|104.42|0.00|2.96|44|44|0|10000|||87.93|103.62|0.00|0.04|00004408|1|8|00||01|7B63|7B63|1.100|81B6|2147fe8edf0dfd0c
        // [106.97s] 22|40003358|歐米茄|7B63|更新|10059F54|ShieldHealer|750003|A2D0000|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|57813|73012|6300|10000|||89.86|94.10|0.00|1.04|44|44|0|10000|||87.93|103.62|0.00|0.04|00004408|2|8|00||01|7B63|7B63|1.100|81B6|3d15aec67091a02f
        // [106.97s] 22|40003358|歐米茄|7B63|更新|100484C3|MeleeDpsA|750003|B370000|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|58354|79897|5800|10000|||89.69|94.52|0.00|1.04|44|44|0|10000|||87.93|103.62|0.00|0.04|00004408|3|8|00||01|7B63|7B63|1.100|81B6|15adbe9d3485178e
        // [106.97s] 22|40003358|歐米茄|7B63|更新|10045D8E|RegenHealer|750003|9CA0000|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|51605|72988|8400|10000|||107.85|113.91|0.00|2.54|44|44|0|10000|||87.93|103.62|0.00|0.04|00004408|4|8|00||01|7B63|7B63|1.100|81B6|e19b2f388d548f25
        // [106.97s] 22|40003358|歐米茄|7B63|更新|1006F2C9|MeleeDpsB|750003|A4A0000|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|58150|73182|1450|10000|||110.15|110.12|0.00|-0.29|44|44|0|10000|||87.93|103.62|0.00|0.04|00004408|5|8|00||01|7B63|7B63|1.100|81B6|2504e86d8dafa3c8
        // [106.97s] 22|40003358|歐米茄|7B63|更新|1005C8B8|OffTank|750003|9840000|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|61420|79717|10000|10000|||102.02|83.89|0.00|0.10|44|44|0|10000|||87.93|103.62|0.00|0.04|00004408|6|8|00||01|7B63|7B63|1.100|81B6|71e77a6fce23f90b
        // [106.97s] 22|40003358|歐米茄|7B63|更新|1005F413|MainTank|750003|3400000|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|115023|115023|7400|10000|||113.69|87.11|0.00|-0.82|44|44|0|10000|||87.93|103.62|0.00|0.04|00004408|7|8|00||01|7B63|7B63|1.100|81B6|6106a65d159a9ada
        // [106.97s] 264|40003358|7B63|00004408|1|-0.015|-0.015|-0.015|0.042|40003358|597ec20b7b5b1d90
        // [110.86s] 271|40003358|-0.6520|00|00|108.8703|91.9086|0.0000|ef791be9dba2abae
        world.Events.Add(110.86f, () => omega_40003358_1?.SetPosition(new Placement(new Vector3(8.870f, 0.000f, -8.091f), -0.652f)));
        // [110.95s] 22|40003358|歐米茄|7B63|更新|1005C8B8|OffTank|750003|0|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|75465|79717|10000|10000|||109.86|90.51|0.00|-0.53|44|44|0|10000|||108.87|91.91|0.00|-0.65|00004424|0|8|00||01|7B63|7B63|1.100|656F|0b9e5da5db90986e
        // [110.95s] 22|40003358|歐米茄|7B63|更新|1005F413|MainTank|750003|5190000|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|115023|115023|6600|10000|||111.25|89.19|0.00|-0.81|44|44|0|10000|||108.87|91.91|0.00|-0.65|00004424|1|8|00||01|7B63|7B63|1.100|656F|0c2d143468a11f39
        // [110.95s] 22|40003358|歐米茄|7B63|更新|10045D8E|RegenHealer|750703|0|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|50893|72988|8400|10000|||110.94|99.03|0.00|1.96|44|44|0|10000|||108.87|91.91|0.00|-0.65|00004424|2|8|00||01|7B63|7B63|1.100|656F|700ac5518a162ad8
        // [110.95s] 22|40003358|歐米茄|7B63|更新|100484C3|MeleeDpsA|750003|0|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|74788|79897|6000|10000|||96.30|90.35|-0.02|1.08|44|44|0|10000|||108.87|91.91|0.00|-0.65|00004424|3|8|00||01|7B63|7B63|1.100|656F|d68ec813e1ae2994
        // [110.95s] 22|40003358|歐米茄|7B63|更新|1004CB37|PhysRangedDps|750003|0|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|67027|79865|10000|10000|||95.44|101.65|0.00|2.62|44|44|0|10000|||108.87|91.91|0.00|-0.65|00004424|4|8|00||01|7B63|7B63|1.100|656F|00943aefb36e12b2
        // [110.95s] 22|40003358|歐米茄|7B63|更新|1006F2C9|MeleeDpsB|750003|0|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|59402|73182|1050|10000|||110.02|110.22|0.00|-1.19|44|44|0|10000|||108.87|91.91|0.00|-0.65|00004424|5|8|00||01|7B63|7B63|1.100|656F|72001f20f237c5ab
        // [110.95s] 22|40003358|歐米茄|7B63|更新|10059F54|ShieldHealer|750003|0|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|68684|73012|6700|10000|||87.11|92.58|0.00|1.09|44|44|0|10000|||108.87|91.91|0.00|-0.65|00004424|6|8|00||01|7B63|7B63|1.100|656F|db23f6b0684a89fe
        // [110.95s] 22|40003358|歐米茄|7B63|更新|1005909E|CasterDps|750003|0|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|114747|114747|5800|10000|||87.91|107.50|0.00|2.14|44|44|0|10000|||108.87|91.91|0.00|-0.65|00004424|7|8|00||01|7B63|7B63|1.100|656F|519be26727a77d18
        // [110.95s] 264|40003358|7B63|00004424|1|-0.015|-0.015|-0.015|-0.652|40003358|60d102e4fb3c55bb
        // [112.70s] 21|40003358|歐米茄|7B5A|嚴重錯誤：下溢|1005909E|CasterDps|1B|7B5A8000|0|0|0|0|0|0|0|0|0|0|0|0|0|0|114747|114747|6400|10000|||87.91|107.50|0.00|2.14|44|44|0|10000|||108.87|91.91|0.00|-0.65|00004432|0|1|00||01|7B5A|7B5A|1.100|656F|be6b71190e5f2842
        // [112.70s] 264|40003358|7B5A|00004432|0||||-0.652|1005909E|3eca2f09978a739b
        // [112.70s] 30|DC8|潛在錯誤：下溢|0.00|40003358|歐米茄|1005909E|CasterDps|00|114747|44|ff9335077447244e
        // [113.86s] 21|40003358|歐米茄|7B5B|嚴重錯誤：性能|1005F413|MainTank|1B|7B5B8000|0|0|0|0|0|0|0|0|0|0|0|0|0|0|94126|115023|6800|10000|||111.25|89.19|0.00|-0.81|44|44|0|10000|||108.87|91.91|0.00|-0.65|00004439|0|1|00||01|7B5B|7B5B|1.100|656F|197e951817cc2563
        // [113.86s] 264|40003358|7B5B|00004439|0||||-0.652|1005F413|1b3c623b2b1ad7b3
        // [116.50s] 271|40003358|-0.7855|00|00|109.8995|90.1005|0.0000|ab21938e9018a1cd
        world.Events.Add(116.50f, () => omega_40003358_1?.SetPosition(new Placement(new Vector3(9.900f, 0.000f, -9.900f), -0.785f)));
        // [116.59s] 20|40003358|歐米茄|7B5F|潛在錯誤：下溢|40003358|歐米茄|9.700|109.90|90.10|0.00|-0.79|9e499148b489eb01
        world.Events.Add(116.59f, () => omega_40003358_1?.Cast(ActionId.LatentDefectUnderflow, targetLocation: new Vector3(9.880f, -0.015f, -9.926f), castSeconds: 9.700f, targetId: omega_40003358_1?.GameObjectId));
        // [116.22s] 261|Change|40003358|CastBuffID|31583|CastDurationCurrent|0.0139|CastDurationMax|9.7000|CastTargetID|40003358|Heading|-0.7855|IsCasting1|1|IsCasting2|1|PosX|109.8995|PosY|90.1005|PosZ|0.0000|f1d4d870d26ab45d
        // [126.57s] 21|40003358|歐米茄|7B5F|潛在錯誤：下溢|100484C3|MeleeDpsA|3|0|E|DC80000|1B|7B5F8000|0|0|0|0|0|0|0|0|0|0|64840|79897|7000|10000|||111.38|94.19|0.00|-1.12|44|44|0|10000|||109.90|90.10|0.00|-0.79|000044A0|0|1|00||01|7B5F|7B5F|1.100|5FFF|2324eb0eb83526e1
        // [126.57s] 264|40003358|7B5F|000044A0|0||||-0.785|40003358|d0882878bbcc7cad
        // [126.26s] 261|Change|40003358|CastBuffID|0|CastDurationCurrent|0.0000|CastDurationMax|0.0000|CastTargetID|E0000000|IsCasting1|0|IsCasting2|0|c9515847b4b61463
        // [127.19s] 26|DC8|潛在錯誤：下溢|10.00|40003358|歐米茄|100484C3|MeleeDpsA|00|79897|44|9d7425fcf4a313ba
        // [129.83s] 271|40003358|0.0418|00|00|111.1852|105.8589|0.0000|98e2ebf0b8753ddc
        world.Events.Add(129.83f, () => omega_40003358_1?.SetPosition(new Placement(new Vector3(11.185f, 0.000f, 5.859f), 0.042f)));
        // [129.92s] 22|40003358|歐米茄|7B63|更新|1006F2C9|MeleeDpsB|750003|9510000|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|63713|73182|4000|10000|||111.13|105.25|-0.02|0.08|44|44|0|10000|||111.19|105.86|0.00|0.04|000044BA|0|8|00||01|7B63|7B63|1.100|81B4|46377be22bc1dd51
        // [129.92s] 22|40003358|歐米茄|7B63|更新|1005909E|CasterDps|750003|63B0000|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|114747|114747|5800|10000|||111.65|103.20|0.00|-1.89|44|44|0|10000|||111.19|105.86|0.00|0.04|000044BA|1|8|00||01|7B63|7B63|1.100|81B4|796c57113d3782c1
        // [129.92s] 22|40003358|歐米茄|7B63|更新|1004CB37|PhysRangedDps|750003|9DD0000|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|55576|79865|10000|10000|||112.66|109.62|0.00|0.40|44|44|0|10000|||111.19|105.86|0.00|0.04|000044BA|2|8|00||01|7B63|7B63|1.100|81B4|447d0c137f302e92
        // [129.92s] 22|40003358|歐米茄|7B63|更新|10059F54|ShieldHealer|750003|9CD0000|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|73012|73012|9850|10000|||114.67|99.72|0.00|-1.58|44|44|0|10000|||111.19|105.86|0.00|0.04|000044BA|3|8|00||01|7B63|7B63|1.100|81B4|acaaa697e2c09484
        // [129.92s] 22|40003358|歐米茄|7B63|更新|1005F413|MainTank|750003|4F00000|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|110008|115023|9700|10000|||110.79|96.76|0.00|-1.58|44|44|0|10000|||111.19|105.86|0.00|0.04|000044BA|4|8|00||01|7B63|7B63|1.100|81B4|6cfa6c5e08f07e5c
        // [129.92s] 22|40003358|歐米茄|7B63|更新|100484C3|MeleeDpsA|750003|AC50000|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|56409|79897|7200|10000|||105.13|96.56|-0.02|-1.19|44|44|0|10000|||111.19|105.86|0.00|0.04|000044BA|5|8|00||01|7B63|7B63|1.100|81B4|f55283b871c92df8
        // [129.92s] 22|40003358|歐米茄|7B63|更新|10045D8E|RegenHealer|750003|94E0000|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|47720|72988|2800|10000|||87.62|111.84|0.00|2.02|44|44|0|10000|||111.19|105.86|0.00|0.04|000044BA|6|8|00||01|7B63|7B63|1.100|81B4|a3ea90f0001e3406
        // [129.92s] 22|40003358|歐米茄|7B63|更新|1005C8B8|OffTank|750003|9300000|100F40E|DBC0000|100000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|40705|79717|10000|10000|||88.73|89.40|0.00|0.85|44|44|0|10000|||111.19|105.86|0.00|0.04|000044BA|7|8|00||01|7B63|7B63|1.100|81B4|295919b5c9709789
        // [129.92s] 264|40003358|7B63|000044BA|1|-0.015|-0.015|-0.015|0.042|40003358|bab258b7d4b00fc3
        // [133.72s] 21|40003358|歐米茄|7B5A|嚴重錯誤：下溢|100484C3|MeleeDpsA|1B|7B5A8000|0|0|0|0|0|0|0|0|0|0|0|0|0|0|46762|79897|7600|10000|||102.10|97.73|0.00|-0.76|44|44|0|10000|||111.19|105.86|0.00|0.04|000044D5|0|1|00||01|7B5A|7B5A|1.100|81B4|ecf128317842c530
        // [133.72s] 264|40003358|7B5A|000044D5|0||||0.042|100484C3|8a15678c4a4d3145
        // [133.72s] 30|DC8|潛在錯誤：下溢|0.00|40003358|歐米茄|100484C3|MeleeDpsA|00|79897|44|0c0130db3347775c
        // [135.02s] 21|40003358|歐米茄|7B5B|嚴重錯誤：性能|10045D8E|RegenHealer|1B|7B5B8000|0|0|0|0|0|0|0|0|0|0|0|0|0|0|34249|72988|0|10000|||88.89|111.21|0.00|1.65|44|44|0|10000|||111.19|105.86|0.00|0.04|000044E1|0|1|00||01|7B5B|7B5B|1.100|81B4|40a718c0e5743bfb
        // [135.02s] 264|40003358|7B5B|000044E1|0||||0.042|10045D8E|103090aba0556313
        // [136.90s] 21|40003358|歐米茄|7B5B|嚴重錯誤：性能|1005C8B8|OffTank|1B|7B5B8000|0|0|0|0|0|0|0|0|0|0|0|0|0|0|46602|79717|10000|10000|||87.91|92.61|0.00|1.06|44|44|0|10000|||111.19|105.86|0.00|0.04|000044ED|0|1|00||01|7B5B|7B5B|1.100|81B4|9360c17bf2e8e018
        // [136.90s] 264|40003358|7B5B|000044ED|0||||0.042|1005C8B8|9f7f5e9ef73bb481
        // [169.37s] 21|40003358|歐米茄|7B6D|探測式波動砲|1004CB37|PhysRangedDps|750003|E900400B|DC000014|B7D0000|1B|7B6D8000|0|0|0|0|0|0|0|0|0|0|79865|79865|10000|10000|||97.49|110.15|0.00|2.90|44|44|0|10000|||111.19|105.86|0.00|0.04|000045DF|0|1|00||01|7B6D|7B6D|1.100|81B4|4b49b89098fe0d12
        // [monitors are their own scenario] world.Events.Add(169.37f, () => omega_40003358_1?.Cast(ActionId.OversampledWaveCannonAoe, castSeconds: 0f, targetId: party.Get(state.At(3, 0))?.GameObjectId));
        // [169.37s] 264|40003358|7B6D|000045DF|0||||0.042|1004CB37|e86e8e90d23421fd
        // [169.37s] 26|9D7|死亡宣告|2.96|40003358|歐米茄|1004CB37|PhysRangedDps|00|79865|44|d2a1b3e9c5d7df4c
        // [monitors are their own scenario] world.Events.Add(169.37f, () => party.Get(state.At(3, 0))?.AddStatus(StatusId.Doom, 2.960f));
        // [170.00s] 30|9D7|死亡宣告|0.00|40003358|歐米茄|1004CB37|PhysRangedDps|00|79865|44|4116be4dc5b36afc
        // [monitors are their own scenario] world.Events.Add(170.00f, () => party.Get(state.At(3, 0))?.RemoveStatus(StatusId.Doom));
        // [172.01s] 25|1004CB37|PhysRangedDps|40003358|歐米茄|b04d6eae401f4149
    }

    private void Run_Omega_40003357_1()
    {
        SimEnemy? omega_40003357_1 = null;
        // [15.03s] 271|40003357|0.0000|00|00|100.0000|100.0000|0.0000|8151d1fe5aa52389
        world.Events.Add(15.03f, () => omega_40003357_1?.SetPosition(new Placement(new Vector3(0.000f, 0.000f, 0.000f), 0.000f)));
        // [14.71s] 03|40003357|歐米茄|00|1|0000|00||7636|9020|44|44|0|10000|||100.00|100.00|0.00|0.00|420e8fd2774cb4f4
        world.Events.Add(14.71f, () => omega_40003357_1 = world.SpawnEnemy(new EnemySpawnConfig(BNpcBaseId: BNpcBaseId.OmegaHelper, NameId: BNpcNameId.OmegaFinal, Level: 1, Targetable: false, EnemyList: EnemyListMode.Never, IsVisible: false, Placement: new Placement(new Vector3(0.000f, 0.000f, 0.000f), 0.000f))));
        // [15.12s] 20|40003357|歐米茄|7B4F|速射式波動砲|E0000000||4.700|100.00|100.00|0.00|0.00|fb79f165bdf3190d
        world.Events.Add(15.12f, () => omega_40003357_1?.Cast(ActionId.RapidFireWaveCannon, targetLocation: new Vector3(-0.008f, -0.015f, -0.008f), castSeconds: 4.700f, fireDelay: 0.26f));
        // [14.71s] 261|Change|40003357|CastBuffID|31567|CastDurationCurrent|0.0135|CastDurationMax|4.7000|CastGroundTargetX|99.9923|CastGroundTargetY|99.9923|IsCasting1|1|IsCasting2|1|90521860899fd4bb
        // [20.08s] 21|40003357|歐米茄|7B4F|速射式波動砲|E0000000||0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|||||||||||44|44|0|10000|||100.00|100.00|0.00|0.00|00004193|0|0|00||01|7B4F|7B4F|2.100|7FFF|9394af7d4555dcba
        // [20.08s] 264|40003357|7B4F|00004193|1|99.992|99.992|-0.015|0.000|E0000000|aeffbd90862ad085
        // [19.61s] 261|Change|40003357|CastBuffID|0|CastDurationCurrent|0.0000|CastDurationMax|0.0000|IsCasting1|0|IsCasting2|0|03f0f728feb5f3e6
        // [26.02s] 21|40003357|歐米茄|7B53|狙擊式波動砲|10045D8E|RegenHealer|750003|C3620000|DC0E|B7D0000|1B|7B538000|0|0|0|0|0|0|0|0|0|0|72988|72988|10000|10000|||116.98|96.32|0.00|1.97|44|44|0|10000|||100.00|100.00|0.00|0.00|000041A2|0|1|00||01|7B53|7B53|1.100|7FFF|8e037c7f69c7b19e
        // [26.02s] 264|40003357|7B53|000041A2|0||||0.000|10045D8E|01650a68e30fefb8
        // [26.02s] 26|B7D|魔法受傷加重|1.96|40003357|歐米茄|10045D8E|RegenHealer|00|72988|44|03f6c1d9879f0015
        // [27.99s] 30|B7D|魔法受傷加重|0.00|40003357|歐米茄|10045D8E|RegenHealer|00|72988|44|e86b8b8e138618e0
        // [53.31s] 271|40003357|1.5708|00|00|86.0000|100.0000|0.0000|8f918250f6f91484
        world.Events.Add(53.31f, () => omega_40003357_1?.SetPosition(new Placement(new Vector3(-14.000f, 0.000f, 0.000f), 1.571f)));
        // [53.40s] 20|40003357|歐米茄|7B5F|潛在錯誤：下溢|40003357|歐米茄|9.700|86.00|100.00|0.00|1.57|c476153d0b1285b5
        world.Events.Add(53.40f, () => omega_40003357_1?.Cast(ActionId.LatentDefectUnderflow, targetLocation: new Vector3(-14.015f, -0.015f, -0.008f), castSeconds: 9.700f, targetId: omega_40003357_1?.GameObjectId));
        // [53.03s] 261|Change|40003357|CastBuffID|31583|CastDurationCurrent|0.0379|CastDurationMax|9.7000|CastTargetID|40003357|IsCasting1|1|IsCasting2|1|11e37fe710f8853f
        // [63.38s] 21|40003357|歐米茄|7B5F|潛在錯誤：下溢|1005F413|MainTank|3|0|E|DC80000|1B|7B5F8000|0|0|0|0|0|0|0|0|0|0|115023|115023|8300|10000|||87.79|103.26|0.00|1.83|44|44|0|10000|||86.00|100.00|0.00|1.57|000042B8|0|1|00||01|7B5F|7B5F|1.100|BFFF|9ad9d4011d57aecc
        // [63.38s] 264|40003357|7B5F|000042B8|0||||1.571|40003357|fa1fef372165afc4
        // [62.94s] 261|Change|40003357|CastBuffID|0|CastDurationCurrent|0.0000|CastDurationMax|0.0000|CastTargetID|E0000000|IsCasting1|0|IsCasting2|0|4db9ac866937dfb2
        // [64.00s] 26|DC8|潛在錯誤：下溢|10.00|40003357|歐米茄|1005F413|MainTank|00|115023|44|8d99856317bff59d
        // [65.07s] 271|40003357|-2.3479|00|00|88.2408|103.6027|0.0000|ab7ab9b450545d54
        world.Events.Add(65.07f, () => omega_40003357_1?.SetPosition(new Placement(new Vector3(-11.759f, 0.000f, 3.603f), -2.348f)));
        // [65.16s] 22|40003357|歐米茄|7B63|更新|10045D8E|RegenHealer|750003|47520000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|60159|72988|8400|10000|||88.01|103.37|0.00|-2.39|44|44|0|10000|||88.24|103.60|0.00|-2.35|000042C3|0|8|00||01|7B63|7B63|1.100|2056|9d45b31330a46546
        // [65.16s] 22|40003357|歐米茄|7B63|更新|1005F413|MainTank|750003|25AD0000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|113701|115023|9300|10000|||87.79|103.26|0.00|1.83|44|44|0|10000|||88.24|103.60|0.00|-2.35|000042C3|1|8|00||01|7B63|7B63|1.100|2056|a164c5988606e647
        // [65.16s] 22|40003357|歐米茄|7B63|更新|1006F2C9|MeleeDpsB|750003|49C40000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|58315|73182|3950|10000|||96.33|111.50|0.00|2.83|44|44|0|10000|||88.24|103.60|0.00|-2.35|000042C3|2|8|00||01|7B63|7B63|1.100|2056|582bfbb4aa818577
        // [65.16s] 22|40003357|歐米茄|7B63|更新|1005C8B8|OffTank|750003|42F60000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|62844|79717|10000|10000|||95.37|110.48|-0.02|0.97|44|44|0|10000|||88.24|103.60|0.00|-2.35|000042C3|3|8|00||01|7B63|7B63|1.100|2056|e88015aebcb07430
        // [65.16s] 22|40003357|歐米茄|7B63|更新|1004CB37|PhysRangedDps|750003|49FA0000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|59279|79865|10000|10000|||95.37|88.68|0.00|0.85|44|44|0|10000|||88.24|103.60|0.00|-2.35|000042C3|4|8|00||01|7B63|7B63|1.100|2056|0ee185cd9fdaa0af
        // [65.16s] 22|40003357|歐米茄|7B63|更新|10059F54|ShieldHealer|750003|47EE0000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|58842|73012|9600|10000|||100.24|86.78|0.00|-0.47|44|44|0|10000|||88.24|103.60|0.00|-2.35|000042C3|5|8|00||01|7B63|7B63|1.100|2056|d7a0d2ab14c332ef
        // [65.16s] 22|40003357|歐米茄|7B63|更新|100484C3|MeleeDpsA|750003|4A810000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|47964|79897|3000|10000|||113.20|103.80|0.00|-1.89|44|44|0|10000|||88.24|103.60|0.00|-2.35|000042C3|6|8|00||01|7B63|7B63|1.100|2056|bf4cf7731bc40ade
        // [65.16s] 22|40003357|歐米茄|7B63|更新|1005909E|CasterDps|750003|24890000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|95133|114747|3200|10000|||114.07|100.20|0.00|-2.00|44|44|0|10000|||88.24|103.60|0.00|-2.35|000042C3|7|8|00||01|7B63|7B63|1.100|2056|0e37c8d7cc677a32
        // [65.16s] 264|40003357|7B63|000042C3|1|-0.015|-0.015|-0.015|-2.348|40003357|aae259d917fae783
        // [65.16s] 26|DBC|魔法受傷加重|0.96|40003357|歐米茄|10045D8E|RegenHealer|02|72988|44|06951f9d9272022e
        // [65.16s] 26|9E2|破滅之印：參|0.96|40003357|歐米茄|10045D8E|RegenHealer|02|72988|44|b5f0a45b21583419
        // [65.16s] 26|DBC|魔法受傷加重|0.96|40003357|歐米茄|1005F413|MainTank|02|115023|44|280db4af01a6dc72
        // [65.16s] 26|9E2|破滅之印：參|0.96|40003357|歐米茄|1005F413|MainTank|02|115023|44|469bcdd1d37c9431
        // [65.16s] 26|DBC|魔法受傷加重|0.96|40003357|歐米茄|1005909E|CasterDps|02|114747|44|6eb6c499941a3108
        // [65.16s] 26|9E2|破滅之印：參|0.96|40003357|歐米茄|1005909E|CasterDps|02|114747|44|ea8206c3a311e219
        // [65.16s] 26|DBC|魔法受傷加重|0.96|40003357|歐米茄|1004CB37|PhysRangedDps|02|79865|44|f4a902fce86705ab
        // [65.16s] 26|9E2|破滅之印：參|0.96|40003357|歐米茄|1004CB37|PhysRangedDps|02|79865|44|661e0cb7dea25cc5
        // [65.16s] 26|DBC|魔法受傷加重|0.96|40003357|歐米茄|10059F54|ShieldHealer|02|73012|44|2588ea822f3ea39a
        // [65.16s] 26|9E2|破滅之印：參|0.96|40003357|歐米茄|10059F54|ShieldHealer|02|73012|44|419b68a26c25a0b2
        // [65.16s] 26|DBC|魔法受傷加重|0.96|40003357|歐米茄|1005C8B8|OffTank|02|79717|44|92409b1d11804999
        // [65.16s] 26|9E2|破滅之印：參|0.96|40003357|歐米茄|1005C8B8|OffTank|02|79717|44|94ccfd5283bb6bd4
        // [65.16s] 26|DBC|魔法受傷加重|0.96|40003357|歐米茄|1006F2C9|MeleeDpsB|02|73182|44|614b53002b398484
        // [65.16s] 26|9E2|破滅之印：參|0.96|40003357|歐米茄|1006F2C9|MeleeDpsB|02|73182|44|99fbf27e19fe5728
        // [65.16s] 26|DBC|魔法受傷加重|0.96|40003357|歐米茄|100484C3|MeleeDpsA|02|79897|44|e02efeb2bc8b74ff
        // [65.16s] 26|9E2|破滅之印：參|0.96|40003357|歐米茄|100484C3|MeleeDpsA|02|79897|44|3a8da7df7fb9d1c1
        // [66.14s] 30|DBC|魔法受傷加重|0.00|40003357|歐米茄|1004CB37|PhysRangedDps|02|79865|44|d48f2543d19eb474
        // [66.14s] 30|9E2|破滅之印：參|0.00|40003357|歐米茄|1004CB37|PhysRangedDps|02|79865|44|98db0bfb2478b0cc
        // [66.14s] 30|DBC|魔法受傷加重|0.00|40003357|歐米茄|10045D8E|RegenHealer|02|72988|44|25c0c06e4c588230
        // [66.14s] 30|9E2|破滅之印：參|0.00|40003357|歐米茄|10045D8E|RegenHealer|02|72988|44|30388f9589cddfb7
        // [66.14s] 30|DBC|魔法受傷加重|0.00|40003357|歐米茄|1005F413|MainTank|02|115023|44|1a0f6ca514c7bc37
        // [66.14s] 30|9E2|破滅之印：參|0.00|40003357|歐米茄|1005F413|MainTank|02|115023|44|d087b63195f98817
        // [66.14s] 30|DBC|魔法受傷加重|0.00|40003357|歐米茄|1005909E|CasterDps|02|114747|44|47f425df68d6f7a3
        // [66.14s] 30|9E2|破滅之印：參|0.00|40003357|歐米茄|1005909E|CasterDps|02|114747|44|c14871818aa798be
        // [66.14s] 30|DBC|魔法受傷加重|0.00|40003357|歐米茄|10059F54|ShieldHealer|02|73012|44|ce96d22866d8c414
        // [66.14s] 30|9E2|破滅之印：參|0.00|40003357|歐米茄|10059F54|ShieldHealer|02|73012|44|9e2c91b23eec1b54
        // [66.14s] 30|DBC|魔法受傷加重|0.00|40003357|歐米茄|1005C8B8|OffTank|02|79717|44|5c4494a36506590d
        // [66.14s] 30|9E2|破滅之印：參|0.00|40003357|歐米茄|1005C8B8|OffTank|02|79717|44|04a3efcc870430c0
        // [66.14s] 30|DBC|魔法受傷加重|0.00|40003357|歐米茄|1006F2C9|MeleeDpsB|02|73182|44|1169483e2e841870
        // [66.14s] 30|9E2|破滅之印：參|0.00|40003357|歐米茄|1006F2C9|MeleeDpsB|02|73182|44|381e33c8ed6a0c81
        // [66.14s] 30|DBC|魔法受傷加重|0.00|40003357|歐米茄|100484C3|MeleeDpsA|02|79897|44|f889766e21cb6b6a
        // [66.14s] 30|9E2|破滅之印：參|0.00|40003357|歐米茄|100484C3|MeleeDpsA|02|79897|44|6565d7dc75d2e509
        // [68.29s] 271|40003357|-2.4484|00|00|109.2270|94.1599|0.0000|9f6c57eee30dd0d7
        world.Events.Add(68.29f, () => omega_40003357_1?.SetPosition(new Placement(new Vector3(9.227f, 0.000f, -5.840f), -2.448f)));
        // [68.38s] 22|40003357|歐米茄|7B63|更新|100484C3|MeleeDpsA|750003|44070000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|46395|79897|3200|10000|||110.83|95.32|0.00|-2.16|44|44|0|10000|||109.23|94.16|0.00|-2.45|000042DB|0|8|00||01|7B63|7B63|1.100|1C3E|631dc80e46a1d6c9
        // [68.38s] 22|40003357|歐米茄|7B63|更新|1004CB37|PhysRangedDps|750003|468B0000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|64778|79865|10000|10000|||107.28|87.12|0.00|0.39|44|44|0|10000|||109.23|94.16|0.00|-2.45|000042DB|1|8|00||01|7B63|7B63|1.100|1C3E|f7115389437e792a
        // [68.38s] 22|40003357|歐米茄|7B63|更新|1005909E|CasterDps|750003|14020000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|82071|114747|3400|10000|||113.94|100.11|0.00|-1.58|44|44|0|10000|||109.23|94.16|0.00|-2.45|000042DB|2|8|00||01|7B63|7B63|1.100|1C3E|fc2d210351f51620
        // [68.38s] 22|40003357|歐米茄|7B63|更新|10059F54|ShieldHealer|750003|3EAB0000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|55846|73012|10000|10000|||99.90|86.86|0.00|0.03|44|44|0|10000|||109.23|94.16|0.00|-2.45|000042DB|3|8|00||01|7B63|7B63|1.100|1C3E|b3e1869f1eab6f2d
        // [68.38s] 22|40003357|歐米茄|7B63|更新|1005C8B8|OffTank|750003|33F90000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|57428|79717|10000|10000|||104.60|112.23|0.00|1.73|44|44|0|10000|||109.23|94.16|0.00|-2.45|000042DB|4|8|00||01|7B63|7B63|1.100|1C3E|8b3c86e0fea486a0
        // [68.38s] 22|40003357|歐米茄|7B63|更新|10045D8E|RegenHealer|750003|39560000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|55384|72988|7600|10000|||89.55|95.34|0.00|1.15|44|44|0|10000|||109.23|94.16|0.00|-2.45|000042DB|5|8|00||01|7B63|7B63|1.100|1C3E|898024e6251afb6d
        // [68.38s] 22|40003357|歐米茄|7B63|更新|1006F2C9|MeleeDpsB|750003|3A750000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|45542|73182|3750|10000|||96.33|111.50|0.00|2.83|44|44|0|10000|||109.23|94.16|0.00|-2.45|000042DB|6|8|00||01|7B63|7B63|1.100|1C3E|15ffd469fe23c465
        // [68.38s] 22|40003357|歐米茄|7B63|更新|1005F413|MainTank|750003|128B0000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|113626|115023|9500|10000|||87.79|103.26|0.00|1.83|44|44|0|10000|||109.23|94.16|0.00|-2.45|000042DB|7|8|00||01|7B63|7B63|1.100|1C3E|1cdb28fb3cf5f284
        // [68.38s] 264|40003357|7B63|000042DB|1|-0.015|-0.015|-0.015|-2.448|40003357|a51775b4f4b9296e
        // [68.38s] 26|DBC|魔法受傷加重|0.96|40003357|歐米茄|10045D8E|RegenHealer|02|72988|44|d1e0938f93699569
        // [68.38s] 26|9E2|破滅之印：參|0.96|40003357|歐米茄|10045D8E|RegenHealer|02|72988|44|ba89ca6da471ec5f
        // [68.38s] 26|DBC|魔法受傷加重|0.96|40003357|歐米茄|1005F413|MainTank|02|115023|44|9bbabda19b7af769
        // [68.38s] 26|9E2|破滅之印：參|0.96|40003357|歐米茄|1005F413|MainTank|02|115023|44|05702bb86d7c14d9
        // [68.38s] 26|DBC|魔法受傷加重|0.96|40003357|歐米茄|1005909E|CasterDps|02|114747|44|9572d0e1e45d5f9e
        // [68.38s] 26|9E2|破滅之印：參|0.96|40003357|歐米茄|1005909E|CasterDps|02|114747|44|db4e31afd0fc24f5
        // [68.38s] 26|DBC|魔法受傷加重|0.96|40003357|歐米茄|1004CB37|PhysRangedDps|02|79865|44|0c01dd66c09f8cf9
        // [68.38s] 26|9E2|破滅之印：參|0.96|40003357|歐米茄|1004CB37|PhysRangedDps|02|79865|44|4a96409718dfee68
        // [68.38s] 26|DBC|魔法受傷加重|0.96|40003357|歐米茄|10059F54|ShieldHealer|02|73012|44|f8420a05949b9309
        // [68.38s] 26|9E2|破滅之印：參|0.96|40003357|歐米茄|10059F54|ShieldHealer|02|73012|44|6147e4a6629e235c
        // [68.38s] 26|DBC|魔法受傷加重|0.96|40003357|歐米茄|1005C8B8|OffTank|02|79717|44|cba53dd7d895d73d
        // [68.38s] 26|9E2|破滅之印：參|0.96|40003357|歐米茄|1005C8B8|OffTank|02|79717|44|e7b2e4a43a60d384
        // [68.38s] 26|DBC|魔法受傷加重|0.96|40003357|歐米茄|1006F2C9|MeleeDpsB|02|73182|44|704fc7f4a5990564
        // [68.38s] 26|9E2|破滅之印：參|0.96|40003357|歐米茄|1006F2C9|MeleeDpsB|02|73182|44|385d01264425c9c3
        // [68.38s] 26|DBC|魔法受傷加重|0.96|40003357|歐米茄|100484C3|MeleeDpsA|02|79897|44|baea29a3af41f2be
        // [68.38s] 26|9E2|破滅之印：參|0.96|40003357|歐米茄|100484C3|MeleeDpsA|02|79897|44|e43388c652074f4c
        // [69.37s] 30|DBC|魔法受傷加重|0.00|40003357|歐米茄|10045D8E|RegenHealer|02|72988|44|45144d6e13003649
        // [69.37s] 30|9E2|破滅之印：參|0.00|40003357|歐米茄|10045D8E|RegenHealer|02|72988|44|7dd67ee54b42b725
        // [69.37s] 30|DBC|魔法受傷加重|0.00|40003357|歐米茄|1005F413|MainTank|02|115023|44|572d09b1e4f107a6
        // [69.37s] 30|DC8|潛在錯誤：下溢|0.00|40003357|歐米茄|1005F413|MainTank|00|115023|44|0cde260d9259f890
        // [69.37s] 30|9E2|破滅之印：參|0.00|40003357|歐米茄|1005F413|MainTank|02|115023|44|70dbcd46010dc14a
        // [69.37s] 30|DBC|魔法受傷加重|0.00|40003357|歐米茄|1005909E|CasterDps|02|114747|44|7e0bbc1fa92eea21
        // [69.37s] 30|9E2|破滅之印：參|0.00|40003357|歐米茄|1005909E|CasterDps|02|114747|44|9e61e9cefa0691ae
        // [69.37s] 30|DBC|魔法受傷加重|0.00|40003357|歐米茄|1004CB37|PhysRangedDps|02|79865|44|32b7b8e2cdf21837
        // [69.37s] 30|9E2|破滅之印：參|0.00|40003357|歐米茄|1004CB37|PhysRangedDps|02|79865|44|5b5ff078cfe82183
        // [69.37s] 30|DBC|魔法受傷加重|0.00|40003357|歐米茄|10059F54|ShieldHealer|02|73012|44|0d3d206e12145abb
        // [69.37s] 30|9E2|破滅之印：參|0.00|40003357|歐米茄|10059F54|ShieldHealer|02|73012|44|ce7932ca6f281391
        // [69.37s] 30|DBC|魔法受傷加重|0.00|40003357|歐米茄|1005C8B8|OffTank|02|79717|44|005196ab6288ee47
        // [69.37s] 30|9E2|破滅之印：參|0.00|40003357|歐米茄|1005C8B8|OffTank|02|79717|44|5a298ebf97a9bfdd
        // [69.37s] 30|DBC|魔法受傷加重|0.00|40003357|歐米茄|1006F2C9|MeleeDpsB|02|73182|44|c066e74c87bc3f0c
        // [69.37s] 30|9E2|破滅之印：參|0.00|40003357|歐米茄|1006F2C9|MeleeDpsB|02|73182|44|e89df4946aad60ee
        // [69.37s] 30|DBC|魔法受傷加重|0.00|40003357|歐米茄|100484C3|MeleeDpsA|02|79897|44|c2b5691bf8a992c2
        // [69.37s] 30|9E2|破滅之印：參|0.00|40003357|歐米茄|100484C3|MeleeDpsA|02|79897|44|326fdd6314d620a7
        // [74.37s] 271|40003357|3.1415|00|00|100.0000|114.0000|0.0000|e5c35df07b4ff8d0
        world.Events.Add(74.37f, () => omega_40003357_1?.SetPosition(new Placement(new Vector3(0.000f, 0.000f, 14.000f), 3.142f)));
        // [74.46s] 20|40003357|歐米茄|7B5F|潛在錯誤：下溢|40003357|歐米茄|9.700|100.00|114.00|0.00|3.14|027af83675f066ee
        world.Events.Add(74.46f, () => omega_40003357_1?.Cast(ActionId.LatentDefectUnderflow, targetLocation: new Vector3(-0.008f, -0.015f, 13.970f), castSeconds: 9.700f, targetId: omega_40003357_1?.GameObjectId));
        // [74.11s] 261|Change|40003357|CastBuffID|31583|CastDurationCurrent|0.0120|CastDurationMax|9.7000|CastTargetID|40003357|IsCasting1|1|IsCasting2|1|e4514fe846fd0725
        // [84.43s] 21|40003357|歐米茄|7B5F|潛在錯誤：下溢|10045D8E|RegenHealer|3|0|E|DC80000|1B|7B5F8000|0|0|0|0|0|0|0|0|0|0|72988|72988|1200|10000|||104.12|110.99|0.00|-2.78|44|44|0|10000|||100.00|114.00|0.00|3.14|0000435A|0|1|00||01|7B5F|7B5F|1.100|FFFE|66032e0d52a864f3
        // [84.43s] 264|40003357|7B5F|0000435A|0||||3.141|40003357|cbc02898e249a92b
        // [84.05s] 261|Change|40003357|CastBuffID|0|CastDurationCurrent|0.0000|CastDurationMax|0.0000|CastTargetID|E0000000|IsCasting1|0|IsCasting2|0|31cb261ee0635763
        // [85.06s] 26|DC8|潛在錯誤：下溢|10.00|40003357|歐米茄|10045D8E|RegenHealer|00|72988|44|1b617cf69df79fd3
        // [85.64s] 271|40003357|2.2892|00|00|111.9032|102.6826|0.0000|702df1b74bd91efc
        world.Events.Add(85.64f, () => omega_40003357_1?.SetPosition(new Placement(new Vector3(11.903f, 0.000f, 2.683f), 2.289f)));
        // [85.73s] 22|40003357|歐米茄|7B63|更新|10059F54|ShieldHealer|750003|48750000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|46704|73012|8700|10000|||111.38|103.09|0.00|2.34|44|44|0|10000|||111.90|102.68|0.00|2.29|00004366|0|8|00||01|7B63|7B63|1.100|DD44|642785eece55a9d0
        // [85.73s] 22|40003357|歐米茄|7B63|更新|1005C8B8|OffTank|750003|43920000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|40094|79717|10000|10000|||111.53|103.29|0.00|-1.85|44|44|0|10000|||111.90|102.68|0.00|2.29|00004366|1|8|00||01|7B63|7B63|1.100|DD44|863e3835ccc3cedf
        // [85.73s] 22|40003357|歐米茄|7B63|更新|1005909E|CasterDps|750003|21BB0000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|103191|114747|5800|10000|||105.21|109.87|0.00|-0.30|44|44|0|10000|||111.90|102.68|0.00|2.29|00004366|2|8|00||01|7B63|7B63|1.100|DD44|17ffdda964b300b1
        // [85.73s] 22|40003357|歐米茄|7B63|更新|10045D8E|RegenHealer|750003|44BF0000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|35778|72988|1200|10000|||104.12|110.99|0.00|-2.78|44|44|0|10000|||111.90|102.68|0.00|2.29|00004366|3|8|00||01|7B63|7B63|1.100|DD44|b333864075569d69
        // [85.73s] 22|40003357|歐米茄|7B63|更新|1005F413|MainTank|750003|27680000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|98265|115023|10000|10000|||105.46|89.56|0.00|-1.93|44|44|0|10000|||111.90|102.68|0.00|2.29|00004366|4|8|00||01|7B63|7B63|1.100|DD44|9a6b66773f7b047a
        // [85.73s] 22|40003357|歐米茄|7B63|更新|100484C3|MeleeDpsA|750003|4BBA0000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|40686|79897|4400|10000|||99.93|84.18|0.00|0.00|44|44|0|10000|||111.90|102.68|0.00|2.29|00004366|5|8|00||01|7B63|7B63|1.100|DD44|337fd3156e206b11
        // [85.73s] 22|40003357|歐米茄|7B63|更新|1006F2C9|MeleeDpsB|750003|49120000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|35689|73182|3250|10000|||87.56|106.88|0.00|3.02|44|44|0|10000|||111.90|102.68|0.00|2.29|00004366|6|8|00||01|7B63|7B63|1.100|DD44|18a1685037f44443
        // [85.73s] 22|40003357|歐米茄|7B63|更新|1004CB37|PhysRangedDps|750003|4B5F0000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|38064|79865|10000|10000|||85.90|100.04|0.00|1.54|44|44|0|10000|||111.90|102.68|0.00|2.29|00004366|7|8|00||01|7B63|7B63|1.100|DD44|a572775f8e81bb24
        // [85.73s] 264|40003357|7B63|00004366|1|-0.015|-0.015|-0.015|2.289|40003357|e579999d2a17b23e
        // [85.73s] 26|DBC|魔法受傷加重|0.96|40003357|歐米茄|10045D8E|RegenHealer|02|72988|44|ac46ba4e2d83e346
        // [85.73s] 26|9E2|破滅之印：參|0.96|40003357|歐米茄|10045D8E|RegenHealer|02|72988|44|bf0358305ba6d9bc
        // [85.73s] 26|DBC|魔法受傷加重|0.96|40003357|歐米茄|1005F413|MainTank|02|115023|44|1eb9471822f908db
        // [85.73s] 26|9E2|破滅之印：參|0.96|40003357|歐米茄|1005F413|MainTank|02|115023|44|f520a6cbbb0f6bd3
        // [85.73s] 26|DBC|魔法受傷加重|0.96|40003357|歐米茄|1005909E|CasterDps|02|114747|44|7776514b161cbd3f
        // [85.73s] 26|9E2|破滅之印：參|0.96|40003357|歐米茄|1005909E|CasterDps|02|114747|44|46e7ba12147022a4
        // [85.73s] 26|DBC|魔法受傷加重|0.96|40003357|歐米茄|1004CB37|PhysRangedDps|02|79865|44|1c66ea24fabfd39c
        // [85.73s] 26|9E2|破滅之印：參|0.96|40003357|歐米茄|1004CB37|PhysRangedDps|02|79865|44|86dac54a5106ee00
        // [85.73s] 26|DBC|魔法受傷加重|0.96|40003357|歐米茄|10059F54|ShieldHealer|02|73012|44|5fc95619e8b9c9e4
        // [85.73s] 26|9E2|破滅之印：參|0.96|40003357|歐米茄|10059F54|ShieldHealer|02|73012|44|643d5d2300334ea3
        // [85.73s] 26|DBC|魔法受傷加重|0.96|40003357|歐米茄|1005C8B8|OffTank|02|79717|44|74a954a27e6c0eba
        // [85.73s] 26|9E2|破滅之印：參|0.96|40003357|歐米茄|1005C8B8|OffTank|02|79717|44|d74ba64481d161a7
        // [85.73s] 26|DBC|魔法受傷加重|0.96|40003357|歐米茄|1006F2C9|MeleeDpsB|02|73182|44|5acb6f88c26b0dc4
        // [85.73s] 26|9E2|破滅之印：參|0.96|40003357|歐米茄|1006F2C9|MeleeDpsB|02|73182|44|4c89af4e0e9bbca1
        // [85.73s] 26|DBC|魔法受傷加重|0.96|40003357|歐米茄|100484C3|MeleeDpsA|02|79897|44|8351bbc8390fc76e
        // [85.73s] 26|9E2|破滅之印：參|0.96|40003357|歐米茄|100484C3|MeleeDpsA|02|79897|44|7e506cab544892f1
        // [86.71s] 30|DBC|魔法受傷加重|0.00|40003357|歐米茄|10045D8E|RegenHealer|02|72988|44|5ee57bae48227608
        // [86.71s] 30|9E2|破滅之印：參|0.00|40003357|歐米茄|10045D8E|RegenHealer|02|72988|44|f597b6e72afbd5d1
        // [86.71s] 30|DBC|魔法受傷加重|0.00|40003357|歐米茄|1005F413|MainTank|02|115023|44|31ebe37516150bd4
        // [86.71s] 30|9E2|破滅之印：參|0.00|40003357|歐米茄|1005F413|MainTank|02|115023|44|06f17f4899e99fe8
        // [86.71s] 30|DBC|魔法受傷加重|0.00|40003357|歐米茄|1005909E|CasterDps|02|114747|44|bbc650ed4a6c961d
        // [86.71s] 30|9E2|破滅之印：參|0.00|40003357|歐米茄|1005909E|CasterDps|02|114747|44|adbec4abf7716ec6
        // [86.71s] 30|DBC|魔法受傷加重|0.00|40003357|歐米茄|1004CB37|PhysRangedDps|02|79865|44|6370ed0433a739cc
        // [86.71s] 30|9E2|破滅之印：參|0.00|40003357|歐米茄|1004CB37|PhysRangedDps|02|79865|44|8caa5b1a772e4ace
        // [86.71s] 30|DBC|魔法受傷加重|0.00|40003357|歐米茄|10059F54|ShieldHealer|02|73012|44|cfa032f93b559cb5
        // [86.71s] 30|9E2|破滅之印：參|0.00|40003357|歐米茄|10059F54|ShieldHealer|02|73012|44|b6fd7a6c78b30813
        // [86.71s] 30|DBC|魔法受傷加重|0.00|40003357|歐米茄|1005C8B8|OffTank|02|79717|44|8d79aa666ab7bc92
        // [86.71s] 30|9E2|破滅之印：參|0.00|40003357|歐米茄|1005C8B8|OffTank|02|79717|44|900def6e30b62855
        // [86.71s] 30|DBC|魔法受傷加重|0.00|40003357|歐米茄|1006F2C9|MeleeDpsB|02|73182|44|af1c73c42ee9197f
        // [86.71s] 30|9E2|破滅之印：參|0.00|40003357|歐米茄|1006F2C9|MeleeDpsB|02|73182|44|eb9daf53c6c86b64
        // [86.71s] 30|DBC|魔法受傷加重|0.00|40003357|歐米茄|100484C3|MeleeDpsA|02|79897|44|db95545e53068213
        // [86.71s] 30|9E2|破滅之印：參|0.00|40003357|歐米茄|100484C3|MeleeDpsA|02|79897|44|903f52bf527ffc64
        // [88.86s] 271|40003357|-0.6681|00|00|96.2132|87.5943|0.0000|7a73a1f1a931cf4c
        world.Events.Add(88.86f, () => omega_40003357_1?.SetPosition(new Placement(new Vector3(-3.787f, 0.000f, -12.406f), -0.668f)));
        // [88.95s] 22|40003357|歐米茄|7B63|更新|1005F413|MainTank|EC750005|1F4E0000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|115023|115023|9000|10000|||96.50|87.22|0.00|-0.65|44|44|0|10000|||96.21|87.59|0.00|-0.67|00004381|0|8|00||01|7B63|7B63|1.100|64C7|edb9918adeca7b59
        // [88.95s] 22|40003357|歐米茄|7B63|更新|100484C3|MeleeDpsA|750003|4CEC0000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|31347|79897|4600|10000|||99.93|84.18|0.00|0.00|44|44|0|10000|||96.21|87.59|0.00|-0.67|00004381|1|8|00||01|7B63|7B63|1.100|64C7|f39556fa89304a5d
        // [88.95s] 22|40003357|歐米茄|7B63|更新|1006F2C9|MeleeDpsB|750003|43680000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|48020|73182|3450|10000|||91.48|94.82|0.00|2.33|44|44|0|10000|||96.21|87.59|0.00|-0.67|00004381|2|8|00||01|7B63|7B63|1.100|64C7|f2315db16e980921
        // [88.95s] 22|40003357|歐米茄|7B63|更新|1004CB37|PhysRangedDps|750003|4DA00000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|67745|79865|10000|10000|||86.20|100.05|0.00|1.58|44|44|0|10000|||96.21|87.59|0.00|-0.67|00004381|3|8|00||01|7B63|7B63|1.100|64C7|07eee0ac494431a5
        // [88.95s] 22|40003357|歐米茄|7B63|更新|10059F54|ShieldHealer|750003|467A0000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|37081|73012|8900|10000|||114.03|94.10|0.00|-1.38|44|44|0|10000|||96.21|87.59|0.00|-0.67|00004381|4|8|00||01|7B63|7B63|1.100|64C7|4173f15df355e09a
        // [88.95s] 22|40003357|歐米茄|7B63|更新|10045D8E|RegenHealer|750003|46B00000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|64904|72988|0|10000|||104.12|110.99|0.00|-2.78|44|44|0|10000|||96.21|87.59|0.00|-0.67|00004381|5|8|00||01|7B63|7B63|1.100|64C7|f458e237ceb2d85f
        // [88.95s] 22|40003357|歐米茄|7B63|更新|1005C8B8|OffTank|750003|463E0000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|69081|79717|10000|10000|||113.48|105.55|0.00|-1.96|44|44|0|10000|||96.21|87.59|0.00|-0.67|00004381|6|8|00||01|7B63|7B63|1.100|64C7|d047b0b75357c37c
        // [88.95s] 22|40003357|歐米茄|7B63|更新|1005909E|CasterDps|750003|20C30000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|98891|114747|6600|10000|||97.76|114.79|0.00|2.99|44|44|0|10000|||96.21|87.59|0.00|-0.67|00004381|7|8|00||01|7B63|7B63|1.100|64C7|cd038e9c248745f9
        // [88.95s] 264|40003357|7B63|00004381|1|-0.015|-0.015|-0.015|-0.668|40003357|5795252b4872fcc0
        // [88.95s] 26|DBC|魔法受傷加重|0.96|40003357|歐米茄|10045D8E|RegenHealer|02|72988|44|dbfdb4bcabce7cf1
        // [88.95s] 26|9E2|破滅之印：參|0.96|40003357|歐米茄|10045D8E|RegenHealer|02|72988|44|1075543e6b9a1d81
        // [88.95s] 26|DBC|魔法受傷加重|0.96|40003357|歐米茄|1005F413|MainTank|02|115023|44|a9926820f2adc8bb
        // [88.95s] 26|9E2|破滅之印：參|0.96|40003357|歐米茄|1005F413|MainTank|02|115023|44|163eb63c1226a4a4
        // [88.95s] 26|DBC|魔法受傷加重|0.96|40003357|歐米茄|1005909E|CasterDps|02|114747|44|9d3b6c2a6b27e0b1
        // [88.95s] 26|9E2|破滅之印：參|0.96|40003357|歐米茄|1005909E|CasterDps|02|114747|44|3c69cc1a1cf5ab46
        // [88.95s] 26|DBC|魔法受傷加重|0.96|40003357|歐米茄|1004CB37|PhysRangedDps|02|79865|44|b1b57902f2a2cc0e
        // [88.95s] 26|9E2|破滅之印：參|0.96|40003357|歐米茄|1004CB37|PhysRangedDps|02|79865|44|7eced5c81917b92d
        // [88.95s] 26|DBC|魔法受傷加重|0.96|40003357|歐米茄|10059F54|ShieldHealer|02|73012|44|a7114b2bc0565fa0
        // [88.95s] 26|9E2|破滅之印：參|0.96|40003357|歐米茄|10059F54|ShieldHealer|02|73012|44|0b32767016b0e668
        // [88.95s] 26|DBC|魔法受傷加重|0.96|40003357|歐米茄|1005C8B8|OffTank|02|79717|44|2027ad5abf20c23e
        // [88.95s] 26|9E2|破滅之印：參|0.96|40003357|歐米茄|1005C8B8|OffTank|02|79717|44|f3b9108ddae6e60f
        // [88.95s] 26|DBC|魔法受傷加重|0.96|40003357|歐米茄|1006F2C9|MeleeDpsB|02|73182|44|7c84ba6526b32cd6
        // [88.95s] 26|9E2|破滅之印：參|0.96|40003357|歐米茄|1006F2C9|MeleeDpsB|02|73182|44|22ef470b3e3637f2
        // [88.95s] 26|DBC|魔法受傷加重|0.96|40003357|歐米茄|100484C3|MeleeDpsA|02|79897|44|0109fa5e5a881565
        // [88.95s] 26|9E2|破滅之印：參|0.96|40003357|歐米茄|100484C3|MeleeDpsA|02|79897|44|afb0b8ef551fd005
        // [89.93s] 30|DBC|魔法受傷加重|0.00|40003357|歐米茄|10045D8E|RegenHealer|02|72988|44|c061c5d01c3d1532
        // [89.93s] 30|9E2|破滅之印：參|0.00|40003357|歐米茄|10045D8E|RegenHealer|02|72988|44|41d62fb9ef4888e9
        // [89.93s] 30|DBC|魔法受傷加重|0.00|40003357|歐米茄|1005F413|MainTank|02|115023|44|1560f767bada8228
        // [89.93s] 30|9E2|破滅之印：參|0.00|40003357|歐米茄|1005F413|MainTank|02|115023|44|25bd8ac2e1261e73
        // [89.93s] 30|DBC|魔法受傷加重|0.00|40003357|歐米茄|1005909E|CasterDps|02|114747|44|6b038847f5b019b2
        // [89.93s] 30|9E2|破滅之印：參|0.00|40003357|歐米茄|1005909E|CasterDps|02|114747|44|e51f4dcdae94c08c
        // [89.93s] 30|DBC|魔法受傷加重|0.00|40003357|歐米茄|1004CB37|PhysRangedDps|02|79865|44|5fa9268577b85df3
        // [89.93s] 30|9E2|破滅之印：參|0.00|40003357|歐米茄|1004CB37|PhysRangedDps|02|79865|44|6ab85ed61ffa0c7d
        // [89.93s] 30|DBC|魔法受傷加重|0.00|40003357|歐米茄|10059F54|ShieldHealer|02|73012|44|7a7e7fd5b1ac5202
        // [89.93s] 30|9E2|破滅之印：參|0.00|40003357|歐米茄|10059F54|ShieldHealer|02|73012|44|0d81411e34e8cb28
        // [89.93s] 30|DBC|魔法受傷加重|0.00|40003357|歐米茄|1005C8B8|OffTank|02|79717|44|6e33f651451585db
        // [89.93s] 30|9E2|破滅之印：參|0.00|40003357|歐米茄|1005C8B8|OffTank|02|79717|44|fd4f8e3ba45c02b5
        // [89.93s] 30|DBC|魔法受傷加重|0.00|40003357|歐米茄|1006F2C9|MeleeDpsB|02|73182|44|df093e4195557d56
        // [89.93s] 30|9E2|破滅之印：參|0.00|40003357|歐米茄|1006F2C9|MeleeDpsB|02|73182|44|5a4aa05c91184398
        // [89.93s] 30|DBC|魔法受傷加重|0.00|40003357|歐米茄|100484C3|MeleeDpsA|02|79897|44|e65206960047b533
        // [89.93s] 30|9E2|破滅之印：參|0.00|40003357|歐米茄|100484C3|MeleeDpsA|02|79897|44|fa71e0c86759b693
        // [92.12s] 21|40003357|歐米茄|7B5A|嚴重錯誤：下溢|1005C8B8|OffTank|1B|7B5A8000|0|0|0|0|0|0|0|0|0|0|0|0|0|0|63125|79717|10000|10000|||113.15|105.67|0.00|-1.98|44|44|0|10000|||96.21|87.59|0.00|-0.67|0000439A|0|1|00||01|7B5A|7B5A|1.100|64C7|7a8a3907a37cbb11
        // [92.12s] 264|40003357|7B5A|0000439A|0||||-0.668|1005C8B8|d93615b63824ef85
        // [92.12s] 30|DC8|潛在錯誤：下溢|0.00|40003357|歐米茄|10045D8E|RegenHealer|00|72988|44|db7a99906bcbb0d0
        // [95.43s] 271|40003357|0.7854|00|00|90.1005|90.1005|0.0000|6ab8ebe63b6649d9
        world.Events.Add(95.43f, () => omega_40003357_1?.SetPosition(new Placement(new Vector3(-9.900f, 0.000f, -9.900f), 0.785f)));
        // [95.52s] 20|40003357|歐米茄|7B5F|潛在錯誤：下溢|40003357|歐米茄|9.700|90.10|90.10|0.00|0.79|65ed60afee1d7fc5
        world.Events.Add(95.52f, () => omega_40003357_1?.Cast(ActionId.LatentDefectUnderflow, targetLocation: new Vector3(-9.926f, -0.015f, -9.926f), castSeconds: 9.700f, targetId: omega_40003357_1?.GameObjectId));
        // [95.09s] 261|Change|40003357|CastBuffID|31583|CastDurationCurrent|0.0137|CastDurationMax|9.7000|CastTargetID|40003357|IsCasting1|1|IsCasting2|1|4827076de4e5232c
        // [105.50s] 21|40003357|歐米茄|7B5F|潛在錯誤：下溢|10059F54|ShieldHealer|3|0|E|DC80000|1B|7B5F8000|0|0|0|0|0|0|0|0|0|0|73012|73012|6700|10000|||89.86|93.62|0.00|0.21|44|44|0|10000|||90.10|90.10|0.00|0.79|000043FE|0|1|00||01|7B5F|7B5F|1.100|9FFF|d9792e2d4dce3f87
        // [105.50s] 264|40003357|7B5F|000043FE|0||||0.785|40003357|43bbac75b85ca88e
        // [105.07s] 261|Change|40003357|CastBuffID|0|CastDurationCurrent|0.0000|CastDurationMax|0.0000|CastTargetID|E0000000|IsCasting1|0|IsCasting2|0|784bd31e2e550322
        // [106.12s] 26|DC8|潛在錯誤：下溢|10.00|40003357|歐米茄|10059F54|ShieldHealer|00|73012|44|f292d538e98d54fe
        // [106.88s] 271|40003357|1.1274|00|00|89.9888|93.8118|0.0000|290c0e61dea076ce
        world.Events.Add(106.88f, () => omega_40003357_1?.SetPosition(new Placement(new Vector3(-10.011f, 0.000f, -6.188f), 1.127f)));
        // [106.97s] 22|40003357|歐米茄|7B63|更新|100484C3|MeleeDpsA|750003|40D30000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|58354|79897|5800|10000|||89.69|94.52|0.00|1.04|44|44|0|10000|||89.99|93.81|0.00|1.13|00004409|0|8|00||01|7B63|7B63|1.100|ADEF|096dd81e9cd45bd9
        // [106.97s] 22|40003357|歐米茄|7B63|更新|10059F54|ShieldHealer|750003|396B0000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|57813|73012|6300|10000|||89.86|94.10|0.00|1.04|44|44|0|10000|||89.99|93.81|0.00|1.13|00004409|1|8|00||01|7B63|7B63|1.100|ADEF|a6c5e4fd00e044c3
        // [106.97s] 22|40003357|歐米茄|7B63|更新|1004CB37|PhysRangedDps|750003|41A50000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|57722|79865|10000|10000|||87.89|103.20|0.00|1.86|44|44|0|10000|||89.99|93.81|0.00|1.13|00004409|2|8|00||01|7B63|7B63|1.100|ADEF|4094ded56a737af8
        // [106.97s] 22|40003357|歐米茄|7B63|更新|1005909E|CasterDps|750003|0|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|114747|114747|5400|10000|||87.94|104.42|0.00|2.96|44|44|0|10000|||89.99|93.81|0.00|1.13|00004409|3|8|00||01|7B63|7B63|1.100|ADEF|a5e46011730d20fa
        // [106.97s] 22|40003357|歐米茄|7B63|更新|1005C8B8|OffTank|750003|39820000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|61420|79717|10000|10000|||102.02|83.89|0.00|0.10|44|44|0|10000|||89.99|93.81|0.00|1.13|00004409|4|8|00||01|7B63|7B63|1.100|ADEF|09cc6c6cd847fb9d
        // [106.97s] 22|40003357|歐米茄|7B63|更新|1005F413|MainTank|750003|222C0000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|115023|115023|7400|10000|||113.69|87.11|0.00|-0.82|44|44|0|10000|||89.99|93.81|0.00|1.13|00004409|5|8|00||01|7B63|7B63|1.100|ADEF|d3eb1c409802bf99
        // [106.97s] 22|40003357|歐米茄|7B63|更新|1006F2C9|MeleeDpsB|750003|3D830000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|58150|73182|1450|10000|||110.15|110.12|0.00|-0.29|44|44|0|10000|||89.99|93.81|0.00|1.13|00004409|6|8|00||01|7B63|7B63|1.100|ADEF|489eb25688195108
        // [106.97s] 22|40003357|歐米茄|7B63|更新|10045D8E|RegenHealer|750003|3BB80000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|51605|72988|8400|10000|||107.85|113.91|0.00|2.54|44|44|0|10000|||89.99|93.81|0.00|1.13|00004409|7|8|00||01|7B63|7B63|1.100|ADEF|a2ddda3c8ac98c1b
        // [106.97s] 264|40003357|7B63|00004409|1|-0.015|-0.015|-0.015|1.127|40003357|8cf3b65fd3d25548
        // [106.97s] 26|DBC|魔法受傷加重|0.96|40003357|歐米茄|10045D8E|RegenHealer|02|72988|44|a74972e8ad87dc18
        // [106.97s] 26|9E2|破滅之印：參|0.96|40003357|歐米茄|10045D8E|RegenHealer|02|72988|44|68f397e4eaf99ee9
        // [106.97s] 26|DBC|魔法受傷加重|0.96|40003357|歐米茄|1005F413|MainTank|02|115023|44|dff6cbbdb5170f3f
        // [106.97s] 26|9E2|破滅之印：參|0.96|40003357|歐米茄|1005F413|MainTank|02|115023|44|12cc13fc6b2447e1
        // [106.97s] 26|DBC|魔法受傷加重|0.96|40003357|歐米茄|1005909E|CasterDps|02|114747|44|ae0e590fee844f4d
        // [106.97s] 26|9E2|破滅之印：參|0.96|40003357|歐米茄|1005909E|CasterDps|02|114747|44|b66b886d9a1eb42c
        // [106.97s] 26|DBC|魔法受傷加重|0.96|40003357|歐米茄|1004CB37|PhysRangedDps|02|79865|44|b05cc1cb47119f0e
        // [106.97s] 26|9E2|破滅之印：參|0.96|40003357|歐米茄|1004CB37|PhysRangedDps|02|79865|44|f633cc2537a5413a
        // [106.97s] 26|DBC|魔法受傷加重|0.96|40003357|歐米茄|10059F54|ShieldHealer|02|73012|44|23891b1c06118677
        // [106.97s] 26|9E2|破滅之印：參|0.96|40003357|歐米茄|10059F54|ShieldHealer|02|73012|44|cecece73d69bcdaf
        // [106.97s] 26|DBC|魔法受傷加重|0.96|40003357|歐米茄|1005C8B8|OffTank|02|79717|44|a3451f9a5900f7bf
        // [106.97s] 26|9E2|破滅之印：參|0.96|40003357|歐米茄|1005C8B8|OffTank|02|79717|44|f76437589cd38035
        // [106.97s] 26|DBC|魔法受傷加重|0.96|40003357|歐米茄|1006F2C9|MeleeDpsB|02|73182|44|0f9a5c79734b7e7e
        // [106.97s] 26|9E2|破滅之印：參|0.96|40003357|歐米茄|1006F2C9|MeleeDpsB|02|73182|44|ad730bc8cadb24f1
        // [106.97s] 26|DBC|魔法受傷加重|0.96|40003357|歐米茄|100484C3|MeleeDpsA|02|79897|44|881dd62231a4d4d8
        // [106.97s] 26|9E2|破滅之印：參|0.96|40003357|歐米茄|100484C3|MeleeDpsA|02|79897|44|5ab9ede392f89e79
        // [107.96s] 30|DBC|魔法受傷加重|0.00|40003357|歐米茄|10045D8E|RegenHealer|02|72988|44|dbe02911c4a1e669
        // [107.96s] 30|9E2|破滅之印：參|0.00|40003357|歐米茄|10045D8E|RegenHealer|02|72988|44|2ad6d7d92515a251
        // [107.96s] 30|DBC|魔法受傷加重|0.00|40003357|歐米茄|1005F413|MainTank|02|115023|44|ec57fcd6f34ad161
        // [107.96s] 30|9E2|破滅之印：參|0.00|40003357|歐米茄|1005F413|MainTank|02|115023|44|f515bac802b14250
        // [107.96s] 30|DBC|魔法受傷加重|0.00|40003357|歐米茄|1005909E|CasterDps|02|114747|44|a9e31d7b421d927a
        // [107.96s] 30|9E2|破滅之印：參|0.00|40003357|歐米茄|1005909E|CasterDps|02|114747|44|bd21ea1080d59efb
        // [107.96s] 30|DBC|魔法受傷加重|0.00|40003357|歐米茄|1004CB37|PhysRangedDps|02|79865|44|8345ed39f0970749
        // [107.96s] 30|9E2|破滅之印：參|0.00|40003357|歐米茄|1004CB37|PhysRangedDps|02|79865|44|46933e868b96f982
        // [107.96s] 30|DBC|魔法受傷加重|0.00|40003357|歐米茄|10059F54|ShieldHealer|02|73012|44|a93d3685a70238d2
        // [107.96s] 30|9E2|破滅之印：參|0.00|40003357|歐米茄|10059F54|ShieldHealer|02|73012|44|de868d4cef036620
        // [107.96s] 30|DBC|魔法受傷加重|0.00|40003357|歐米茄|1005C8B8|OffTank|02|79717|44|f9a03eb6ce6073b5
        // [107.96s] 30|9E2|破滅之印：參|0.00|40003357|歐米茄|1005C8B8|OffTank|02|79717|44|d050e1aa852d9dbb
        // [107.96s] 30|DBC|魔法受傷加重|0.00|40003357|歐米茄|1006F2C9|MeleeDpsB|02|73182|44|16262fda709de5f8
        // [107.96s] 30|9E2|破滅之印：參|0.00|40003357|歐米茄|1006F2C9|MeleeDpsB|02|73182|44|bd1a23b9bad7ed91
        // [107.96s] 30|DBC|魔法受傷加重|0.00|40003357|歐米茄|100484C3|MeleeDpsA|02|79897|44|5e97379e5ade1a0a
        // [107.96s] 30|9E2|破滅之印：參|0.00|40003357|歐米茄|100484C3|MeleeDpsA|02|79897|44|899c98c769636af7
        // [110.86s] 271|40003357|3.1394|00|00|110.4898|99.8770|0.0000|0c24778db5d37b2b
        world.Events.Add(110.86f, () => omega_40003357_1?.SetPosition(new Placement(new Vector3(10.490f, 0.000f, -0.123f), 3.139f)));
        // [110.95s] 22|40003357|歐米茄|7B63|更新|10045D8E|RegenHealer|750703|0|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|50893|72988|8400|10000|||110.94|99.03|0.00|1.96|44|44|0|10000|||110.49|99.88|0.00|3.14|00004425|0|8|00||01|7B63|7B63|1.100|FFE8|db156aabd1e0507c
        // [110.95s] 22|40003357|歐米茄|7B63|更新|1005C8B8|OffTank|750003|217D0000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|75465|79717|10000|10000|||109.86|90.51|0.00|-0.53|44|44|0|10000|||110.49|99.88|0.00|3.14|00004425|1|8|00||01|7B63|7B63|1.100|FFE8|1d6de0bc18496fa1
        // [110.95s] 22|40003357|歐米茄|7B63|更新|1006F2C9|MeleeDpsB|750003|0|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|59402|73182|1050|10000|||110.02|110.22|0.00|-1.19|44|44|0|10000|||110.49|99.88|0.00|3.14|00004425|2|8|00||01|7B63|7B63|1.100|FFE8|d3ccfeedbd742e0d
        // [110.95s] 22|40003357|歐米茄|7B63|更新|1005F413|MainTank|750003|1DFA0000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|115023|115023|6600|10000|||111.25|89.19|0.00|-0.81|44|44|0|10000|||110.49|99.88|0.00|3.14|00004425|3|8|00||01|7B63|7B63|1.100|FFE8|a3faa0bf4ada4c72
        // [110.95s] 22|40003357|歐米茄|7B63|更新|1004CB37|PhysRangedDps|750003|241A0000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|67027|79865|10000|10000|||95.44|101.65|0.00|2.62|44|44|0|10000|||110.49|99.88|0.00|3.14|00004425|4|8|00||01|7B63|7B63|1.100|FFE8|7d135294668a054f
        // [110.95s] 22|40003357|歐米茄|7B63|更新|100484C3|MeleeDpsA|750003|242F0000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|74788|79897|6000|10000|||96.30|90.35|-0.02|1.08|44|44|0|10000|||110.49|99.88|0.00|3.14|00004425|5|8|00||01|7B63|7B63|1.100|FFE8|4e85b2176549bb77
        // [110.95s] 22|40003357|歐米茄|7B63|更新|1005909E|CasterDps|750003|0|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|114747|114747|5800|10000|||87.91|107.50|0.00|2.14|44|44|0|10000|||110.49|99.88|0.00|3.14|00004425|6|8|00||01|7B63|7B63|1.100|FFE8|95f740d04ffd0e5a
        // [110.95s] 22|40003357|歐米茄|7B63|更新|10059F54|ShieldHealer|750003|20D20000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|68684|73012|6700|10000|||87.11|92.58|0.00|1.09|44|44|0|10000|||110.49|99.88|0.00|3.14|00004425|7|8|00||01|7B63|7B63|1.100|FFE8|7eeb46cf99b50de7
        // [110.95s] 264|40003357|7B63|00004425|1|-0.015|-0.015|-0.015|3.139|40003357|ac9f6c35291c87bc
        // [110.95s] 26|DBC|魔法受傷加重|0.96|40003357|歐米茄|10045D8E|RegenHealer|02|72988|44|ef3bb22c8b7eacb8
        // [110.95s] 26|9E2|破滅之印：參|0.96|40003357|歐米茄|10045D8E|RegenHealer|02|72988|44|3d6ce927c70aaccb
        // [110.95s] 26|DBC|魔法受傷加重|0.96|40003357|歐米茄|1005F413|MainTank|02|115023|44|d5cfc43acdfee000
        // [110.95s] 26|9E2|破滅之印：參|0.96|40003357|歐米茄|1005F413|MainTank|02|115023|44|8f3919845412f1cb
        // [110.95s] 26|DBC|魔法受傷加重|0.96|40003357|歐米茄|1005909E|CasterDps|02|114747|44|d4a38fb7ef5f7c4b
        // [110.95s] 26|9E2|破滅之印：參|0.96|40003357|歐米茄|1005909E|CasterDps|02|114747|44|a0982d6a00d9cbe9
        // [110.95s] 26|DBC|魔法受傷加重|0.96|40003357|歐米茄|1004CB37|PhysRangedDps|02|79865|44|7112d6c476d33567
        // [110.95s] 26|9E2|破滅之印：參|0.96|40003357|歐米茄|1004CB37|PhysRangedDps|02|79865|44|547d84ea4bab471d
        // [110.95s] 26|DBC|魔法受傷加重|0.96|40003357|歐米茄|10059F54|ShieldHealer|02|73012|44|b0915b206c6705b0
        // [110.95s] 26|9E2|破滅之印：參|0.96|40003357|歐米茄|10059F54|ShieldHealer|02|73012|44|07a2fc16eb684999
        // [110.95s] 26|DBC|魔法受傷加重|0.96|40003357|歐米茄|1005C8B8|OffTank|02|79717|44|632df76b54152998
        // [110.95s] 26|9E2|破滅之印：參|0.96|40003357|歐米茄|1005C8B8|OffTank|02|79717|44|03938c0edee3ea1a
        // [110.95s] 26|DBC|魔法受傷加重|0.96|40003357|歐米茄|1006F2C9|MeleeDpsB|02|73182|44|8573565bf7b7fcf0
        // [110.95s] 26|9E2|破滅之印：參|0.96|40003357|歐米茄|1006F2C9|MeleeDpsB|02|73182|44|1fdd12efee138ce9
        // [110.95s] 26|DBC|魔法受傷加重|0.96|40003357|歐米茄|100484C3|MeleeDpsA|02|79897|44|b5de8b281e64b235
        // [110.95s] 26|9E2|破滅之印：參|0.96|40003357|歐米茄|100484C3|MeleeDpsA|02|79897|44|781c4d29b85cbfc3
        // [111.94s] 30|DBC|魔法受傷加重|0.00|40003357|歐米茄|10045D8E|RegenHealer|02|72988|44|6dc9c6b0ff6136ab
        // [111.94s] 30|9E2|破滅之印：參|0.00|40003357|歐米茄|10045D8E|RegenHealer|02|72988|44|568ccafaf6503793
        // [111.94s] 30|DBC|魔法受傷加重|0.00|40003357|歐米茄|1005F413|MainTank|02|115023|44|94eb1f5111d6471d
        // [111.94s] 30|9E2|破滅之印：參|0.00|40003357|歐米茄|1005F413|MainTank|02|115023|44|d3a1f8da3118b653
        // [111.94s] 30|DBC|魔法受傷加重|0.00|40003357|歐米茄|1005909E|CasterDps|02|114747|44|7dd6d16f05270951
        // [111.94s] 30|9E2|破滅之印：參|0.00|40003357|歐米茄|1005909E|CasterDps|02|114747|44|b0c454154a290700
        // [111.94s] 30|DBC|魔法受傷加重|0.00|40003357|歐米茄|1004CB37|PhysRangedDps|02|79865|44|12fc5d079ba70748
        // [111.94s] 30|9E2|破滅之印：參|0.00|40003357|歐米茄|1004CB37|PhysRangedDps|02|79865|44|62eb254e47d3ed03
        // [111.94s] 30|DBC|魔法受傷加重|0.00|40003357|歐米茄|10059F54|ShieldHealer|02|73012|44|f474fccc31d650ab
        // [111.94s] 30|9E2|破滅之印：參|0.00|40003357|歐米茄|10059F54|ShieldHealer|02|73012|44|70e0ff9f93e47b41
        // [111.94s] 30|DBC|魔法受傷加重|0.00|40003357|歐米茄|1005C8B8|OffTank|02|79717|44|aa018cfc1d2f4847
        // [111.94s] 30|9E2|破滅之印：參|0.00|40003357|歐米茄|1005C8B8|OffTank|02|79717|44|7df2d21385685954
        // [111.94s] 30|DBC|魔法受傷加重|0.00|40003357|歐米茄|1006F2C9|MeleeDpsB|02|73182|44|f6870384e9c42c46
        // [111.94s] 30|9E2|破滅之印：參|0.00|40003357|歐米茄|1006F2C9|MeleeDpsB|02|73182|44|793511203b974e31
        // [111.94s] 30|DBC|魔法受傷加重|0.00|40003357|歐米茄|100484C3|MeleeDpsA|02|79897|44|b7a99f819399c0fc
        // [111.94s] 30|9E2|破滅之印：參|0.00|40003357|歐米茄|100484C3|MeleeDpsA|02|79897|44|7c707e18890c1c82
        // [112.70s] 21|40003357|歐米茄|7B5A|嚴重錯誤：下溢|10059F54|ShieldHealer|1B|7B5A8000|0|0|0|0|0|0|0|0|0|0|0|0|0|0|60282|73012|6850|10000|||87.20|92.60|0.00|1.08|44|44|0|10000|||110.49|99.88|0.00|3.14|00004433|0|1|00||01|7B5A|7B5A|1.100|FFE8|be278ba4a8c9d941
        // [112.70s] 264|40003357|7B5A|00004433|0||||3.139|10059F54|da2bef0afbf55af9
        // [112.70s] 30|DC8|潛在錯誤：下溢|0.00|40003357|歐米茄|10059F54|ShieldHealer|00|73012|44|31ca88ada0354d86
        // [113.90s] 21|40003357|歐米茄|7B5B|嚴重錯誤：性能|1006F2C9|MeleeDpsB|1B|7B5B8000|0|0|0|0|0|0|0|0|0|0|0|0|0|0|60133|73182|1400|10000|||109.17|109.30|0.00|-2.45|44|44|0|10000|||110.49|99.88|0.00|3.14|0000443A|0|1|00||01|7B5B|7B5B|1.100|FFE8|4ab7f9f7a6fc2734
        // [113.90s] 264|40003357|7B5B|0000443A|0||||3.139|1006F2C9|2e577cea6e01129f
        // [116.50s] 271|40003357|-2.3563|00|00|109.8995|109.8995|0.0000|f11db2993dc91a55
        world.Events.Add(116.50f, () => omega_40003357_1?.SetPosition(new Placement(new Vector3(9.900f, 0.000f, 9.900f), -2.356f)));
        // [116.59s] 20|40003357|歐米茄|7B5F|潛在錯誤：下溢|40003357|歐米茄|9.700|109.90|109.90|0.00|-2.36|7034373796eac78f
        world.Events.Add(116.59f, () => omega_40003357_1?.Cast(ActionId.LatentDefectUnderflow, targetLocation: new Vector3(9.880f, -0.015f, 9.880f), castSeconds: 9.700f, targetId: omega_40003357_1?.GameObjectId));
        // [116.22s] 261|Change|40003357|CastBuffID|31583|CastDurationCurrent|0.0269|CastDurationMax|9.7000|CastTargetID|40003357|IsCasting1|1|IsCasting2|1|1243704ee565bd88
        // [126.57s] 21|40003357|歐米茄|7B5F|潛在錯誤：下溢|1004CB37|PhysRangedDps|3|0|E|DC80000|1B|7B5F8000|0|0|0|0|0|0|0|0|0|0|58456|79865|10000|10000|||111.50|105.39|0.00|-2.06|44|44|0|10000|||109.90|109.90|0.00|-2.36|000044A1|0|1|00||01|7B5F|7B5F|1.100|1FFF|fa1865044e844281
        // [126.57s] 264|40003357|7B5F|000044A1|0||||-2.356|40003357|5b138cc65cdd148b
        // [126.26s] 261|Change|40003357|CastBuffID|0|CastDurationCurrent|0.0000|CastDurationMax|0.0000|CastTargetID|E0000000|IsCasting1|0|IsCasting2|0|5281f16a091b7fe9
        // [127.19s] 26|DC8|潛在錯誤：下溢|10.00|40003357|歐米茄|1004CB37|PhysRangedDps|00|79865|44|ada44ea188d8d316
        // [129.83s] 271|40003357|-1.4712|00|00|110.7210|96.8007|0.0000|8c666b0c21fc1701
        world.Events.Add(129.83f, () => omega_40003357_1?.SetPosition(new Placement(new Vector3(10.721f, 0.000f, -3.199f), -1.471f)));
        // [129.92s] 22|40003357|歐米茄|7B63|更新|1005F413|MainTank|EC750005|178B0000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|110008|115023|9700|10000|||110.79|96.76|0.00|-1.58|44|44|0|10000|||110.72|96.80|0.00|-1.47|000044BB|0|8|00||01|7B63|7B63|1.100|440F|d7ee3571d0f10230
        // [129.92s] 22|40003357|歐米茄|7B63|更新|10059F54|ShieldHealer|750003|3BC90000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|73012|73012|9850|10000|||114.67|99.72|0.00|-1.58|44|44|0|10000|||110.72|96.80|0.00|-1.47|000044BB|1|8|00||01|7B63|7B63|1.100|440F|6f6f7c9f410a69c7
        // [129.92s] 22|40003357|歐米茄|7B63|更新|100484C3|MeleeDpsA|750003|3EE60000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|56409|79897|7200|10000|||105.13|96.56|-0.02|-1.19|44|44|0|10000|||110.72|96.80|0.00|-1.47|000044BB|2|8|00||01|7B63|7B63|1.100|440F|e408a249f94f1593
        // [129.92s] 22|40003357|歐米茄|7B63|更新|1005909E|CasterDps|750003|26200000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|114747|114747|5800|10000|||111.65|103.20|0.00|-1.89|44|44|0|10000|||110.72|96.80|0.00|-1.47|000044BB|3|8|00||01|7B63|7B63|1.100|440F|1250974b768f8d19
        // [129.92s] 22|40003357|歐米茄|7B63|更新|1006F2C9|MeleeDpsB|750003|36560000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|63713|73182|4000|10000|||111.13|105.25|-0.02|0.08|44|44|0|10000|||110.72|96.80|0.00|-1.47|000044BB|4|8|00||01|7B63|7B63|1.100|440F|a0a3c11c6147d6ea
        // [129.92s] 22|40003357|歐米茄|7B63|更新|1004CB37|PhysRangedDps|750003|3F480000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|55576|79865|10000|10000|||112.66|109.62|0.00|0.40|44|44|0|10000|||110.72|96.80|0.00|-1.47|000044BB|5|8|00||01|7B63|7B63|1.100|440F|a668a4fb7bf1546e
        // [129.92s] 22|40003357|歐米茄|7B63|更新|1005C8B8|OffTank|750003|36230000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|40705|79717|10000|10000|||88.73|89.40|0.00|0.85|44|44|0|10000|||110.72|96.80|0.00|-1.47|000044BB|6|8|00||01|7B63|7B63|1.100|440F|566bf919e074a90a
        // [129.92s] 22|40003357|歐米茄|7B63|更新|10045D8E|RegenHealer|750003|39690000|200F40E|DBC0000|200000E|9E20000|1B|7B638000|0|0|0|0|0|0|0|0|47720|72988|2800|10000|||87.62|111.84|0.00|2.02|44|44|0|10000|||110.72|96.80|0.00|-1.47|000044BB|7|8|00||01|7B63|7B63|1.100|440F|1b8c88548d444cc6
        // [129.92s] 264|40003357|7B63|000044BB|1|-0.015|-0.015|-0.015|-1.471|40003357|8a28372f7548d7f8
        // [129.92s] 26|DBC|魔法受傷加重|0.96|40003357|歐米茄|10045D8E|RegenHealer|02|72988|44|4b61d6725549db14
        // [129.92s] 26|9E2|破滅之印：參|0.96|40003357|歐米茄|10045D8E|RegenHealer|02|72988|44|07ba8ed2744c6324
        // [129.92s] 26|DBC|魔法受傷加重|0.96|40003357|歐米茄|1005F413|MainTank|02|115023|44|1276a1e72b70fe8f
        // [129.92s] 26|9E2|破滅之印：參|0.96|40003357|歐米茄|1005F413|MainTank|02|115023|44|4018361a24e5087d
        // [129.92s] 26|DBC|魔法受傷加重|0.96|40003357|歐米茄|1005909E|CasterDps|02|114747|44|22bdee00c8067754
        // [129.92s] 26|9E2|破滅之印：參|0.96|40003357|歐米茄|1005909E|CasterDps|02|114747|44|9ca4ab2bf9dc6814
        // [129.92s] 26|DBC|魔法受傷加重|0.96|40003357|歐米茄|1004CB37|PhysRangedDps|02|79865|44|a3012b88b329307c
        // [129.92s] 26|9E2|破滅之印：參|0.96|40003357|歐米茄|1004CB37|PhysRangedDps|02|79865|44|de7bc4f97734918f
        // [129.92s] 26|DBC|魔法受傷加重|0.96|40003357|歐米茄|10059F54|ShieldHealer|02|73012|44|f08cdd5878b6504b
        // [129.92s] 26|9E2|破滅之印：參|0.96|40003357|歐米茄|10059F54|ShieldHealer|02|73012|44|83da19c6e2519164
        // [129.92s] 26|DBC|魔法受傷加重|0.96|40003357|歐米茄|1005C8B8|OffTank|02|79717|44|ec804b9cc5671e39
        // [129.92s] 26|9E2|破滅之印：參|0.96|40003357|歐米茄|1005C8B8|OffTank|02|79717|44|11e7a1a9b1fe14eb
        // [129.92s] 26|DBC|魔法受傷加重|0.96|40003357|歐米茄|1006F2C9|MeleeDpsB|02|73182|44|d7b15bf3df97501f
        // [129.92s] 26|9E2|破滅之印：參|0.96|40003357|歐米茄|1006F2C9|MeleeDpsB|02|73182|44|79a56120e47ff1be
        // [129.92s] 26|DBC|魔法受傷加重|0.96|40003357|歐米茄|100484C3|MeleeDpsA|02|79897|44|f907fae5d04299f7
        // [129.92s] 26|9E2|破滅之印：參|0.96|40003357|歐米茄|100484C3|MeleeDpsA|02|79897|44|b855f8816137ab2e
        // [130.91s] 30|DBC|魔法受傷加重|0.00|40003357|歐米茄|10045D8E|RegenHealer|02|72988|44|c238b5526fc6284e
        // [130.91s] 30|9E2|破滅之印：參|0.00|40003357|歐米茄|10045D8E|RegenHealer|02|72988|44|d11b0e4aa3c3ecca
        // [130.91s] 30|DBC|魔法受傷加重|0.00|40003357|歐米茄|1005F413|MainTank|02|115023|44|62dbc0e7e8c7ff6b
        // [130.91s] 30|9E2|破滅之印：參|0.00|40003357|歐米茄|1005F413|MainTank|02|115023|44|ccc5bb3b5139c755
        // [130.91s] 30|DBC|魔法受傷加重|0.00|40003357|歐米茄|1005909E|CasterDps|02|114747|44|4eb5895f52e4e04f
        // [130.91s] 30|9E2|破滅之印：參|0.00|40003357|歐米茄|1005909E|CasterDps|02|114747|44|2665f0aa5e87d1df
        // [130.91s] 30|DBC|魔法受傷加重|0.00|40003357|歐米茄|1004CB37|PhysRangedDps|02|79865|44|63c37467cbafbf93
        // [130.91s] 30|9E2|破滅之印：參|0.00|40003357|歐米茄|1004CB37|PhysRangedDps|02|79865|44|3767837c4a2beaac
        // [130.91s] 30|DBC|魔法受傷加重|0.00|40003357|歐米茄|10059F54|ShieldHealer|02|73012|44|a861504f878c38d6
        // [130.91s] 30|9E2|破滅之印：參|0.00|40003357|歐米茄|10059F54|ShieldHealer|02|73012|44|a25395d8326defe8
        // [130.91s] 30|DBC|魔法受傷加重|0.00|40003357|歐米茄|1005C8B8|OffTank|02|79717|44|accd222b498276cc
        // [130.91s] 30|9E2|破滅之印：參|0.00|40003357|歐米茄|1005C8B8|OffTank|02|79717|44|7e37214498128ea5
        // [130.91s] 30|DBC|魔法受傷加重|0.00|40003357|歐米茄|1006F2C9|MeleeDpsB|02|73182|44|8f95f73274215d6c
        // [130.91s] 30|9E2|破滅之印：參|0.00|40003357|歐米茄|1006F2C9|MeleeDpsB|02|73182|44|06928a584d596679
        // [130.91s] 30|DBC|魔法受傷加重|0.00|40003357|歐米茄|100484C3|MeleeDpsA|02|79897|44|7d0f84a454bfd8f3
        // [130.91s] 30|9E2|破滅之印：參|0.00|40003357|歐米茄|100484C3|MeleeDpsA|02|79897|44|9bab2067ac50b462
        // [133.99s] 21|40003357|歐米茄|7B5A|嚴重錯誤：下溢|1004CB37|PhysRangedDps|1B|7B5A8000|0|0|0|0|0|0|0|0|0|0|0|0|0|0|48056|79865|10000|10000|||104.45|113.85|0.00|-2.87|44|44|0|10000|||110.72|96.80|0.00|-1.47|000044D8|0|1|00||01|7B5A|7B5A|1.100|440F|a1149b6fd79d92f2
        // [133.99s] 264|40003357|7B5A|000044D8|0||||-1.471|1004CB37|aba0dfe7b3dce090
        // [133.99s] 30|DC8|潛在錯誤：下溢|0.00|40003357|歐米茄|1004CB37|PhysRangedDps|00|79865|44|c34a217657a384ac
        // [169.37s] 21|40003357|歐米茄|7B6D|探測式波動砲|10045D8E|RegenHealer|750003|5C30400B|DC000014|B7D0000|1B|7B6D8000|0|0|0|0|0|0|0|0|0|0|72988|72988|1200|10000|||98.58|118.84|0.00|3.07|44|44|0|10000|||110.72|96.80|0.00|-1.47|000045E1|0|1|00||01|7B6D|7B6D|1.100|440F|11a8909efab02c25
        // [monitors are their own scenario] world.Events.Add(169.37f, () => omega_40003357_1?.Cast(ActionId.OversampledWaveCannonAoe, castSeconds: 0f, targetId: party.Get(state.At(2, 1))?.GameObjectId));
        // [169.37s] 264|40003357|7B6D|000045E1|0||||-1.471|10045D8E|86b2854d3e2c0af1
        // [169.37s] 26|9D7|死亡宣告|2.96|40003357|歐米茄|10045D8E|RegenHealer|00|72988|44|106c43d4be67b658
        // [monitors are their own scenario] world.Events.Add(169.37f, () => party.Get(state.At(2, 1))?.AddStatus(StatusId.Doom, 2.960f));
        // [170.00s] 30|9D7|死亡宣告|0.00|40003357|歐米茄|10045D8E|RegenHealer|00|72988|44|b9df10c651821ea7
        // [monitors are their own scenario] world.Events.Add(170.00f, () => party.Get(state.At(2, 1))?.RemoveStatus(StatusId.Doom));
        // [172.01s] 25|10045D8E|RegenHealer|40003357|歐米茄|a9e00d9a5d5394b0
    }
}
