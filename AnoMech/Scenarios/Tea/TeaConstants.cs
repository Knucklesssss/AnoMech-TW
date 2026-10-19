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

    // The user's TW group preset, read off their clear video's minimap (2026-10-19): A/C/D on the
    // N/S/W floor lamps, B on the east edge with 3 and 4 beside it, 1 and 2 east of centre.
    // Distances are scaled from B ~ 19 y, so they are good to about a yalm.
    public static IReadOnlyList<Waymark> TwWaymarks =>
    [
        new(WaymarkSlot.A, new Vector3(0f, 0f, -16.8f)),
        new(WaymarkSlot.B, new Vector3(19f, 0f, 0f)),
        new(WaymarkSlot.C, new Vector3(0f, 0f, 16.8f)),
        new(WaymarkSlot.D, new Vector3(-16.8f, 0f, 0f)),
        new(WaymarkSlot.One, new Vector3(7.6f, 0f, 11.1f)),
        new(WaymarkSlot.Two, new Vector3(7.6f, 0f, -0.7f)),
        new(WaymarkSlot.Three, new Vector3(19f, 0f, 1.5f)),
        new(WaymarkSlot.Four, new Vector3(19f, 0f, -1.5f)),
    ];

    public static class BNpcBaseId
    {
        public const uint CruiseChaser = 11342;
        public const uint Helper = 9020;
    }

    public static class BNpcNameId
    {
        public const uint CruiseChaser = 9218;
    }

    public static class ActionId
    {
        public const uint HawkBlasterIntermission = 18480;
        public const uint AlphaSword = 18484;
        public const uint SuperBlasstyCharge = 19279;
    }

    public static class StatusId
    {
        public const ushort PhysicalVulnerabilityUp = 695;
        public const ushort MagicVulnerabilityUp = 1138;
        public const ushort ArmsLength = 1209;
        public const ushort Surecast = 160;
    }

    public static class TimelineId
    {
        // warp/warp_end, sent as ActorControl 0x197 when the chaser warps in (TEA log 2026-04-14).
        public const ushort ChaserWarpIn = 7747;
    }

    public static class LockonId
    {
        public static readonly uint[] LimitCut = [79, 80, 81, 82, 83, 84, 85, 86];
    }

    // The limit cut actions carry no omen; these flash where they landed, on top of the action's own effect.
    public static class OmenPath
    {
        public const string Circle = "vfx/omen/eff/general_1bf.avfx";
        public const string Cone90 = "vfx/omen/eff/gl_fan090_1bf.avfx";
        public const string Rect = "vfx/omen/eff/general02f.avfx";
    }
}
