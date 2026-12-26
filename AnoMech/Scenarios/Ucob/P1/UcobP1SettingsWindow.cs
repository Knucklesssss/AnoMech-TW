using System.Collections.Generic;
using System.Linq;
using AnoMech.Core.Game.Party;
using Dalamud.Bindings.ImGui;

namespace AnoMech.Scenarios.Ucob.P1;

// One window's choices serve all three parts of P1, so the far baiter is picked once.
public sealed class UcobP1SettingsWindow
{
    public static readonly UcobP1SettingsWindow Shared = new();

    // The guide plays three healers; H3 takes the caster slot.
    private static readonly (string Label, PartyRole Role)[] Party =
    [
        ("ST", PartyRole.OffTank),
        ("H1", PartyRole.RegenHealer), ("H2", PartyRole.ShieldHealer), ("H3", PartyRole.CasterDps),
        ("D1", PartyRole.MeleeDpsA), ("D2", PartyRole.MeleeDpsB), ("D3", PartyRole.PhysRangedDps),
    ];

    public UcobP1StateOverrides Overrides { get; } = new();

    public void Draw(bool fireball = false, bool orbs = false, bool hell = false)
    {
        if (!SettingsGrid.Begin("##ucobp1")) return;

        SettingsGrid.Row("遠端引導者（不分攤火球）：");
        Overrides.FarBaiter = Pick("baiter", Party.Skip(1), Overrides.FarBaiter, random: false);
        if (fireball)
        {
            SettingsGrid.Row("火球點名：");
            Overrides.FireballTarget = Pick("fireball", Party.Skip(1), Overrides.FireballTarget);
        }
        if (orbs)
        {
            SettingsGrid.Row("黑球點名：");
            Overrides.OrbTarget = Pick("orb", Party.TakeLast(3), Overrides.OrbTarget);
        }
        if (hell)
        {
            SettingsGrid.Row("隨機液體地獄：");
            Overrides.HellTarget = Pick("hell", Party, Overrides.HellTarget);
        }
        SettingsGrid.End();
    }

    private static PartyRole? Pick(string id, IEnumerable<(string Label, PartyRole Role)> options, PartyRole? current, bool random = true)
    {
        if (random && ImGui.RadioButton($"隨機##ucobp1{id}", current == null)) current = null;
        var first = !random;
        foreach (var (label, role) in options)
        {
            if (!first) ImGui.SameLine();
            first = false;
            if (ImGui.RadioButton($"{label}##ucobp1{id}", current == role)) current = role;
        }
        return current;
    }
}
