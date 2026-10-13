using System;
using System.Collections.Generic;
using System.Linq;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Party;
using AnoMech.Helpers;

namespace AnoMech.Scenarios.Tea.P15LimitCut;

public sealed class TeaP15LimitCutState
{
    private readonly PartyRole[] order;

    public IReadOnlyList<PartyRole> Order => order;
    public HawkPattern Pattern { get; }

    public TeaP15LimitCutState(TeaP15LimitCutStateOverrides overrides, PartyRole playerRole)
    {
        order = Enum.GetValues<PartyRole>().Shuffle().ToArray();
        if (overrides.PlayerNumber is { } number and >= 1 and <= 8)
        {
            var current = Array.IndexOf(order, playerRole);
            (order[current], order[number - 1]) = (order[number - 1], order[current]);
        }
        Pattern = overrides.Pattern ?? (HawkPattern)SimRandom.Current.Next(4);
    }

    public int NumberOf(PartyRole role) => Array.IndexOf(order, role) + 1;
}
