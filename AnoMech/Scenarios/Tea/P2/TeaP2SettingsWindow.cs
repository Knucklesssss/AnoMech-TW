using AnoMech.Core.Game.Party;
using Dalamud.Bindings.ImGui;

namespace AnoMech.Scenarios.Tea.P2;

public sealed class TeaP2SettingsWindow
{
    private static readonly (string Label, bool? Value)[] NisiGroups = [("隨機", null), ("DPS", true), ("T補", false)];
    private static readonly (string Label, PartyRole? Value)[] WaterHealers = [("隨機", null), ("H1", PartyRole.RegenHealer), ("H2", PartyRole.ShieldHealer)];
    private static readonly (string Label, PartyRole? Value)[] LightningDps =
    [
        ("隨機", null), ("D1", PartyRole.MeleeDpsA), ("D2", PartyRole.MeleeDpsB), ("D3", PartyRole.PhysRangedDps), ("D4", PartyRole.CasterDps),
    ];
    private static readonly (string Label, int? Value)[] ChakramSpots =
    [
        ("隨機", null), ("北", 0), ("東北", 1), ("東", 2), ("東南", 3), ("南", 4), ("西南", 5), ("西", 6), ("西北", 7),
    ];

    public TeaP2StateOverrides Overrides { get; } = new();

    public void Draw()
    {
        if (ImGui.Button("自動##teap2reset"))
        {
            Overrides.NisiOnDps = null;
            Overrides.WaterHealer = null;
            Overrides.LightningDps = null;
            Overrides.ChakramSpot = null;
        }
        if (!SettingsGrid.Begin("##teap2")) return;
        Overrides.NisiOnDps = Row("初始毒：", "nisi", NisiGroups, Overrides.NisiOnDps);
        Overrides.WaterHealer = Row("水：", "water", WaterHealers, Overrides.WaterHealer);
        Overrides.LightningDps = Row("雷：", "lightning", LightningDps, Overrides.LightningDps);
        Overrides.ChakramSpot = Row("戰輪：", "chakram", ChakramSpots, Overrides.ChakramSpot);
        SettingsGrid.End();
    }

    private static T? Row<T>(string label, string id, (string Label, T? Value)[] options, T? current) where T : struct
    {
        SettingsGrid.Row(label);
        var chosen = current;
        for (var i = 0; i < options.Length; i++)
        {
            if (i > 0) ImGui.SameLine();
            if (ImGui.RadioButton($"{options[i].Label}##teap2{id}", Equals(current, options[i].Value))) chosen = options[i].Value;
        }
        return chosen;
    }
}
