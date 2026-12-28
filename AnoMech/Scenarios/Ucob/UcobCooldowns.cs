using System;
using System.Collections.Generic;
using System.Linq;
using AnoMech.Core.Combat;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Party;
using AnoMech.Core.SimObjects;
using AnoMech.Scenarios.Top.P6AlphaOmega;

namespace AnoMech.Scenarios.Ucob;

// The answers a player has to press a button for: the tank limit break, knockback immunity and a tank's invulnerability.
public sealed class UcobCooldowns(UcobStage stage)
{
    private const ushort ArmsLength = 1209;
    private const ushort Surecast = 160;
    private const float ImmunitySeconds = 6f;

    private float now;
    private float tankLbAt = float.NegativeInfinity;

    // A press works on the presser's own machine before the host hears of it, so while there is a bar to press
    // a guest leaves what it decides to the host.
    public bool TankLbUp => (MultiplayerContext.IsClient && stage.World.LimitBreaks != null)
        || TopP6LimitBreakRules.IsTankLbActive(tankLbAt, now);

    public void Tick(float delta) => now += delta;

    // The host tells the room why, as no guest can.
    public void KillUnlessShielded(IEnumerable<int> victims, string cause)
    {
        var hit = victims.ToList();
        if (TankLbUp || hit.Count == 0) return;
        stage.Kill(hit, cause);
        if (stage.World.LimitBreaks != null) MultiplayerContext.RunFailed?.Invoke(cause);
    }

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
    // Any player's, not just this machine's: a bot's press is worked out on every machine and has to come out alike.
    public void BotPressesTankLb(PartyRole tank, PartyRole? busy = null)
    {
        if (!Enum.GetValues<PartyRole>().Any(role => role.IsTank() && role != busy && IsPlayers(role)))
            TopP6FullAi.StartLimitBreak(stage.World, tank, null);
    }

    private bool IsPlayers(PartyRole role) => role == stage.World.Party.PlayerRole || MultiplayerContext.IsHumanControlled((int)role);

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
