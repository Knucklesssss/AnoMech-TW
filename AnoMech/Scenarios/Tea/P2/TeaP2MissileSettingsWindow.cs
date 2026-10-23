using AnoMech.Core.Game.Party;
using Dalamud.Bindings.ImGui;

namespace AnoMech.Scenarios.Tea.P2;

public sealed class TeaP2MissileSettingsWindow
{
    private static readonly (string Label, bool? Value)[] HolderGroups = [("隨機", null), ("T補", false), ("DPS", true)];
    private static readonly (string Label, PartyRole? Value)[] WaterDps =
        [("隨機", null), ("D1", PartyRole.MeleeDpsA), ("D3", PartyRole.PhysRangedDps), ("D4", PartyRole.CasterDps)];
    private static readonly (string Label, PartyRole? Value)[] LightningHealers = [("隨機", null), ("H1", PartyRole.RegenHealer), ("H2", PartyRole.ShieldHealer)];
    private static readonly (string Label, int? Value)[] EnumerationPairs =
        [("隨機", null), ("D1D2", 0), ("D1D3", 1), ("D1D4", 2), ("D2D3", 3), ("D2D4", 4), ("D3D4", 5)];
    private static readonly (string Label, PartyRole? Value)[] IceTanks = [("隨機", null), ("MT", PartyRole.MainTank), ("OT", PartyRole.OffTank)];

    public TeaP2MissileStateOverrides Overrides { get; } = new();

    public void Draw()
    {
        if (ImGui.Button("自動##teap2mreset"))
        {
            Overrides.HoldersAreDps = null;
            Overrides.WaterDps = null;
            Overrides.LightningHealer = null;
            Overrides.EnumerationPair = null;
            Overrides.IceTank = null;
        }
        if (!SettingsGrid.Begin("##teap2m")) return;
        Overrides.HoldersAreDps = Row("毒：", "holders", HolderGroups, Overrides.HoldersAreDps);
        Overrides.WaterDps = Row("水：", "water", WaterDps, Overrides.WaterDps);
        Overrides.LightningHealer = Row("雷：", "lightning", LightningHealers, Overrides.LightningHealer);
        Overrides.EnumerationPair = Row("計數：", "enumeration", EnumerationPairs, Overrides.EnumerationPair);
        Overrides.IceTank = Row("冰：", "ice", IceTanks, Overrides.IceTank);
        SettingsGrid.End();
    }

    private static T? Row<T>(string label, string id, (string Label, T? Value)[] options, T? current) where T : struct
    {
        SettingsGrid.Row(label);
        var chosen = current;
        for (var i = 0; i < options.Length; i++)
        {
            if (i > 0) ImGui.SameLine();
            if (ImGui.RadioButton($"{options[i].Label}##teap2m{id}", Equals(current, options[i].Value))) chosen = options[i].Value;
        }
        return chosen;
    }
}
