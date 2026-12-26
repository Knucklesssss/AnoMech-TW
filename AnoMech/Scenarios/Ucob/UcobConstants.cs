using System.Collections.Generic;
using System.Numerics;
using AnoMech.Core.Game;

namespace AnoMech.Scenarios.Ucob;

// Ids from BossMod/cactbot, checked against the TC client (Lumina) on 2026-12-26.
public static class UcobConstants
{
    public const uint TerritoryId = 733;
    // The duty syncs to 70, but local combat only runs at 90; mechanics do not depend on the level.
    public const byte Level = 90;
    public const ushort ItemLevel = 345;
    public const float ArenaRadius = 22f;

    // UNVERIFIED: measured off the user's guide (P1 image 1).
    public static IReadOnlyList<Waymark> GuideWaymarks =>
    [
        new(WaymarkSlot.A, new Vector3(0f, 0f, -7.7f)),
        new(WaymarkSlot.B, new Vector3(18.2f, 0f, -6.2f)),
        new(WaymarkSlot.C, new Vector3(-6.8f, 0f, 17.7f)),
        new(WaymarkSlot.One, new Vector3(-8.4f, 0f, -4.5f)),
        new(WaymarkSlot.Two, new Vector3(8.8f, 0f, -4.4f)),
        new(WaymarkSlot.Three, new Vector3(0f, 0f, 9.9f)),
        new(WaymarkSlot.Four, new Vector3(0f, 0f, 0f)),
    ];

    public static class BNpcBaseId
    {
        public const uint Twintania = 0x1FDF;
        public const uint Oviform = 0x1FE0;
        public const uint Helper = 0x18D6;
    }

    public static class BNpcNameId
    {
        public const uint Twintania = 1482;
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
    }

    public static class StatusId
    {
        public const ushort SlashingResistanceDown = 1272;
        public const ushort ManaHypersensitivity = 1434;
    }

    public static class LockonId
    {
        public const uint Fireball = 117;
        public const uint Generate = 118;
    }

    public static class EObjId
    {
        public const uint Twister = 0x1E8910;
        public const uint LiquidHell = 0x1E88FE;
        public const uint Neurolink = 0x1E88FF;
    }
}
