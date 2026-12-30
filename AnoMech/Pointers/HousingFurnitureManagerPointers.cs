using Dalamud.Utility.Signatures;
using FFXIVClientStructs.FFXIV.Client.Game;

namespace AnoMech.Pointers;

internal unsafe class HousingFurnitureManagerPointers
{
    // Removes every piece of furniture and stops the house from building them. The client calls it when a cutscene watched
    // in a house loads another map. Read off the TC binary, where the pattern occurs once.
    [Signature("48 89 5C 24 20 57 48 83 EC 20 48 8B 99 40 89 00 00 48 8B F9 48 3B 99 48 89 00 00", UseFlags = SignatureUseFlags.Pointer, ScanType = ScanType.Text, Fallibility = Fallibility.Fallible)]
    public static RemoveObjectsDelegate RemoveObjects { get; private set; } = null!;

    public delegate void RemoveObjectsDelegate(HousingFurnitureManager* thisPtr);

    public static void Initialize()
    {
        Plugin.GameInterop.InitializeFromAttributes(new HousingFurnitureManagerPointers());
    }
}
