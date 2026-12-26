using System;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;

namespace AnoMech.Scenarios.Ucob.P1;

internal static class UcobP1Moves
{
    // A null spot leaves that player where they are.
    public static IAiMove Everyone(Func<PartyRole, Vector2?> spot)
        => AiMove.Create(Enum.GetValues<PartyRole>().Select(spot).ToArray()).NaturalOrder();

    public static IAiMove Only(PartyRole role, Vector2 spot)
        => Everyone(other => other == role ? spot : null);
}
