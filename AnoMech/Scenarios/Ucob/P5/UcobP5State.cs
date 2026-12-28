using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Party;
using AnoMech.Helpers;
using static AnoMech.Scenarios.Ucob.UcobRules;

namespace AnoMech.Scenarios.Ucob.P5;

// One set of exaflares: six lanes side by side that roll the same way and go up two at a time. A lane is named by
// how far it lies from the middle one's line. Heading is in Polar's degrees.
public sealed class UcobFlares(float heading, IReadOnlyList<float> order)
{
    public const int Pairs = 3;
    public const int Bursts = 6;
    public static readonly float[] Lanes = [-20f, -12f, -4f, 4f, 12f, 20f];

    private const float StartsBack = 20f;
    private const float Advance = 8f;

    public Vector2 Travel { get; } = Polar(1f, heading);

    public IReadOnlyList<float> Pair(int index) => [order[index * 2], order[index * 2 + 1]];

    public Vector2 Spot(float lane, float along) => Travel * along + new Vector2(Travel.Y, -Travel.X) * lane;

    public Vector2 Burst(float lane, int step) => Spot(lane, Advance * step - StartsBack);
}

// Draw order is fixed so every machine in a multiplayer run rolls the same fight.
public sealed class UcobP5State
{
    // One set for each of the first four rounds.
    public IReadOnlyList<UcobFlares> Flares { get; }
    // Whom each Morn Afah goes for; the next in line if that player is dead.
    public IReadOnlyList<IReadOnlyList<PartyRole>> Stacks { get; }
    public bool Tuuf { get; }
    // The second Akh Morn and the third are for one invulnerable tank each; the first and the last are shared.
    public PartyRole SecondBuster => Tuuf ? PartyRole.MainTank : PartyRole.OffTank;
    public PartyRole ThirdBuster => Tuuf ? PartyRole.OffTank : PartyRole.MainTank;

    public UcobP5State(UcobOverrides overrides, UcobStrat strat = UcobStrat.Minto)
    {
        Tuuf = strat == UcobStrat.Tuuf;
        var everyone = Enum.GetValues<PartyRole>();
        Flares = Enumerable.Range(0, 4)
            .Select(_ => new UcobFlares(45f * SimRandom.Current.Next(8), UcobFlares.Lanes.Shuffle().ToArray())).ToArray();
        Stacks = Enumerable.Range(0, 5).Select(_ => overrides.Draw(everyone, 1).Union(everyone.Shuffle()).ToArray()).ToArray();
    }
}
