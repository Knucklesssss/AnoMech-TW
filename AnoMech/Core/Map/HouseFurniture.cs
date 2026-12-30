using AnoMech.Pointers;
using FFXIVClientStructs.FFXIV.Client.Game;

namespace AnoMech.Core.Map;

// Furniture belongs to the house, not to its map, and a client-side zone load never tells the house it was left: every piece
// near the player stayed, model and collision, in the middle of the arena.
internal static unsafe class HouseFurniture
{
    private static bool taken;

    public static bool TakeAway()
    {
        var furniture = Manager();
        if (furniture == null || *State(furniture) == 0 || HousingFurnitureManagerPointers.RemoveObjects is not { } remove) return false;
        remove(furniture);
        return taken = true;
    }

    public static void PutBack()
    {
        var furniture = Manager();
        if (taken && furniture != null) *State(furniture) = 1;
        taken = false;
    }

    private static HousingFurnitureManager* Manager()
    {
        var housing = HousingManager.Instance();
        return housing == null ? null : housing->GetFurnitureManager();
    }

    // Not in the client structs: the field right behind the objects. At 0 the house builds nothing; the client sets 1 to have
    // all of it built, once the furniture list has arrived and when it comes back from a cutscene on another map.
    private static int* State(HousingFurnitureManager* furniture) => (int*)(&furniture->ObjectManager + 1);
}
