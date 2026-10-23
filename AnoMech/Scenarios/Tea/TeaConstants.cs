using System.Collections.Generic;
using System.Numerics;
using AnoMech.Core.Game;

namespace AnoMech.Scenarios.Tea;

// Read off the TC client (Lumina) on 2026-10-13; BossMod/cactbot agree.
public static class TeaConstants
{
    public const uint TerritoryId = 887;
    // The duty syncs to 80, but local combat (and with it the player's own arm's length)
    // only runs at 90; mechanics do not depend on the level.
    public const byte Level = 90;
    public const ushort ItemLevel = 475;
    public const ushort Bgm = 1001;
    public const float ArenaRadius = 20f;

    // The user's TW group preset, hand-placed in game and read back with the debug
    // "Print waymarks" button (2026-10-19).
    public static IReadOnlyList<Waymark> TwWaymarks =>
    [
        new(WaymarkSlot.A, new Vector3(0.00f, 0f, -13.78f)),
        new(WaymarkSlot.B, new Vector3(17.92f, 0f, -0.01f)),
        new(WaymarkSlot.C, new Vector3(0.02f, 0f, 13.73f)),
        new(WaymarkSlot.D, new Vector3(-13.76f, 0f, 0.03f)),
        new(WaymarkSlot.One, new Vector3(7.88f, 0f, 7.85f)),
        new(WaymarkSlot.Two, new Vector3(6.68f, 0f, 0.00f)),
        new(WaymarkSlot.Three, new Vector3(16.82f, 0f, 1.10f)),
        new(WaymarkSlot.Four, new Vector3(16.86f, 0f, -1.22f)),
    ];

    public static class BNpcBaseId
    {
        public const uint CruiseChaser = 11342;
        public const uint BruteJustice = 11340;
        public const uint SteamChakram = 11341;
        public const uint LiquidRage = 11337;
        public const uint GelidGaol = 11393;
        public const uint Helper = 9020;
    }

    public static class BNpcNameId
    {
        public const uint CruiseChaser = 9218;
        public const uint BruteJustice = 9216;
        public const uint SteamChakram = 9217;
        public const uint LiquidRage = 9213;
        public const uint GelidGaol = 9219;
    }

    public static class ActionId
    {
        public const uint HawkBlasterIntermission = 18480;
        public const uint AlphaSword = 18484;
        public const uint SuperBlasstyCharge = 19279;
        public const uint JKick = 0x4854;
        public const uint Whirlwind = 0x49C2;
        public const uint JudgmentNisi = 0x483E;
        public const uint LinkUp = 0x483F;
        public const uint EyeOfTheChakram = 0x4855;
        public const uint OpticalSight = 0x482F;
        public const uint HawkBlasterP2 = 0x4831;
        public const uint Photon = 0x4836;
        public const uint PhotonHit = 0x4837;
        public const uint SpinCrusher = 0x4A72;
        public const uint CrashingWave = 0x4840;
        public const uint CrashingThunder = 0x4841;
        public const uint BruteJusticeAuto = 0x497B;
        public const uint CruiseChaserAuto = 0x497A;
        public const uint MissileCommand = 0x484D;
        public const uint EarthMissile = 0x484E;
        public const uint IceMissile = 0x484F;
        public const uint Enumeration = 0x4850;
        public const uint HiddenMinefield = 0x4851;
        public const uint HiddenMine = 0x4852;
        public const uint MineShrapnel = 0x4853;
        public const uint Verdict = 0x483B;
        public const uint LimitCutP2 = 0x4833;
        public const uint FlarethrowerP2 = 0x4845;
        public const uint FlarethrowerP2Aoe = 0x4846;
    }

    public static class StatusId
    {
        public const ushort PhysicalVulnerabilityUp = 695;
        public const ushort MagicVulnerabilityUp = 1138;
        public const ushort ArmsLength = 1209;
        public const ushort Surecast = 160;
        public const ushort FinalDecreeNisiAlpha = 0x8AE;
        public const ushort FinalDecreeNisiBeta = 0x8AF;
        public const ushort FinalDecreeNisiGamma = 0x859;
        public const ushort FinalDecreeNisiDelta = 0x85A;
        public const ushort CompressedWater = 0x85E;
        public const ushort CompressedLightning = 0x85F;
        public const ushort WaterResistanceDown = 0x860;
        public const ushort LightningResistanceDown = 0x861;
        public const ushort FinalJudgmentNisiAlpha = 0x8B0;
        public const ushort FinalJudgmentNisiBeta = 0x8B1;
        public const ushort FinalJudgmentNisiGamma = 0x85B;
        public const ushort FinalJudgmentNisiDelta = 0x85C;
        public const ushort Invincibility = 775;
        public const ushort FireResistanceDown = 0x832;
    }

    public static class TimelineId
    {
        // warp/warp_end, sent as ActorControl 0x197 when the chaser warps in (TEA log 2026-04-14).
        public const ushort ChaserWarpIn = 7747;
    }

    public static class LockonId
    {
        public static readonly uint[] LimitCut = [79, 80, 81, 82, 83, 84, 85, 86];
        public const uint CompressedWater = 68;
        public const uint CompressedLightning = 69;
        public const uint Enumeration = 65;
        public const uint IceMissile = 67;
    }

    public static class EObjId
    {
        public const uint EarthMissileVoidzone = 0x1E958C;
    }

    // The limit cut actions carry no omen; these flash where they landed, on top of the action's own effect.
    public static class OmenPath
    {
        public const string Circle = "vfx/omen/eff/general_1bf.avfx";
        public const string Cone90 = "vfx/omen/eff/gl_fan090_1bf.avfx";
        public const string Rect = "vfx/omen/eff/general02f.avfx";
    }
}
