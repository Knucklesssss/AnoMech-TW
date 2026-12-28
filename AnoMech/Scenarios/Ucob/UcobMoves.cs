using System;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;

namespace AnoMech.Scenarios.Ucob;

internal static class UcobMoves
{
    // A null spot leaves that player where they are.
    public static IAiMove Everyone(Func<PartyRole, Vector2?> spot)
        => AiMove.Create(Enum.GetValues<PartyRole>().Select(spot).ToArray()).NaturalOrder();

    public static IAiMove Only(PartyRole role, Vector2 spot)
        => Everyone(other => other == role ? spot : null);

    // Everyone on one spot, a step apart.
    public static Vector2 Group(Vector2 center, PartyRole role, float radius = 0.9f)
        => center + UcobRules.Polar(radius, (int)role * 45f);
}
