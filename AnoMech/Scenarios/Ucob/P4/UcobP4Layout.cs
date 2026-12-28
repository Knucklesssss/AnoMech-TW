using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Party;
using AnoMech.Scenarios.Ucob.P1;
using static AnoMech.Scenarios.Ucob.P1.UcobP1Arena;
using static AnoMech.Scenarios.Ucob.UcobRules;

namespace AnoMech.Scenarios.Ucob.P4;

// The three neurolinks of P1 still lie on markers 1 to 3 and both bosses are held in the north. Read off the
// guides (minto's P4 images 4 to 24, tuuf's adds_01 to adds_08). X is east, Y is south.
public static class UcobP4Layout
{
    public static readonly Vector2 TwintaniaAppears = new(-6.5f, -17f);
    public static readonly Vector2 NaelAppears = new(6.5f, -17f);

    // By PartyRole. The first belongs to whoever holds Nael, the second to whoever holds Twintania.
    private static readonly Vector2[] Starts =
        [new(-4.3f, -15.8f), new(3.8f, -15.8f), new(-15f, 1f), new(6.4f, 7.9f), new(-8.3f, -10f), new(7.4f, -9.9f), new(-6.7f, 7.4f), new(15.4f, 2f)];
    private static readonly Vector2[] Holds =
        [new(3f, -8.5f), new(0f, -15.8f), new(-5.5f, -3.5f), default, new(-8.5f, -10f), new(7.5f, -10f), new(3f, 1f), new(5f, -3.2f)];

    // From here on by the player's own role.
    private static readonly Vector2[] OutOfTheDynamo =
        [default, default, new(-19.5f, 1.5f), new(14.5f, 4.5f), default, default, new(-9.4f, 5.7f), new(19.5f, 1.5f)];
    private static readonly Vector2[] OutOfTheChariot =
        [new(-3.9f, -6.1f), new(2.6f, -6.1f), new(-18f, 0f), new(13.9f, 7.2f), new(-9.8f, -9.2f), new(9.5f, -7f), new(-8.8f, 5.9f), new(18f, 0f)];
    private static readonly Vector2[] Spread =
        [new(-2.6f, -5.7f), new(2.1f, -5.7f), new(0f, 0.8f), new(2.4f, 5.1f), new(-6.3f, -2.3f), new(5.8f, -2.1f), new(-2.4f, 5.1f), new(5.8f, 2.1f)];
    // The way each leaves the middle when the twisters come.
    private static readonly float[] Outward = [157.5f, -157.5f, 67.5f, -22.5f, 112.5f, -112.5f, 22.5f, -67.5f];

    // D3 lets the twister drop beside the neurolink, clear of the fire.
    private static readonly Vector2 WaitForTheTwister = new(-4f, 10.6f);

    // tuuf's, first whoever holds Nael and then whoever holds Twintania all the way through. H3 never has an orb and so
    // goes to the fence, in the east: on the way to where the fourth DPS is drawn next.
    private static readonly Vector2[] TuufWaits =
        [new(2.8f, -15.5f), new(-2.9f, -15.5f), new(-15.5f, -10f), new(15.2f, -10.3f), Marker1, Marker2, new(-5.5f, 7.5f), new(18f, 0f)];
    private static readonly Vector2[] TuufDodges =
        [new(3.2f, -19f), new(-3.8f, -19f), new(-11.6f, -14.6f), new(12f, -14.7f), new(-7.2f, -9.3f), new(6.2f, -9.2f), Marker3, new(13f, 0f)];
    // From Nael, for those who go in to her for the dynamo.
    private static readonly Vector2[] TuufWithNael = [new(3.2f, -2.3f), new(-2.3f, -3.9f), default, default, new(-4.1f, 2.3f), new(2.2f, 3.4f), default, default];
    // MOVED: the guide draws D3 where the twister that player has just let drop still stands.
    private static readonly Vector2[] TuufAway =
        [new(3.1f, -3.2f), new(-4.3f, -1.4f), new(-15f, 3.3f), new(14.8f, 6.2f), new(-1.4f, -0.9f), new(1.5f, -1f), new(-7f, 11.5f), new(4.5f, 9.8f)];
    private static readonly float[] TuufOutward = [-157.5f, 157.5f, 67.5f, -67.5f, 112.5f, -112.5f, 22.5f, -22.5f];

    public static Vector2 TwintaniaHeld(UcobP4State state) => state.Tuuf ? new Vector2(0f, -9f) : new Vector2(-1.5f, -11.2f);

    public static Vector2 NaelHeld(UcobP4State state) => state.Tuuf ? new Vector2(1f, -10f) : new Vector2(5.8f, -11.4f);

    public static Vector2 Start(UcobP4State state, PartyRole role)
        => !state.Tuuf ? Starts[Slot(state, role)]
            : role.IsTank() ? Starts[role == state.TwintaniasTank ? 0 : 1]
            : Hold(state, role);

    // Out in front of the bosses to bring them down from the fence.
    public static Vector2? Pull(UcobP4State state, PartyRole role)
        => role == state.TwintaniasTank ? state.Tuuf ? new Vector2(4.1f, -4f) : new Vector2(1.5f, -6f)
            : role == state.NaelsTank ? state.Tuuf ? new Vector2(-1.8f, -6.5f) : new Vector2(5.5f, -6.5f)
            : null;

    public static Vector2 Hold(UcobP4State state, PartyRole role)
        => role == state.Twintania.FarBaiter ? Bait(state, 0)
            : !state.Tuuf ? Holds[Slot(state, role)]
            : role == state.NaelsTank ? new Vector2(4.8f, -10.3f)
            : role == state.TwintaniasTank ? new Vector2(-3.9f, -11.8f)
            : UcobMoves.Group(new Vector2(0f, -4.1f), role);

    // Along the fence from the south-east to the south.
    public static Vector2 Bait(UcobP4State state, int shot) => state.Tuuf ? HellBait(-56f, 14f, shot) : HellBait(-75f, 0f, shot);

    // Nael is dragged on north for her next line.
    public static Vector2 WaitForOrbs(UcobP4State state, PartyRole role) => role switch
    {
        _ when state.Tuuf && !BaitedWithoutAnOrb(state, role) => TuufWaits[ByBoss(state, role)],
        PartyRole.MeleeDpsA => Marker1,
        PartyRole.MeleeDpsB => Marker2,
        PartyRole.PhysRangedDps => WaitForTheTwister,
        _ when role == state.NaelsTank => new Vector2(2f, -20.3f),
        _ when role == state.TwintaniasTank => Holds[(int)PartyRole.OffTank],
        _ when role == state.Twintania.FarBaiter => new Vector2(-10f, 10f),
        // MOVED: the guide draws the healers beside the northern neurolinks. These are 8y from every burst,
        // off the third orb's path, and each on the side they leave by.
        PartyRole.RegenHealer => new Vector2(1.3f, 1f),
        PartyRole.CasterDps => new Vector2(2.3f, 2.2f),
        _ => new Vector2(2f, 1.4f),
    };

    public static Vector2 DodgeAfterOrbs(UcobP4State state, PartyRole role) => role switch
    {
        _ when state.Tuuf && !BaitedWithoutAnOrb(state, role) => TuufDodges[ByBoss(state, role)],
        PartyRole.MeleeDpsA => new Vector2(-12.5f, -6.7f),
        PartyRole.MeleeDpsB => new Vector2(13f, -6.5f),
        PartyRole.PhysRangedDps => Marker3,
        _ when role == state.NaelsTank => new Vector2(6f, -19.6f),
        _ when role == state.TwintaniasTank => new Vector2(-4f, -16.5f),
        _ when role == state.Twintania.FarBaiter => new Vector2(-14f, 6.5f),
        PartyRole.RegenHealer => new Vector2(1.5f, -4f),
        PartyRole.CasterDps => new Vector2(7f, 1f),
        _ => new Vector2(5.5f, -2.5f),
    };

    public static Vector2 Answer(UcobP4State state, UcobNaelMove move, PartyRole role) => move switch
    {
        UcobNaelMove.ThermionicBeam => UcobMoves.Group(Vector2.Zero, role),
        UcobNaelMove.LunarDynamo when state.Tuuf && TuufWithNael[(int)role] != default => state.Nael + TuufWithNael[ByBoss(state, role)],
        UcobNaelMove.RavenDive when state.Tuuf => Polar(8.4f, OutwardOf(state, role)),
        _ when state.Tuuf => TuufAway[ByBoss(state, role)],
        UcobNaelMove.LunarDynamo when OutOfTheDynamo[(int)role] == default => UcobMoves.Group(Toward(state.Nael, Vector2.Zero, 3.5f), role),
        UcobNaelMove.LunarDynamo => OutOfTheDynamo[(int)role],
        UcobNaelMove.IronChariot => OutOfTheChariot[(int)role],
        _ => Spread[(int)role],
    };

    public static Vector2 BeforeTwister(UcobP4State state, PartyRole role) => Polar(9f, OutwardOf(state, role));

    public static Vector2 AfterTwister(UcobP4State state, PartyRole role) => Polar(13.5f, OutwardOf(state, role));

    // tuuf's tanks draw the bosses back north meanwhile.
    public static Vector2 Gather(UcobP4State state, PartyRole role)
        => !state.Tuuf || !role.IsTank() ? UcobMoves.Group(new Vector2(0f, -5f), role)
            : role == state.TwintaniasTank ? new Vector2(-1.2f, -15.4f) : new Vector2(1.5f, -14.4f);

    private static float OutwardOf(UcobP4State state, PartyRole role)
        => state.Tuuf ? TuufOutward[ByBoss(state, role)] : Outward[(int)role];

    // Such a healer ends the bait in the south and stays on that side until Nael's line.
    private static bool BaitedWithoutAnOrb(UcobP4State state, PartyRole role) => role == state.Twintania.FarBaiter && !state.Twintania.FirstOrbs.Contains(role);

    private static int Slot(UcobP4State state, PartyRole role) => ByBoss(state, state.Twintania.PlaceOf(role));

    private static int ByBoss(UcobP4State state, PartyRole role)
        => (int)(role == state.NaelsTank ? PartyRole.MainTank : role == state.TwintaniasTank ? PartyRole.OffTank : role);
}
