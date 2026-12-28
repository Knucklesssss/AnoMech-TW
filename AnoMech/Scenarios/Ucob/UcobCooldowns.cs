using System;
using AnoMech.Core.Combat;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Party;
using AnoMech.Core.SimObjects;
using AnoMech.Scenarios.Top.P6AlphaOmega;

namespace AnoMech.Scenarios.Ucob;

// The answers a player has to press a button for: the tank limit break, knockback immunity and a tank's invulnerability.
// Native-bound, so the scenario tests run a stand-in.
public sealed class UcobCooldowns(UcobStage stage)
{
    private const ushort ArmsLength = 1209;
    private const ushort Surecast = 160;
    private const float ImmunitySeconds = 6f;

    private float now;
    private float tankLbAt = float.NegativeInfinity;

    public bool TankLbUp => TopP6LimitBreakRules.IsTankLbActive(tankLbAt, now);

    public void Tick(float delta) => now += delta;

    // Only around the moment it is needed: a live gauge pins the timeline to 1x speed.
    public void FillGauge()
    {
        EmptyGauge();
        stage.World.LimitBreaks = new PracticeLimitBreakRuntime(stage.World, (_, action, _, _) =>
        {
            if (TopP6LimitBreakRules.IsTankAction(action)) tankLbAt = now;
        });
    }

    public void EmptyGauge()
    {
        stage.World.LimitBreaks?.Dispose();
        stage.World.LimitBreaks = null;
    }

    // A player on a tank owns the button, unless that tank is busy; otherwise a bot tank presses it.
    // Standing still: a step during the cast breaks it off.
    public void BotPressesTankLb(PartyRole tank, PartyRole? busy = null)
    {
        var player = stage.World.Party.PlayerRole;
        if (!player.IsTank() || player == busy) TopP6FullAi.StartLimitBreak(stage.World, tank, null);
    }

    // The player's own is theirs to press where a run can see it: in local combat, and alone. Game.Kill honours both.
    public void TurnInvulnerable(PartyRole tank)
    {
        if (stage.Member(tank) is SimPlayer && !MultiplayerContext.InRun && stage.World.Combat is { Active: true }) return;
        stage.World.Party.GiveInvuln(tank);
    }

    public void BotsBrace()
    {
        foreach (var role in Enum.GetValues<PartyRole>())
            if (stage.Member(role) is SimPartyNpc npc && !MultiplayerContext.IsHumanControlled((int)role))
                npc.AddStatus(ArmsLength, ImmunitySeconds);
    }

    public bool Braced(PartyRole role) => Has(role, ArmsLength) || Has(role, Surecast);

    private bool Has(PartyRole role, ushort status)
        => stage.Member(role) is { } member &&
           (member.HasStatus(status) || (member is SimPlayer && stage.World.Combat?.HasJobStatus(status) == true));
}
