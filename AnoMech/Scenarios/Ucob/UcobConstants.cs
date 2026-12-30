using System.Collections.Generic;
using System.Numerics;
using AnoMech.Core.Game;

namespace AnoMech.Scenarios.Ucob;

// Ids from BossMod/cactbot, checked against the TC client (Lumina) on 2026-12-26.
public static class UcobConstants
{
    public const uint TerritoryId = 733;
    public const byte Level = 70;
    public const ushort ItemLevel = 345;
    public const float ArenaRadius = 22f;

    // UNVERIFIED: measured off the user's guide (P1 image 1), and B off minto's P2 video.
    public static IReadOnlyList<Waymark> GuideWaymarks =>
    [
        new(WaymarkSlot.A, new Vector3(0f, 0f, -7.7f)),
        new(WaymarkSlot.B, new Vector3(17.6f, 0f, -8.2f)),
        new(WaymarkSlot.C, new Vector3(-6.8f, 0f, 17.7f)),
        new(WaymarkSlot.One, new Vector3(-8.4f, 0f, -4.5f)),
        new(WaymarkSlot.Two, new Vector3(8.8f, 0f, -4.4f)),
        new(WaymarkSlot.Three, new Vector3(0f, 0f, 9.9f)),
        new(WaymarkSlot.Four, new Vector3(0f, 0f, 0f)),
    ];

    // The preset published with tuuf's guide.
    public static IReadOnlyList<Waymark> TuufWaymarks =>
    [
        new(WaymarkSlot.A, new Vector3(-11.47f, 0f, -16.38f)),
        new(WaymarkSlot.B, new Vector3(11.47f, 0f, -16.38f)),
        new(WaymarkSlot.C, new Vector3(19.32f, 0f, 5.18f)),
        new(WaymarkSlot.D, new Vector3(-19.32f, 0f, 5.18f)),
        new(WaymarkSlot.One, new Vector3(-7.57f, 0f, -4.38f)),
        new(WaymarkSlot.Two, new Vector3(7.57f, 0f, -4.38f)),
        new(WaymarkSlot.Three, new Vector3(0f, 0f, 8.75f)),
        new(WaymarkSlot.Four, new Vector3(0f, 0f, 0f)),
    ];

    public static class BNpcBaseId
    {
        public const uint Twintania = 0x1FDF;
        public const uint Oviform = 0x1FE0;
        public const uint Nael = 0x1FE1;
        public const uint NaelGeminus = 0x1FE2;
        public const uint Firehorn = 0x1FE3;
        public const uint Iceclaw = 0x1FE4;
        public const uint Thunderwing = 0x1FE5;
        public const uint TailOfDarkness = 0x1FE6;
        public const uint FangOfLight = 0x1FE7;
        public const uint BahamutPrime = 0x1FE8;
        public const uint Helper = 0x18D6;
    }

    public static class BNpcNameId
    {
        public const uint Twintania = 1482;
        public const uint Nael = 2612;
        public const uint NaelGeminus = 2628;
        public const uint Firehorn = 2630;
        public const uint Iceclaw = 2631;
        public const uint Thunderwing = 2632;
        public const uint BahamutPrime = 3210;
        public const uint FangOfLight = 6957;
        public const uint TailOfDarkness = 6958;
    }

    public static class ActionId
    {
        public const uint Plummet = 9896;
        public const uint DeathSentence = 9897;
        public const uint Twister = 9898;
        public const uint TwisterHit = 9899;
        public const uint Fireball = 9900;
        public const uint LiquidHell = 9901;
        public const uint Generate = 9902;
        public const uint Hatch = 9903;
        public const uint DeepHatch = 9904;
        public const uint AethericProfusion = 9905;
        public const uint TwistingDive = 9906;
        public const uint TwintaniaGeneration = 9907;
        public const uint BahamutsClaw = 9909;
        public const uint Ravensbeak = 9910;
        public const uint Heavensfall = 9911;
        public const uint HeavensfallHit = 9912;
        public const uint ThermalBurst = 9913;
        public const uint Megaflare = 9914;
        public const uint IronChariot = 9915;
        public const uint LunarDynamo = 9916;
        public const uint ThermionicBeam = 9917;
        public const uint RavenDive = 9918;
        public const uint Hypernova = 9919;
        public const uint MeteorStream = 9920;
        public const uint DalamudDive = 9921;
        public const uint BahamutsFavor = 9922;
        public const uint LunarDive = 9923;
        public const uint DragonFireball = 9925;
        public const uint Iceball = 9926;
        public const uint ChainLightning = 9927;
        public const uint ChainLightningHit = 9928;
        public const uint Deathstorm = 9929;
        public const uint WingsOfSalvation = 9930;
        public const uint Cauterize = 9931;
        public const uint SeventhUmbralEra = 9937;
        public const uint CalamitousFlame = 9938;
        public const uint CalamitousBlaze = 9939;
        public const uint FlareBreath = 9940;
        public const uint Flatten = 9941;
        public const uint Gigaflare = 9942;
        public const uint TempestWing = 9943;
        public const uint TempestWingHit = 9944;
        public const uint EarthShaker = 9945;
        public const uint EarthShakerHit = 9946;
        public const uint MegaflareVisual = 9947;
        public const uint MegaflareSpread = 9948;
        public const uint MegaflarePuddle = 9949;
        public const uint MegaflareStack = 9950;
        public const uint MegaflareTower = 9951;
        public const uint MegaflareTowerFail = 9952;
        public const uint MegaflareDive = 9953;
        public const uint QuickmarchTrio = 9954;
        public const uint BlackfireTrio = 9955;
        public const uint FellruinTrio = 9956;
        public const uint HeavensfallTrio = 9957;
        public const uint TenstrikeTrio = 9958;
        public const uint GrandOctet = 9959;
        public const uint AkhMorn = 9962;
        public const uint AkhMornHit = 9963;
        public const uint MornAfah = 9964;
        public const uint MornAfahEnrage = 9965;
        public const uint Exaflare = 9967;
        public const uint ExaflareFirst = 9968;
        public const uint ExaflareRest = 9969;
    }

    public static class StatusId
    {
        public const ushort SlashingResistanceDown = 1272;
        public const ushort ManaHypersensitivity = 1434;
        public const ushort Doom = 210;
        public const ushort Neurolink = 344;
        public const ushort Firescorched = 464;
        public const ushort Icebitten = 465;
        public const ushort Thunderstruck = 466;
        // UNVERIFIED: the "greatly lowered" row, like the slashing one P1 uses.
        public const ushort PiercingResistanceDown = 1435;
        public const ushort LohsDaih = 1437;
    }

    // Lohs Daih changes its bearer's looks: the parameter is the Transformation row to take, not a stack count.
    public const int GoldenBahamut = 73;

    public static class TimelineId
    {
        public const ushort WarpIn = 7747;
        public const ushort WarpInTwintania = 7748;
    }

    public static class LockonId
    {
        public const uint Fireball = 117;
        public const uint Generate = 118;
        public const uint Cauterize = 20;
        public const uint MegaflareStack = 39;
        public const uint EarthShaker = 40;
        public const uint MegaflareDive = 41;
        public const uint TwistingDive = 42;
        public const uint LunarDive = 119;
    }

    public static class EObjId
    {
        public const uint Twister = 0x1E8910;
        public const uint LiquidHell = 0x1E88FE;
        public const uint Neurolink = 0x1E88FF;
        public const uint Salvation = 0x1E91D4;
        public const uint Hypernova = 0x1E91C1;
        public const uint EarthShaker = 0x1E9663;
    }

    public static class TetherId
    {
        public const ushort TempestWing = 4;
        public const ushort Fireball = 5;
    }
}
