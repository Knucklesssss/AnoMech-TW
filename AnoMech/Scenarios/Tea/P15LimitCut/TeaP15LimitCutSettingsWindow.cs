using Dalamud.Bindings.ImGui;

namespace AnoMech.Scenarios.Tea.P15LimitCut;

public sealed class TeaP15LimitCutSettingsWindow
{
    private static readonly (string Label, HawkPattern? Pattern)[] Patterns =
    [
        ("隨機", null), ("北", HawkPattern.North), ("東北", HawkPattern.NorthEast),
        ("西", HawkPattern.West), ("西北", HawkPattern.NorthWest),
    ];

    public TeaP15LimitCutStateOverrides Overrides { get; } = new();

    public void Draw()
    {
        if (ImGui.Button("自動##teap15reset"))
        {
            Overrides.PlayerNumber = null;
            Overrides.Pattern = null;
        }
        if (!SettingsGrid.Begin("##teap15")) return;
        DrawPlayerNumber();
        DrawPattern();
        SettingsGrid.End();
    }

    private void DrawPlayerNumber()
    {
        SettingsGrid.Row("我的號碼：");
        for (var number = 0; number <= 8; number++)
        {
            if (number > 0) ImGui.SameLine();
            int? value = number == 0 ? null : number;
            var label = number == 0 ? "隨機" : number.ToString();
            if (ImGui.RadioButton($"{label}##teap15num", Overrides.PlayerNumber == value))
                Overrides.PlayerNumber = value;
        }
    }

    private void DrawPattern()
    {
        SettingsGrid.Row("鷹式破壞砲第一組：");
        for (var i = 0; i < Patterns.Length; i++)
        {
            if (i > 0) ImGui.SameLine();
            if (ImGui.RadioButton($"{Patterns[i].Label}##teap15hawk", Overrides.Pattern == Patterns[i].Pattern))
                Overrides.Pattern = Patterns[i].Pattern;
        }
    }
}
