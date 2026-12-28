using System.Collections.Generic;
using System.Linq;
using AnoMech.Core.Game.Party;
using AnoMech.Helpers;

namespace AnoMech.Scenarios.Ucob;

// P2 to P5 draw most of their targets at random; Preferred is drawn first wherever it is eligible.
public sealed class UcobOverrides
{
    public PartyRole? Preferred { get; set; }

    public PartyRole[] Draw(IEnumerable<PartyRole> pool, int count)
        => pool.Shuffle().OrderByDescending(role => role == Preferred).Take(count).Shuffle().ToArray();
}
