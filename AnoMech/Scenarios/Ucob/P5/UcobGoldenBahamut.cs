using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Party;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.Ucob.UcobConstants;

namespace AnoMech.Scenarios.Ucob.P5;

public sealed class UcobGoldenBahamut(UcobStage stage)
{
    // UNVERIFIED: how far from his tank he stops.
    private const float FollowDistance = 6f;

    private SimEnemy? model;
    private PartyRole tank;
    private PartyRole stackedOn;

    public void Appear(Vector2 facing)
        => model = stage.Spawn(BNpcBaseId.BahamutPrime, BNpcNameId.BahamutPrime, Vector2.Zero, facing, targetable: true, EnemyListMode.Always);

    public void TurnGolden() => model?.AddStatusParam(StatusId.LohsDaih, GoldenBahamut);

    public void Chase(PartyRole role)
    {
        tank = role;
        model?.SetTarget(stage.Member(role), stopDistance: FollowDistance);
    }

    // On the first living player of `order`.
    public void CastMornAfah(IReadOnlyList<PartyRole> order)
    {
        stackedOn = order.FirstOrDefault(role => stage.At(role) != null);
        model?.Cast(ActionId.MornAfah, castSeconds: 6f, targetId: stage.Member(stackedOn)?.GameObjectId);
    }

    // The guide: it takes everyone who is still alive.
    public void LandMornAfah()
    {
        var positions = stage.Positions();
        if (positions[(int)stackedOn] is not { } at) return;
        stage.Kill(P3.UcobP3Rules.StackVictims(positions, at, UcobP5Rules.MornRadius, UcobRules.Living(positions).Count()), "無盡頓悟有人沒進來分攤");
    }

    public void CastAkhMorn()
    {
        if (stage.Member(tank) is not { } target) return;
        model?.Face(target);
        model?.Cast(ActionId.AkhMorn, castSeconds: 4f, targetId: target.GameObjectId);
    }

    public void LandAkhMorn() => stage.Kill(UcobP5Rules.AkhMornVictims(stage.Positions(), (int)tank), "死亡輪迴沒有分攤也沒有無敵，或不是坦克卻被掃到");

    public void HitAkhMorn()
    {
        if (stage.Member(tank) is not { } target || !target.IsAlive()) return;
        model?.Cast(ActionId.AkhMornHit, castSeconds: 0f, targetId: target.GameObjectId);
        LandAkhMorn();
    }

    public void CastExaflare() => model?.Cast(ActionId.Exaflare, castSeconds: 4f);

    public void CastEnrage() => model?.Cast(ActionId.MornAfahEnrage, castSeconds: 10f);
}
