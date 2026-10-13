using System.Collections.Generic;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.SimObjects;

namespace AnoMech.Scenarios.Tea;

public sealed class TeaZone : IZone
{
    public static readonly TeaZone Instance = new();
    public static readonly Phase P15 = new(Instance, "P1.5", null, TeaConstants.Bgm);

    private string? cachedName;
    public string Name => cachedName ??= DutyName.ForTerritory(TerritoryId) ?? "The Epic of Alexander (Ultimate)";
    public uint TerritoryId => TeaConstants.TerritoryId;
    public Vector3 Origin => new(100f, 0f, 100f);
    public byte Level => TeaConstants.Level;
    public ushort ItemLevel => TeaConstants.ItemLevel;

    // 1211 places its marks off the first blast, so the scenario lays them down at runtime.
    public IReadOnlyList<WaymarkLayout> WaymarkPresets { get; } =
        [new WaymarkLayout("1211 巨集（開場後放置）", [])];

    public void Run(SimWorld world) => world.EnforceArenaBoundary(TeaConstants.ArenaRadius);
}
