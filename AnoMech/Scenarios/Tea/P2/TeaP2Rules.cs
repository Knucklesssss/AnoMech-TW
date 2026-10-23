using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Party;

namespace AnoMech.Scenarios.Tea.P2;

public enum NisiColor { Alpha, Beta, Gamma, Delta }

public enum ChakramAxis { EastWest, NorthSouth, NortheastSouthwest, NorthwestSoutheast }

public sealed record ContactOutcome(IReadOnlyList<(int Receiver, NisiColor Color)> Copies, IReadOnlyList<int> Deaths);

// Times are scenario seconds from tools/parser.py --code over the user's cleared pull 13
// (log Archive-20260414…, window 1:33-2:31); the scenario repeats them as literals.
// Shapes from BossMod TEAEnums; the contact radius is bounded by the logs (spec).
public static class TeaP2Rules
{
    public const float JKick = 1.69f;
    public const float NisiApplied = 17.64f;
    public const float LinkUpApplied = 23.80f;
    public const float ChakramSpawn = 23.57f;
    public const float ChakramCastStart = 25.90f;
    public const float ChakramResolve = 31.60f;
    public const float HawkSnapshot = 30.67f;
    public const float HawkCastStart = 31.22f;
    public const float HawkResolve = 35.92f;
    public const float PhotonHit = 38.50f;
    public const float SpinCastStart = 45.34f;
    public const float SpinResolve = 48.04f;
    public const float StackResolve = 52.85f;
    public const float StackPass = 53.52f;
    public const float SegmentEnd = 57.0f;

    public const float ContactRadius = 1.5f;
    public const float HawkRadius = 10f;
    public const float ChakramSpawnRadius = 21.5f;
    public const float ChakramLength = 73f;
    public const float ChakramHalfWidth = 3f;
    public const float SpinLength = 10f;
    public const float SpinHalfAngle = MathF.PI / 4f;
    public const float StackRadius = 8f;
    public const int WaterMinimum = 3;
    public const int LightningMinimum = 2;
    public const float NisiSeconds = 36f;
    public const float CompressedSeconds = 29f;
    public const float ResistanceSeconds = 31f;

    // 190 of 203 logged spin crushers: the off-tank parks the chaser here facing the south wall.
    public static readonly Vector2 ChaserSpinPosition = new(0.7f, 10.7f);
    public const float ChaserSpinRotation = 0f;

    public static Vector2 ChakramPosition(int spot)
    {
        var angle = spot * MathF.PI / 4f;
        return new Vector2(MathF.Sin(angle) * ChakramSpawnRadius, -MathF.Cos(angle) * ChakramSpawnRadius);
    }

    public static ChakramAxis AxisOf(int spot) => (spot % 4) switch
    {
        0 => ChakramAxis.NorthSouth,
        1 => ChakramAxis.NortheastSouthwest,
        2 => ChakramAxis.EastWest,
        _ => ChakramAxis.NorthwestSoutheast,
    };

    public static PartyRole PartnerOf(PartyRole role) => role switch
    {
        PartyRole.MainTank => PartyRole.MeleeDpsA,
        PartyRole.MeleeDpsA => PartyRole.MainTank,
        PartyRole.OffTank => PartyRole.MeleeDpsB,
        PartyRole.MeleeDpsB => PartyRole.OffTank,
        PartyRole.RegenHealer => PartyRole.PhysRangedDps,
        PartyRole.PhysRangedDps => PartyRole.RegenHealer,
        PartyRole.ShieldHealer => PartyRole.CasterDps,
        PartyRole.CasterDps => PartyRole.ShieldHealer,
        _ => throw new ArgumentOutOfRangeException(nameof(role)),
    };

    public static bool InsideHawk(Vector2 center, Vector2 point) => Vector2.Distance(center, point) < HawkRadius;

    public static bool InsideChakram(Vector2 origin, float rotation, Vector2 point)
    {
        var offset = point - origin;
        var forward = Forward(rotation);
        var along = Vector2.Dot(offset, forward);
        var across = Vector2.Dot(offset, new Vector2(forward.Y, -forward.X));
        return along is >= 0f and <= ChakramLength && MathF.Abs(across) <= ChakramHalfWidth;
    }

    public static bool InsideSpin(Vector2 origin, float rotation, Vector2 point)
    {
        var offset = point - origin;
        var length = offset.Length();
        if (length > SpinLength) return false;
        if (length < 1e-4f) return true;
        return Vector2.Dot(offset / length, Forward(rotation)) >= MathF.Cos(SpinHalfAngle);
    }

    public static IReadOnlyList<int> Sharers(IReadOnlyList<Vector2?> positions, int holder)
    {
        if (positions[holder] is not { } at) return [];
        return Enumerable.Range(0, positions.Count)
            .Where(i => i != holder && positions[i] is { } p && Vector2.Distance(p, at) <= StackRadius)
            .ToArray();
    }

    public static IReadOnlyList<int> WaterVictims(IReadOnlyList<Vector2?> positions, int holder, IReadOnlyList<bool> waterResist)
        => StackVictims(positions, holder, waterResist, WaterMinimum);

    // More than two on lightning is not lethal in the logs (spec), so only a short stack kills.
    public static IReadOnlyList<int> LightningVictims(IReadOnlyList<Vector2?> positions, int holder, IReadOnlyList<bool> lightningResist)
        => StackVictims(positions, holder, lightningResist, LightningMinimum);

    public static bool HolderDeadWipes(IReadOnlyList<Vector2?> positions, int holder) => positions[holder] == null;

    // The lightning pair is the two healers in sep改, so a healer sharer takes it before a passer-by.
    public static int NextLightningHolder(IReadOnlyList<int> takers)
        => takers.Where(i => (PartyRole)i is PartyRole.RegenHealer or PartyRole.ShieldHealer).DefaultIfEmpty(takers.Count > 0 ? takers[0] : -1).First();

    // touching holds the pairs already in contact: a touch resolves only on the frame it starts. A pair
    // held together (godmode keeps clashing colours alive) resolves once, and a holder whose nisi expires
    // beside a same-colour holder is not re-copied (66 of 67 logged expiries, none regained).
    public static ContactOutcome ResolveContacts(IReadOnlyList<Vector2?> positions, IReadOnlyList<NisiColor?> colors, ISet<(int, int)>? touching = null)
    {
        var copies = new List<(int, NisiColor)>();
        var deaths = new HashSet<int>();
        for (var a = 0; a < positions.Count; a++)
        for (var b = a + 1; b < positions.Count; b++)
        {
            if (positions[a] is not { } pa || positions[b] is not { } pb || Vector2.Distance(pa, pb) > ContactRadius)
            {
                touching?.Remove((a, b));
                continue;
            }
            if (touching?.Add((a, b)) == false) continue;
            switch (colors[a], colors[b])
            {
                case ({ } ca, { } cb) when ca != cb:
                    deaths.Add(a);
                    deaths.Add(b);
                    break;
                case ({ } ca, null):
                    copies.Add((b, ca));
                    break;
                case (null, { } cb):
                    copies.Add((a, cb));
                    break;
            }
        }
        return new ContactOutcome(copies, deaths.Order().ToArray());
    }

    private static IReadOnlyList<int> StackVictims(IReadOnlyList<Vector2?> positions, int holder, IReadOnlyList<bool> resist, int minimum)
    {
        if (positions[holder] == null) return [];
        var inside = Sharers(positions, holder).Append(holder).ToArray();
        if (inside.Length < minimum) return inside.Order().ToArray();
        return inside.Where(i => resist[i]).Order().ToArray();
    }

    private static Vector2 Forward(float rotation) => new(MathF.Sin(rotation), MathF.Cos(rotation));
}
