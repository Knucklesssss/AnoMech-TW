using AnoMech.Scenarios.Ucob.P1;

namespace AnoMech.Scenarios.Ucob;

// One window's choices serve every scenario from P2 to P5.
public sealed class UcobSettingsWindow
{
    public static readonly UcobSettingsWindow Shared = new();

    public UcobOverrides Overrides { get; } = new();

    public void Draw()
    {
        if (!SettingsGrid.Begin("##ucob")) return;
        SettingsGrid.Row("優先點名：");
        Overrides.Preferred = UcobP1SettingsWindow.Pick("preferred", UcobP1SettingsWindow.Party, Overrides.Preferred);
        SettingsGrid.End();
    }
}
