using System.Collections.Generic;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.SimObjects;

namespace AnoMech.Scenarios.Ucob;

public sealed class UcobZone : IZone
{
    public static readonly UcobZone Instance = new();
    public static readonly Phase P1 = new(Instance, "P1", null, 0);
    public static readonly Phase P2 = new(Instance, "P2", null, 0);
    public static readonly Phase P3 = new(Instance, "P3", null, 0);
    public static readonly Phase P4 = new(Instance, "P4", null, 0);
    public static readonly Phase P5 = new(Instance, "P5", 32, 499);

    private string? cachedName;
    public string Name => cachedName ??= DutyName.ForTerritory(TerritoryId) ?? "The Unending Coil of Bahamut (Ultimate)";
    public uint TerritoryId => UcobConstants.TerritoryId;
    public Vector3 Origin => Vector3.Zero;
    public byte Level => UcobConstants.Level;
    public ushort ItemLevel => UcobConstants.ItemLevel;
    public bool ThirdHealer => true;

    public IReadOnlyList<WaymarkLayout> WaymarkPresets { get; } =
        [new WaymarkLayout("minto 標點", UcobConstants.GuideWaymarks), new WaymarkLayout("tuuf 標點", UcobConstants.TuufWaymarks)];

    public void Run(SimWorld world) => world.EnforceArenaBoundary(UcobConstants.ArenaRadius);
}
