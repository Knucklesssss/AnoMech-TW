using FFXIVClientStructs.FFXIV.Client.LayoutEngine;
using FFXIVClientStructs.FFXIV.Client.LayoutEngine.Group;
using System.Numerics;

namespace AnoMech.Core.Map;

// Replays native DirectorUpdate events via the ProcessDirectorUpdate function
// (sig from ECommons/Hyperborea), and disables BG SharedGroup colliders that
// would otherwise lock the player into the spawn ring. Only works when an
// InstanceContentDirector exists — i.e. after ZoneSession.SetupInstanceContent
// has run for the zone. No disposal needed: we hold a delegate, not a hook.
internal static unsafe class DirectorFunctions
{
    // The duty pre-pull spawn barrier is a set of SharedGroup ILayoutInstances
    // (the engine's "prefab" container type, see SharedGroupLayoutInstance.cs).
    // In a real duty the server-driven Commence flow clears their collision; in
    // our fake instance we have to do it ourselves. Both steps are necessary:
    //   PrefabFlags2 & 0x8 is a marker bit ("colliders active"), and vfunc 37
    //   SetColliderActive(false) is the actual physics-world off-switch.
    //
    // Returns the count of SharedGroups deactivated. Zero is the normal early
    // return during async zone-load streaming; the caller retries each frame.
    internal static int DisableSpawnAreaColliders(Vector3 center, float radius)
    {
        var r2 = radius * radius;
        int disabled = 0;
        LayoutQuery.EnumerateAll(p =>
        {
            var sg = (SharedGroupLayoutInstance*)p;
            var pos = sg->Transform.Translation;
            var dx = pos.X - center.X;
            var dz = pos.Z - center.Z;
            if (dx * dx + dz * dz > r2) return;

            sg->PrefabFlags2 &= ~0x8u;
            ((ILayoutInstance*)p)->SetColliderActive(false);
            disabled++;
        });

        if (disabled > 0)
            Plugin.Log.Information($"[BarrierDrop] disabled {disabled} SharedGroups within r{radius} of ({center.X:F2},{center.Y:F2},{center.Z:F2})");
        return disabled;
    }
}
