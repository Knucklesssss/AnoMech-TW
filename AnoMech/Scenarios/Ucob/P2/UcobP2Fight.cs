using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Party;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.Ucob.UcobConstants;
using static AnoMech.Scenarios.Ucob.UcobRules;
using Rules = AnoMech.Scenarios.Ucob.P2.UcobP2Rules;

namespace AnoMech.Scenarios.Ucob.P2;

// Nael's side of P2: Heavensfall, her lines and tankbusters, the dives and Seventh Umbral Era.
public sealed class UcobP2Fight
{
    private readonly UcobP2State state;
    private readonly UcobStage stage;
    private readonly UcobPuddles hypernova;
    private SimEnemy? bahamut;

    public UcobNael Nael { get; }
    public UcobP2Dragons Dragons { get; }
    public UcobCooldowns Cooldowns { get; }

    public UcobP2Fight(SimWorld world, UcobP2State state)
    {
        this.state = state;
        stage = new UcobStage(world);
        hypernova = new UcobPuddles(stage, UcobPuddleKind.Hypernova);
        Cooldowns = new UcobCooldowns(stage);
        Dragons = new UcobP2Dragons(stage, Cooldowns, state);
        Nael = new UcobNael(stage, () => state.CurrentTank) { Shielded = () => Cooldowns.TankLbUp };
    }

    // Run at 0s, not in the scenario's Run: entering the zone teleports the player to the spawn point after it.
    public void Begin(Func<PartyRole, Vector2> spot, Vector2? nael)
    {
        stage.Place(spot, facing: Vector2.Zero);
        var here = nael != null;
        Nael.Appear(nael ?? Vector2.Zero, spot(state.CurrentTank), targetable: here, visible: here);
        if (here) Nael.ChaseTank();
    }

    public void Tick(float delta)
    {
        var positions = stage.Positions();
        stage.Tick(delta);
        Cooldowns.Tick(delta);
        hypernova.Tick(delta, positions);
        Dragons.Tick(delta, positions);
        state.Nael = Nael.At;
    }

    public void Heavensfall()
    {
        stage.CastFrom(Vector2.Zero, UcobP2Layout.Three, ActionId.HeavensfallHit);
        stage.KnockEveryoneBack(Rules.KnockbackFromCenter);
    }

    public void CastCones(int wave)
    {
        foreach (var direction in Rules.ConeDirections(wave)) stage.CastFrom(Vector2.Zero, direction, ActionId.ThermalBurst, seconds: 3f);
    }

    public void LandCones(int wave) => stage.Kill(Rules.ConeVictims(stage.Positions(), wave), "被熱離子爆發的扇形掃到");

    public void DropStreams(int half)
    {
        var targets = state.StreamOrder.Skip(half * 4).Take(4).ToArray();
        foreach (var role in targets) Nael.DropMeteor(role);
        stage.Kill(Overlapped(stage.Positions(), targets.Select(role => (int)role), Rules.StreamRadius), "隕石流沒有散開");
    }

    // She dives onto her tank and stays.
    public void LandLunarDive()
    {
        Nael.Model?.SetVisible(true);
        Nael.Do(UcobNaelMove.DalamudDive, []);
    }

    public void JoinTheFight()
    {
        Nael.Model?.SetTargetable(true);
        Nael.ChaseTank();
    }

    public void CastFavor() => Nael.Model?.Cast(ActionId.BahamutsFavor, castSeconds: 3f);

    public void Say(int quote) => Nael.Say(state.Quotes[quote]);

    public void Do(int quote, int step)
    {
        Nael.Do(state.Quotes[quote].Moves[step], state.QuoteTargets[quote]);
        if (step == state.Quotes[quote].Moves.Length - 1) Nael.ChaseTank();
    }

    public void MainTankTakesNael()
    {
        if (stage.At(PartyRole.MainTank) != null) state.CurrentTank = PartyRole.MainTank;
        Nael.ChaseTank();
    }

    // Taunting is not simulated: she turns to the other tank on her own.
    public void LandRavensbeak()
    {
        stage.Member(state.CurrentTank)?.AddStatus(StatusId.PiercingResistanceDown, 60f);
        var other = state.CurrentTank == PartyRole.MainTank ? PartyRole.OffTank : PartyRole.MainTank;
        if (stage.At(other) != null) state.CurrentTank = other;
        Nael.ChaseTank();
    }

    public void DropHypernova(int diver)
    {
        if (stage.At(state.Divers[diver]) is not { } at) return;
        Nael.Model?.Cast(ActionId.Hypernova, targetLocation: UcobStage.Flat3(at), castSeconds: 0f);
        hypernova.Drop(at);
    }

    public void SeventhUmbralEra()
    {
        stage.CastFrom(Vector2.Zero, UcobP2Layout.Three, ActionId.SeventhUmbralEra);
        stage.KnockEveryoneBack(Rules.KnockbackFromCenter);
    }

    public void CalamitousFlame() => stage.CastFrom(Vector2.Zero, UcobP2Layout.Three, ActionId.CalamitousFlame);

    public void CalamitousBlaze()
    {
        stage.CastFrom(Vector2.Zero, UcobP2Layout.Three, ActionId.CalamitousBlaze);
        if (!Cooldowns.TankLbUp) stage.Kill(Living(stage.Positions()), "靈災之焰落下時沒有坦克極限技");
    }

    public void BahamutLands()
    {
        bahamut = stage.Spawn(BNpcBaseId.BahamutPrime, BNpcNameId.BahamutPrime, Vector2.Zero, UcobP2Layout.Three, targetable: true, EnemyListMode.Always);
        bahamut?.SetTarget(stage.Member(state.CurrentTank), follow: false);
    }
}
