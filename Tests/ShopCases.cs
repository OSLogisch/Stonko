using Stonko;

internal static class ShopCases
{
    static void AuctionCases(Rules rules)
    {
        var types = new HashSet<string>();
        var drawn = new HashSet<int>();
        for(int seed=1;seed<=100;seed++)
        {
            var run=new Run(rules,seed);
            for(int i=0;i<20;i++)
            {
                run.Roll();
                if(run.EventField(run.Position)) drawn.Add(run.LastEvent);
            }
            Require(run.EventCount==2,"event landings");
            if(run.Lot is not {} lot) continue;
            types.Add(lot.Category);
            int cash=run.Money;
            Require(!run.Bid(cash+1) && !run.Bid(0),"invalid bid");
            run.Bid(1);
            using var save=new MemoryStream();
            run.Save(save);
            save.Position=0;
            var copy=Run.Load(rules,save,out _);
            Require(copy.Lot!.Code==lot.Code && copy.Lot.Price==lot.Price && copy.Lot.Event==lot.Event &&
                copy.LastEvent==run.LastEvent && copy.Lot.Limits.SequenceEqual(lot.Limits),"auction save");
            if(lot.Closed) continue;
            Require(copy.Fold() && copy.Money==cash && !copy.Bid(1000),"fold once");
            Require(run.Bid(200) && lot.Closed && lot.Leader==-1 && !run.Bid(201) && !run.Fold(),"win once");
            if(lot.Event>=0) Require(run.EventCount==3 && run.LastEvent==lot.Event,"event lot");
            else Require(run.Money==cash-200 && run.Bag.Concat(run.Licenses).Single().Code==lot.Code,"exact prize");
            run.Refresh();
            Require(run.Lot==lot && !run.CanBid,"no refresh exploit");
        }
        Require(types.Count==3 && drawn.Count==6,"all categories and events");
    }

    public static void Verify(Rules rules)
    {
        var scenario = ShopCatalog.Apply(BoardCatalog.Standard.Apply(rules, 0)) with
        {
            Faces = [1], Capital = 5000
        };
        Require(scenario.Stock.Select(item => item.Code).Distinct().Count() == scenario.Stock.Length,
            "catalog IDs are unique");
        AuctionCases(scenario);
        var run = new Run(scenario, 8);
        var duplicate = new Run(scenario, 8);
        for (int step = 0; step < scenario.Map.Length; step++)
        {
            run.Roll();
            duplicate.Roll();
        }
        Require(run.OfferCount == 8 && run.Offer(0)?.Rarity == "G" && run.Offer(0)?.Single == false,
            "founder board guarantees a common rent license");
        var offers = Enumerable.Range(0, 8).Select(run.Offer).ToArray();
        Require(offers.Take(4).All(i => i is { Single: false } && i.Rarity != "L")
            && offers.Skip(4).All(i => i is { Single: true }) && offers.Distinct().Count() == 8,
            "shop composition");
        Require(offers.SequenceEqual(Enumerable.Range(0, 8).Select(duplicate.Offer)), "deterministic catalog shop");
        Require(run.Buy(0) && !run.Buy(0), "offer cannot be bought twice");
        int money = run.Money;
        Require(run.Refresh() && run.Money == money - 20 && !run.Refresh() &&
            run.Offer(0) == offers[0] && !run.Available(0), "refresh retains sold slots");
        using var stream = new MemoryStream();
        run.Save(stream);
        stream.Position = 0;
        var restored = Run.Load(scenario, stream, out int seed);
        Require(seed == 8 && !restored.CanRefresh &&
            Enumerable.Range(0, 8).Select(run.Offer).SequenceEqual(Enumerable.Range(0, 8).Select(restored.Offer)),
            "offers survive save and load");
        stream.Position = 0;
        var reversed = Run.Load(scenario with { Stock = scenario.Stock.Reverse().ToArray() }, stream, out _);
        Require(reversed.Licenses[0].Code == run.Licenses[0].Code &&
            Enumerable.Range(0, 8).Select(run.Offer).SequenceEqual(Enumerable.Range(0, 8).Select(reversed.Offer)),
            "saved shop and inventory survive a reordered catalog");
        run.Leave();
        restored.Leave();
        run.Roll();
        restored.Roll();
        Require(run.LastRoll == restored.LastRoll && run.Money == restored.Money, "shop replay is deterministic");

        var license = scenario.Stock.First(item => item.Code == "L01");
        var catalogItem = scenario.Stock.First(item => item.Code == "C25");
        var fixture = BoardCatalog.Standard.Apply(rules, 0) with
        {
            Capital = 5000, Faces = [1], Stock = [license, catalogItem]
        };
        var player = new Run(fixture, 77);
        player.Roll();
        Require(player.Build(), "buy Kupfergasse");
        player.Roll();
        Require(player.Build(), "buy Marktsteg");
        while (player.State == Phase.Play) player.Roll();
        Require(player.Buy(0) && player.Buy(1) && player.Rent(1) == 22, "Schluesselbund applies per holding");
        player.Leave();
        Require(player.Use(0), "use Verstaerker");
        player.Roll();
        Require(player.LastIncome == 49, "Verstaerker doubles before rounding on one landing");
        player.Roll();
        Require(player.LastIncome == 57, "next landing has no Verstaerker and includes Marktsteg cash");
        Console.WriteLine("Katalogshop: Auswahl, Neuziehung, Wechselwirkungen und Spielstand geprüft.");
    }

    static void Require(bool condition, string rule)
    {
        if (!condition) throw new Exception(rule);
    }
}
