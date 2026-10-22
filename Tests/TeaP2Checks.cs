using System.Numerics;
using AnoMech.Core.Game.Party;
using AnoMech.Scenarios.Tea.P2;
using static AnoMech.Scenarios.Tea.P2.TeaP2Rules;

internal static class TeaP2Checks
{
    public static void Run()
    {
        CheckGeometry();
        CheckPartners();
        CheckWaterPass();
        CheckLightning();
        CheckDeadHolderWipes();
        CheckContacts();
        CheckState();
        TeaP2LayoutChecks.Run();
        Console.WriteLine("TEA P2 checks passed.");
    }

    private static void CheckGeometry()
    {
        Check(Vector2.Distance(ChakramPosition(3), new Vector2(15.2f, 15.2f)) < 0.05f, "Chakram spot 3 is the south-east corner.");
        Check(AxisOf(2) == ChakramAxis.EastWest && AxisOf(6) == ChakramAxis.EastWest, "Opposite chakram spots share an axis.");
        Check(InsideHawk(Vector2.Zero, new Vector2(9.9f, 0)) && !InsideHawk(Vector2.Zero, new Vector2(10.1f, 0)), "Hawk blaster is a 10 y circle.");
        var chakram = new Vector2(21.5f, 0);
        var west = -MathF.PI / 2f;
        Check(InsideChakram(chakram, west, new Vector2(0, 2.9f)) && !InsideChakram(chakram, west, new Vector2(0, 3.1f)), "Chakram line is 6 y wide.");
        Check(InsideChakram(chakram, west, new Vector2(-51, 0)) && !InsideChakram(chakram, west, new Vector2(-52, 0)), "Chakram line is 73 y long.");
        Check(!InsideChakram(chakram, west, new Vector2(23, 0)), "Nothing behind the chakram is hit.");
        Check(InsideSpin(ChaserSpinPosition, ChaserSpinRotation, new Vector2(0.7f, 15)), "Spin crusher hits in front of the chaser.");
        Check(!InsideSpin(ChaserSpinPosition, ChaserSpinRotation, new Vector2(0.7f, 8.5f)), "Spin crusher misses behind the chaser.");
        Check(!InsideSpin(ChaserSpinPosition, ChaserSpinRotation, new Vector2(0.7f, 21)), "Spin crusher reaches 10 y.");
        Check(!InsideSpin(ChaserSpinPosition, ChaserSpinRotation, new Vector2(8, 12)), "Spin crusher is a 90 degree cone.");
    }

    private static void CheckPartners()
    {
        (PartyRole, PartyRole)[] pairs =
        [
            (PartyRole.MainTank, PartyRole.MeleeDpsA), (PartyRole.OffTank, PartyRole.MeleeDpsB),
            (PartyRole.RegenHealer, PartyRole.PhysRangedDps), (PartyRole.ShieldHealer, PartyRole.CasterDps),
        ];
        foreach (var (a, b) in pairs)
            Check(PartnerOf(a) == b && PartnerOf(b) == a, $"{a} and {b} pass nisi to each other.");
    }

    private static void CheckWaterPass()
    {
        var none = new bool[8];
        var three = Positions((0, Vector2.Zero), (1, new Vector2(1, 0)), (2, new Vector2(2, 0)), (3, new Vector2(20, 0)));
        Check(WaterVictims(three, 0, none).Count == 0, "Three in the water stack survive.");
        Check(Sharers(three, 0).OrderBy(i => i).SequenceEqual([1, 2]), "The water sharers are the others inside 8 y.");
        var two = Positions((0, Vector2.Zero), (1, new Vector2(1, 0)));
        Check(WaterVictims(two, 0, none).OrderBy(i => i).SequenceEqual([0, 1]), "Two in the water stack both die.");
        var alone = Positions((0, Vector2.Zero));
        Check(WaterVictims(alone, 0, none).SequenceEqual([0]) && Sharers(alone, 0).Count == 0, "A lone water holder dies and has nobody to pass to.");
        var resist = new bool[8];
        resist[2] = true;
        Check(WaterVictims(three, 0, resist).Contains(2), "Water resistance down inside the stack dies.");
    }

    private static void CheckLightning()
    {
        var none = new bool[8];
        Check(LightningVictims(Positions((4, Vector2.Zero)), 4, none).SequenceEqual([4]), "A lone lightning holder dies.");
        Check(LightningVictims(Positions((4, Vector2.Zero), (2, new Vector2(1, 0))), 4, none).Count == 0, "Two share lightning safely.");
        Check(LightningVictims(Positions((4, Vector2.Zero), (2, new Vector2(1, 0)), (1, new Vector2(7, 0))), 4, none).Count == 0, "Three on lightning still survive.");
        var resist = new bool[8];
        resist[2] = true;
        Check(LightningVictims(Positions((4, Vector2.Zero), (2, new Vector2(1, 0))), 4, resist).Contains(2), "Lightning resistance down inside the stack dies.");
    }

    private static void CheckDeadHolderWipes()
    {
        Check(HolderDeadWipes(Positions((1, Vector2.Zero)), 0), "A dead compressed holder wipes the party.");
        Check(!HolderDeadWipes(Positions((0, Vector2.Zero)), 0), "A living holder does not.");
    }

    private static void CheckContacts()
    {
        var copy = ResolveContacts(Positions((0, Vector2.Zero), (1, new Vector2(1.4f, 0))), Colors((0, NisiColor.Alpha)));
        Check(copy.Copies.SequenceEqual([(1, NisiColor.Alpha)]) && copy.Deaths.Count == 0, "Touching an empty player copies the colour.");
        var clash = ResolveContacts(Positions((0, Vector2.Zero), (1, new Vector2(1.4f, 0))), Colors((0, NisiColor.Alpha), (1, NisiColor.Beta)));
        Check(clash.Deaths.OrderBy(i => i).SequenceEqual([0, 1]) && clash.Copies.Count == 0, "Different colours touching both die.");
        var same = ResolveContacts(Positions((0, Vector2.Zero), (1, new Vector2(1.4f, 0))), Colors((0, NisiColor.Alpha), (1, NisiColor.Alpha)));
        Check(same.Copies.Count == 0 && same.Deaths.Count == 0, "The same colour touching does nothing.");
        var apart = ResolveContacts(Positions((0, Vector2.Zero), (1, new Vector2(1.6f, 0))), Colors((0, NisiColor.Alpha)));
        Check(apart.Copies.Count == 0 && apart.Deaths.Count == 0, "Beyond the contact radius nothing happens.");
        var dead = ResolveContacts(Positions((0, Vector2.Zero)), Colors((0, NisiColor.Alpha), (1, NisiColor.Beta)));
        Check(dead.Copies.Count == 0 && dead.Deaths.Count == 0, "Dead players take no part.");
        var touching = new HashSet<(int, int)>();
        var clashing = Positions((0, Vector2.Zero), (1, new Vector2(1.4f, 0)));
        var colours = Colors((0, NisiColor.Alpha), (1, NisiColor.Beta));
        Check(ResolveContacts(clashing, colours, touching).Deaths.Count == 2, "A new touch resolves once.");
        Check(ResolveContacts(clashing, colours, touching).Deaths.Count == 0, "The same touch on the next frame does nothing (godmode keeps both alive).");
        ResolveContacts(Positions((0, Vector2.Zero), (1, new Vector2(5, 0))), colours, touching);
        Check(ResolveContacts(clashing, colours, touching).Deaths.Count == 2, "Touching again after parting resolves again.");
        // 66 of 67 logged expiries had a same-colour holder already touching; none regained it.
        var together = new HashSet<(int, int)>();
        ResolveContacts(clashing, Colors((0, NisiColor.Delta), (1, NisiColor.Delta)), together);
        Check(ResolveContacts(clashing, Colors((0, NisiColor.Delta)), together).Copies.Count == 0, "Nisi expiring while already touching a holder is not copied back.");
    }

    private static void CheckState()
    {
        var forced = new TeaP2State(new TeaP2StateOverrides
        {
            NisiOnDps = true, WaterHealer = PartyRole.ShieldHealer, LightningDps = PartyRole.PhysRangedDps, ChakramSpot = 5,
        });
        Check(forced.NisiOnDps && forced.WaterHealer == PartyRole.ShieldHealer && forced.LightningDps == PartyRole.PhysRangedDps && forced.ChakramSpot == 5,
            "Overrides stick.");
        PartyRole[] dps = [PartyRole.MeleeDpsA, PartyRole.MeleeDpsB, PartyRole.PhysRangedDps, PartyRole.CasterDps];
        PartyRole[] supports = [PartyRole.MainTank, PartyRole.OffTank, PartyRole.RegenHealer, PartyRole.ShieldHealer];
        Check(forced.InitialNisi.Keys.Order().SequenceEqual(dps) && forced.InitialNisi.Values.Distinct().Count() == 4, "Nisi on DPS gives the four DPS four colours.");
        var onSupports = new TeaP2State(new TeaP2StateOverrides { NisiOnDps = false });
        Check(onSupports.InitialNisi.Keys.Order().SequenceEqual(supports) && onSupports.InitialNisi.Values.Distinct().Count() == 4, "Nisi on supports gives tanks and healers four colours.");
        for (var i = 0; i < 50; i++)
        {
            var random = new TeaP2State(new TeaP2StateOverrides());
            Check(random.WaterHealer is PartyRole.RegenHealer or PartyRole.ShieldHealer, "Water goes to a healer.");
            Check(dps.Contains(random.LightningDps), "Lightning goes to a DPS.");
            Check(random.ChakramSpot is >= 0 and <= 7 && Enum.IsDefined(random.ChakramTarget), "The chakram has a spot and a target.");
        }
        var bad = new TeaP2State(new TeaP2StateOverrides { WaterHealer = PartyRole.MainTank, LightningDps = PartyRole.RegenHealer, ChakramSpot = 9 });
        Check(bad.WaterHealer is PartyRole.RegenHealer or PartyRole.ShieldHealer && dps.Contains(bad.LightningDps) && bad.ChakramSpot is >= 0 and <= 7,
            "Bad overrides are ignored.");
    }

    private static Vector2?[] Positions(params (int Role, Vector2 At)[] alive)
    {
        var positions = new Vector2?[8];
        foreach (var (role, at) in alive) positions[role] = at;
        return positions;
    }

    private static NisiColor?[] Colors(params (int Role, NisiColor Color)[] holders)
    {
        var colors = new NisiColor?[8];
        foreach (var (role, color) in holders) colors[role] = color;
        return colors;
    }

    private static void Check(bool value, string message)
    {
        if (!value) throw new Exception(message);
    }
}
