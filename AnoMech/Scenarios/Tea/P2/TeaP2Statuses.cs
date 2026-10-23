using System;
using System.Linq;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.Tea.TeaConstants;

namespace AnoMech.Scenarios.Tea.P2;

internal static class TeaP2Statuses
{
    private static readonly NisiColor[] Colors = Enum.GetValues<NisiColor>();

    public static ushort Decree(NisiColor color) => color switch
    {
        NisiColor.Alpha => StatusId.FinalDecreeNisiAlpha,
        NisiColor.Beta => StatusId.FinalDecreeNisiBeta,
        NisiColor.Gamma => StatusId.FinalDecreeNisiGamma,
        _ => StatusId.FinalDecreeNisiDelta,
    };

    public static ushort Judgment(NisiColor color) => color switch
    {
        NisiColor.Alpha => StatusId.FinalJudgmentNisiAlpha,
        NisiColor.Beta => StatusId.FinalJudgmentNisiBeta,
        NisiColor.Gamma => StatusId.FinalJudgmentNisiGamma,
        _ => StatusId.FinalJudgmentNisiDelta,
    };

    public static NisiColor? DecreeOf(SimCharacter? member)
        => member == null ? null : Colors.Cast<NisiColor?>().FirstOrDefault(c => member.HasStatus(Decree(c!.Value)));
}
