using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Party;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.Ucob.UcobConstants;
using static AnoMech.Scenarios.Ucob.UcobRules;
using static AnoMech.Scenarios.Ucob.UcobStage;

namespace AnoMech.Scenarios.Ucob;

public enum UcobNaelMove { LunarDynamo, IronChariot, ThermionicBeam, RavenDive, MeteorStream, DalamudDive }

// A line she says (NpcYell row) and the moves it announces, in order.
public sealed record UcobQuote(uint Yell, params UcobNaelMove[] Moves)
{
    public static readonly UcobQuote[] DynamoFirst =
        [new(6492, UcobNaelMove.LunarDynamo, UcobNaelMove.IronChariot), new(6493, UcobNaelMove.LunarDynamo, UcobNaelMove.ThermionicBeam)];
    public static readonly UcobQuote[] BeamFirst =
        [new(6494, UcobNaelMove.ThermionicBeam, UcobNaelMove.IronChariot), new(6495, UcobNaelMove.ThermionicBeam, UcobNaelMove.LunarDynamo)];
    public static readonly UcobQuote[] DiveFirst =
        [new(6496, UcobNaelMove.RavenDive, UcobNaelMove.IronChariot), new(6497, UcobNaelMove.RavenDive, UcobNaelMove.LunarDynamo)];
    public static readonly UcobQuote[] StarsFirst =
        [new(6500, UcobNaelMove.MeteorStream, UcobNaelMove.DalamudDive), new(6501, UcobNaelMove.DalamudDive, UcobNaelMove.ThermionicBeam)];
    public static readonly UcobQuote[] StarsLast =
        [new(6502, UcobNaelMove.RavenDive, UcobNaelMove.LunarDynamo, UcobNaelMove.MeteorStream),
         new(6503, UcobNaelMove.LunarDynamo, UcobNaelMove.RavenDive, UcobNaelMove.MeteorStream)];
    public static readonly UcobQuote[] Triples =
        [new(6504, UcobNaelMove.IronChariot, UcobNaelMove.ThermionicBeam, UcobNaelMove.RavenDive),
         new(6505, UcobNaelMove.IronChariot, UcobNaelMove.RavenDive, UcobNaelMove.ThermionicBeam),
         new(6506, UcobNaelMove.LunarDynamo, UcobNaelMove.RavenDive, UcobNaelMove.ThermionicBeam),
         new(6507, UcobNaelMove.LunarDynamo, UcobNaelMove.IronChariot, UcobNaelMove.RavenDive)];
}

// Nael and the six moves her lines announce. She stands still from a line until its last move.
public sealed class UcobNael(UcobStage stage, Func<PartyRole> tank)
{
    public const float DynamoSafe = 6f;
    public const float DynamoReach = 22f;
    public const float ChariotRadius = 8.55f;
    public const float BeamRadius = 4f;
    // UNVERIFIED: how many it takes to live through the beam.
    public const int BeamSharers = 6;
    public const float RavenRadius = 3f;
    public const float StreamRadius = 4f;
    public const float DalamudRadius = 5f;
    public const float FollowDistance = 4.5f;

    private readonly Dictionary<UcobNaelMove, string> causes = new()
    {
        [UcobNaelMove.LunarDynamo] = "月環時離奈爾太遠",
        [UcobNaelMove.IronChariot] = "鋼鐵時離奈爾太近",
        [UcobNaelMove.ThermionicBeam] = "熱離子光束分攤人數不足",
        [UcobNaelMove.RavenDive] = "被落在旁人身上的凶鳥衝撞飛",
        [UcobNaelMove.MeteorStream] = "隕石流沒有散開",
        [UcobNaelMove.DalamudDive] = "站在月華衝的坦克旁邊",
    };

    public SimEnemy? Model { get; private set; }
    public Vector2 At => Model == null ? Vector2.Zero : Flat2(Model.Position);
    // Where a tank limit break swallows her hits, that decides.
    public Action<IEnumerable<int>, string> Kill { get; init; } = stage.Kill;

    // At 0s, out of sight if she only comes in later: her model has to be there by her first move.
    public void Appear(Vector2 at, Vector2 facing, bool targetable = true, bool visible = true)
    {
        Model = stage.Spawn(BNpcBaseId.Nael, BNpcNameId.Nael, at, facing, targetable, EnemyListMode.OnlyWhenVisible, visible);
        stage.Ready(BNpcBaseId.NaelGeminus, 8);
    }

    public void Leave()
    {
        Model?.Despawn();
        Model = null;
    }

    public void ChaseTank() => Model?.SetTarget(stage.Member(tank()), stopDistance: FollowDistance);

    public void Say(UcobQuote quote)
    {
        Model?.Follow();
        Model?.Yell(quote.Yell);
    }

    // The first living player of `order` is the one a single-target move goes for.
    public void Do(UcobNaelMove move, IReadOnlyList<PartyRole> order)
    {
        if (Model == null) return;
        var target = move == UcobNaelMove.DalamudDive ? tank() : order.FirstOrDefault(role => stage.At(role) != null);
        if (stage.At(target) is not { } onto) return;
        if (move == UcobNaelMove.MeteorStream)
            foreach (var role in Enum.GetValues<PartyRole>()) DropMeteor(role);
        else
            Model.Cast(ActionOf(move), targetLocation: move == UcobNaelMove.DalamudDive ? Flat3(onto) : null, castSeconds: 0f,
                targetId: stage.Member(target)?.GameObjectId);
        Kill(Victims(move, stage.Positions(), At, (int)target), causes[move]);
        if (move is UcobNaelMove.RavenDive or UcobNaelMove.DalamudDive)
            Model.SetPosition(new Placement(Flat3(onto), Facing(At, onto)));
    }

    // Her clones do it: whoever does is out of sight afterwards.
    public void DropMeteor(PartyRole target)
    {
        if (stage.At(target) is { } at)
            stage.CastFrom(At, at, ActionId.MeteorStream, onto: stage.Member(target), caster: BNpcBaseId.NaelGeminus);
    }

    public static List<int> Victims(UcobNaelMove move, Vector2?[] at, Vector2 nael, int target) => move switch
    {
        UcobNaelMove.LunarDynamo => Beyond(at, nael, DynamoSafe).Intersect(Within(at, nael, DynamoReach)).ToList(),
        UcobNaelMove.IronChariot => Within(at, nael, ChariotRadius),
        UcobNaelMove.ThermionicBeam => Within(at, at[target]!.Value, BeamRadius) is { Count: < BeamSharers } few ? few : [],
        UcobNaelMove.RavenDive => Overlapped(at, [target], RavenRadius),
        UcobNaelMove.MeteorStream => Overlapped(at, Living(at), StreamRadius),
        _ => Overlapped(at, [target], DalamudRadius),
    };

    public void Claw()
    {
        if (stage.Member(tank()) is not { } target || Model == null || !target.IsAlive()) return;
        Model.Face(target);
        Model.Cast(ActionId.BahamutsClaw, castSeconds: 0f, targetId: target.GameObjectId);
    }

    public void CastRavensbeak() => Model?.Cast(ActionId.Ravensbeak, castSeconds: 4f, targetId: stage.Member(tank())?.GameObjectId);

    public void CastMegaflare() => Model?.Cast(ActionId.Megaflare, castSeconds: 5f);

    private static uint ActionOf(UcobNaelMove move) => move switch
    {
        UcobNaelMove.LunarDynamo => ActionId.LunarDynamo,
        UcobNaelMove.IronChariot => ActionId.IronChariot,
        UcobNaelMove.ThermionicBeam => ActionId.ThermionicBeam,
        UcobNaelMove.RavenDive => ActionId.RavenDive,
        _ => ActionId.DalamudDive,
    };
}
