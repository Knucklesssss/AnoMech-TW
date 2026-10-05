using System;
using FFXIVClientStructs.FFXIV.Client.LayoutEngine;
using FFXIVClientStructs.FFXIV.Client.LayoutEngine.Group;

namespace AnoMech.Core.Map;

// Look up SharedGroup ILayoutInstances baked into the active zone's LGB layout.
// EObj scenery (arena tiles, telegraph markers, Exit portal, etc.) is loaded by
// the engine at zone-init as SharedGroupLayoutInstances under
// LayoutWorld.ActiveLayout->Layers->Instances. We never allocate these — we
// look up the engine's existing instances and drive their state.
internal static unsafe class LayoutQuery
{
    // Walks every SharedGroup instance in the active layout. Visitor is
    // invoked with a non-null pointer for each. Returns the visit count.
    public static int EnumerateAll(Action<nint> visitor)
    {
        var lw = LayoutWorld.Instance();
        if (lw == null || lw->ActiveLayout == null) return 0;

        int count = 0;
        foreach (var layerKv in lw->ActiveLayout->Layers)
        {
            var layer = layerKv.Item2.Value;
            if (layer == null) continue;
            foreach (var instKv in layer->Instances)
            {
                var inst = instKv.Item2.Value;
                if (inst == null) continue;
                if (inst->Id.Type != InstanceType.SharedGroup) continue;
                visitor((nint)inst);
                count++;
            }
        }
        return count;
    }

    // Returns the .sgb path stored on the SharedGroup's ResourceHandle, or null
    // if the handle / name isn't yet populated (zone-load is async — caller
    // retries each frame as MapController does for the barrier-drop helper).
    public static string? GetSgbPath(SharedGroupLayoutInstance* sg)
    {
        if (sg == null) return null;
        var rh = sg->ResourceHandle;
        if (rh == null) return null;
        return rh->FileName.ToString();
    }
}
