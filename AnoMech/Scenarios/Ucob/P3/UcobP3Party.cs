using System.Numerics;
using AnoMech.Core.Game.Party;
using static AnoMech.Scenarios.Ucob.UcobMoves;

namespace AnoMech.Scenarios.Ucob.P3;

// Where the party stands while there is no trio to solve. X is east, Y is south.
public static class UcobP3Party
{
    // Bahamut faces his tank in the north.
    public static Vector2 BeforeTrio(PartyRole role) => role == PartyRole.MainTank ? new Vector2(0f, -4.5f) : Group(new Vector2(0f, 2.5f), role);
}
