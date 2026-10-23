using System.Numerics;
using AnoMech.Core.Game.Party;
using AnoMech.Scenarios.Tea.P2;
using static AnoMech.Scenarios.Tea.P2.TeaP2MissileRules;

internal static class TeaP2MissileChecks
{
    public static void Run()
    {
        CheckSelection();
        CheckEnumeration();
        CheckIce();
        CheckMines();
        CheckPuddles();
        CheckFlare();
        CheckPartners();
        CheckNextLightning();
        CheckState();
        TeaP2MissileLayoutChecks.Run();
        Console.WriteLine("TEA P2 missile checks passed.");
    }

    private static void CheckSelection()
    {
        var spread = Positions((0, new Vector2(13, 10)), (1, new Vector2(-2, 19)), (2, Vector2.Zero));
        Check(FarthestTwo(spread, BjStart).Order().SequenceEqual([0, 1]), "The two farthest from Brute Justice are picked.");
        var deadFar = Positions((1, new Vector2(-2, 19)), (2, Vector2.Zero), (3, new Vector2(1, 1)));
        Check(FarthestTwo(deadFar, BjStart).Order().SequenceEqual([1, 3]), "The dead are never picked as farthest.");
        Check(Closest(spread, BjStart) == 2, "The closest living player is picked.");
        Check(Closest(Positions(), BjStart) == -1, "Nobody alive means no closest player.");
        var edge = Positions((0, new Vector2(5, 0)), (1, new Vector2(5.1f, 0)));
        Check(Within(edge, Vector2.Zero, 5).SequenceEqual([0]), "Within includes the radius and nothing past it.");
    }

    private static void CheckEnumeration()
    {
        var three = Positions((0, Vector2.Zero), (1, new Vector2(2, 0)), (2, new Vector2(0, 3)));
        Check(EnumerationVictims(three, 0).Count == 0, "Exactly three in the enumeration is safe.");
        var two = Positions((0, Vector2.Zero), (1, new Vector2(2, 0)), (2, new Vector2(0, 6)));
        Check(EnumerationVictims(two, 0).SequenceEqual([0, 1]), "Two in the enumeration both die.");
        var four = Positions((0, Vector2.Zero), (1, new Vector2(2, 0)), (2, new Vector2(0, 3)), (3, new Vector2(-1, -1)));
        Check(EnumerationVictims(four, 0).SequenceEqual([0, 1, 2, 3]), "Four in the enumeration all die.");
        Check(EnumerationVictims(Positions((1, new Vector2(2, 0))), 0).Count == 0, "A dead enumeration target resolves nothing.");
    }

    private static void CheckIce()
    {
        var near = Positions((0, Vector2.Zero), (1, new Vector2(5.9f, 0)), (2, new Vector2(6.1f, 0)));
        Check(IceVictims(near, 0).SequenceEqual([1]), "The ice missile hits others within 6 y.");
        Check(IceVictims(Positions((1, new Vector2(1, 0))), 0).Count == 0, "A dead ice target hits nobody.");
        Check(FreezesTornado(new Vector2(-5, 0), new Vector2(4, 0)), "Ice 9 y from the tornado freezes it.");
        Check(!FreezesTornado(new Vector2(-6.1f, 0), new Vector2(4, 0)), "Ice 10.1 y from the tornado misses it.");
        Check(!FreezesTornado(null, new Vector2(4, 0)), "A dead ice target freezes nothing.");
    }

    private static void CheckMines()
    {
        var mine = Vector2.Zero;
        Check(MineTrigger(Positions((0, new Vector2(4.9f, 0))), mine) == 0, "Stepping within 5 y triggers a mine.");
        Check(MineTrigger(Positions((0, new Vector2(5.1f, 0))), mine) == -1, "Standing past 5 y does not.");
        Check(MineTrigger(Positions(), mine) == -1, "The dead never trigger a mine.");
        Check(MineTrigger(Positions((0, new Vector2(4, 0)), (1, new Vector2(1, 0))), mine) == 1, "The nearest player sets the mine off.");
        var tanks = Tanks(0);
        var blast = Positions((0, new Vector2(1, 0)), (4, new Vector2(7.9f, 0)), (5, new Vector2(8.1f, 0)));
        Check(MineVictims(blast, mine, tanks).SequenceEqual([4]), "A mine kills non-tanks within 8 y and spares tanks.");
    }

    private static void CheckPuddles()
    {
        Vector2[] puddles = [Vector2.Zero];
        var inside = new HashSet<int>();
        var standing = Positions((0, new Vector2(1, 0)), (1, new Vector2(9, 0)));
        Check(EnteringPuddles(standing, puddles, inside).SequenceEqual([0]), "Stepping into a puddle counts once.");
        Check(EnteringPuddles(standing, puddles, inside).Count == 0, "Standing in it on the next frame does not (godmode keeps them alive).");
        EnteringPuddles(Positions((0, new Vector2(6, 0))), puddles, inside);
        Check(EnteringPuddles(standing, puddles, inside).SequenceEqual([0]), "Stepping back in counts again.");
    }

    private static void CheckFlare()
    {
        var bj = Vector2.Zero;
        var aim = new Vector2(10, 0);
        Check(InsideFlare(bj, aim, new Vector2(5, 4.9f)) && !InsideFlare(bj, aim, new Vector2(5, 5.1f)), "Flarethrower is a 90 degree cone.");
        Check(!InsideFlare(bj, aim, new Vector2(-5, 0)), "Nothing behind Brute Justice is burned.");
        var tankBait = Positions((0, new Vector2(2, 0)), (4, new Vector2(9, 1)), (5, new Vector2(-6, 0)));
        Check(FlareVictims(tankBait, bj, Tanks(0)).SequenceEqual([4]), "A tank bait survives; others in the cone burn.");
        var dpsBait = Positions((4, new Vector2(2, 0)), (5, new Vector2(-6, 0)));
        Check(FlareVictims(dpsBait, bj, Tanks(0)).SequenceEqual([4]), "A non-tank bait burns.");
    }

    private static void CheckPartners()
    {
        PartyRole[] dps = [PartyRole.MeleeDpsA, PartyRole.MeleeDpsB, PartyRole.PhysRangedDps, PartyRole.CasterDps];
        foreach (var a in dps)
        foreach (var b in dps.Where(b => b > a))
        {
            var swaps = (a, b) is (PartyRole.MeleeDpsA, PartyRole.PhysRangedDps) or (PartyRole.MeleeDpsB, PartyRole.CasterDps);
            Check(EnumerationSwaps(a, b) == swaps && EnumerationSwaps(b, a) == swaps, $"Enumeration on {a} and {b} swaps D3/D4: {swaps}.");
        }
        foreach (var swapped in new[] { false, true })
        foreach (var role in Enum.GetValues<PartyRole>())
            Check(SecondPassPartner(SecondPassPartner(role, swapped), swapped) == role, $"{role} second-pass partner is mutual (swapped {swapped}).");
        Check(SecondPassPartner(PartyRole.RegenHealer, false) == PartyRole.PhysRangedDps, "H1 passes with D3 by default.");
        Check(SecondPassPartner(PartyRole.RegenHealer, true) == PartyRole.CasterDps, "H1 passes with D4 when swapped.");
    }

    private static void CheckNextLightning()
    {
        Check(TeaP2Rules.NextLightningHolder([(int)PartyRole.PhysRangedDps, (int)PartyRole.ShieldHealer]) == (int)PartyRole.ShieldHealer, "Lightning goes to the healer sharer.");
        Check(TeaP2Rules.NextLightningHolder([(int)PartyRole.MeleeDpsA]) == (int)PartyRole.MeleeDpsA, "Without a healer it goes to the first sharer.");
        Check(TeaP2Rules.NextLightningHolder([]) == -1, "Nobody to take it means no holder.");
    }

    private static void CheckState()
    {
        PartyRole[] dps = [PartyRole.MeleeDpsA, PartyRole.MeleeDpsB, PartyRole.PhysRangedDps, PartyRole.CasterDps];
        PartyRole[] supports = [PartyRole.MainTank, PartyRole.OffTank, PartyRole.RegenHealer, PartyRole.ShieldHealer];
        var forced = new TeaP2MissileState(new TeaP2MissileStateOverrides
        {
            HoldersAreDps = true, WaterDps = PartyRole.PhysRangedDps, LightningHealer = PartyRole.ShieldHealer, EnumerationPair = 1, IceTank = PartyRole.OffTank,
        });
        Check(forced.HoldersAreDps && forced.WaterDps == PartyRole.PhysRangedDps && forced.LightningHealer == PartyRole.ShieldHealer
              && forced.Enumeration == (PartyRole.MeleeDpsA, PartyRole.PhysRangedDps) && forced.IceTank == PartyRole.OffTank, "Overrides stick.");
        Check(forced.StartNisi.Keys.Order().SequenceEqual(dps) && forced.StartNisi.Values.Distinct().Count() == 4, "DPS holders hold four colours.");
        Check(forced.Swapped && forced.WaterResistHealer == PartyRole.RegenHealer, "D1+D3 enumeration swaps; the other healer had water.");
        var supportHolders = new TeaP2MissileState(new TeaP2MissileStateOverrides { HoldersAreDps = false, EnumerationPair = 0 });
        Check(supportHolders.StartNisi.Keys.Order().SequenceEqual(supports) && !supportHolders.Swapped, "Support holders; D1+D2 does not swap.");
        for (var pair = 0; pair < 6; pair++)
        {
            var s = new TeaP2MissileState(new TeaP2MissileStateOverrides { EnumerationPair = pair });
            Check(s.Swapped == pair is 1 or 4, $"Enumeration pair {pair} swaps only for D1D3 and D2D4.");
        }
        for (var i = 0; i < 50; i++)
        {
            var r = new TeaP2MissileState(new TeaP2MissileStateOverrides());
            Check(r.WaterDps is PartyRole.MeleeDpsA or PartyRole.PhysRangedDps or PartyRole.CasterDps, "Water goes to D1, D3 or D4.");
            Check(dps.Contains(r.LightningResistDps) && r.LightningResistDps != r.WaterDps, "The old lightning holder is another DPS.");
            Check(r.LightningHealer is PartyRole.RegenHealer or PartyRole.ShieldHealer && r.WaterResistHealer != r.LightningHealer, "The healers split lightning and the water resistance.");
            Check(r.IceTank is PartyRole.MainTank or PartyRole.OffTank && r.Enumeration.First != r.Enumeration.Second && dps.Contains(r.Enumeration.First) && dps.Contains(r.Enumeration.Second), "Ice on a tank, enumeration on two DPS.");
            Check(r.Judgments.Count == 8 && r.Judgments.Values.GroupBy(c => c).All(g => g.Count() == 2), "Two of each judgment.");
        }
        var bad = new TeaP2MissileState(new TeaP2MissileStateOverrides { WaterDps = PartyRole.MeleeDpsB, EnumerationPair = 6, IceTank = PartyRole.RegenHealer });
        Check(bad.WaterDps != PartyRole.MeleeDpsB && bad.IceTank is PartyRole.MainTank or PartyRole.OffTank, "Bad overrides are ignored.");
    }

    private static bool[] Tanks(params int[] tanks)
    {
        var result = new bool[8];
        foreach (var t in tanks) result[t] = true;
        return result;
    }

    private static Vector2?[] Positions(params (int Role, Vector2 At)[] alive)
    {
        var positions = new Vector2?[8];
        foreach (var (role, at) in alive) positions[role] = at;
        return positions;
    }

    private static void Check(bool value, string message)
    {
        if (!value) throw new Exception(message);
    }
}
