using Stonko;

internal static class SpecialCases
{
    public static void Verify(Rules rules)
    {
        var catalog = ShopCatalog.Items.ToDictionary(item => item.Code!);
        Require(catalog.Count == 140 && catalog.Values.Count(item => item.Single) == 40, "complete item catalog");
        var config = BoardCatalog.Standard.Apply(rules, 0) with { Faces = [1], Capital = 5000 };
        var swaps = new Run(config with { Stock = [catalog["C18"], catalog["L96"]] }, 12);
        for (int i = 1; i <= 6; i++)
        {
            swaps.Roll();
            if (i is 1 or 6) Require(swaps.Build(), "own streets across districts");
        }
        UntilShop(swaps);
        Require(swaps.Buy(0) && swaps.Buy(1) && swaps.Use(0, 1, 6), "permanent street swap");
        Require(swaps.StreetAt(1)?.Name == "Lindenbogen" && swaps.StreetAt(6)?.Name == "Kupfergasse" &&
            swaps.DistrictAt(1) == 2 && swaps.Rent(1) == 26 && swaps.Rent(6) == 16, "street identity follows swap");
        swaps.Leave();
        Require(swaps.SwapForRound(1, 6) && !swaps.SwapForRound(1, 6), "once per round swap");
        Require(swaps.StreetAt(1)?.Name == "Kupfergasse", "temporary layout is active");
        UntilShop(swaps);
        Require(swaps.StreetAt(1)?.Name == "Lindenbogen", "temporary layout reverted");

        var finaleRules = config with { Targets = [200], Stock = [catalog["L100"], catalog["L30"]] };
        var finale = new Run(finaleRules, 17);
        for (int i = 0; i < 3; i++) finale.Roll();
        Require(finale.Build() && finale.Build() && finale.Build(), "hotel at Zunftweg");
        UntilShop(finale);
        Require(finale.Buy(0) && finale.Buy(1), "final verdict cards");
        finale.Leave();
        UntilShop(finale);
        finale.Leave();
        for (int i = 0; i < finaleRules.Map.Length; i++) finale.Roll();
        Require(finale.AwaitingVerdict && finale.Profit == 192 && !finale.ResolveVerdict(0), "boss waits for decision");
        using var save = new MemoryStream();
        finale.Save(save);
        save.Position = 0;
        var loaded = Run.Load(finaleRules, save, out _);
        Require(loaded.AwaitingVerdict && loaded.ResolveVerdict(1) && loaded.State == Phase.Won &&
            loaded.Profit == 256 && loaded.Licenses.Count == 1, "final echo counts before boss verdict across save");

        var shopRules = config with
        {
            Stock = [catalog["C36"], catalog["C29"], catalog["C02"], catalog["C25"], catalog["C30"], catalog["C20"]]
        };
        var swapItem = new Run(shopRules, 3);
        UntilShop(swapItem);
        Require(swapItem.Buy(0) && swapItem.Buy(1) && swapItem.Use(0, parameter: 2), "choose another article to trade");
        Require(swapItem.TradeCount == 3 && !swapItem.Buy(2), "three offers while trade is pending");
        var second = swapItem.TradeItem(1);
        Require(swapItem.ResolveTrade(1) && swapItem.Bag.Count == 1 && swapItem.Bag[0] == second,
            "exchange consumes the voucher and replaces its target");

        var junction = new Run(config with { Faces = [3], Stock = [catalog["L92"]] }, 1);
        junction.Roll();
        Require(junction.Build(), "own road for changed landing");
        UntilShop(junction);
        Require(junction.Buy(0), "buy Kreisverkehr");
        junction.Leave();
        junction.Roll();
        Require(junction.AwaitingJunction && junction.JunctionTarget == 3 && junction.ResolveJunction(true)
            && junction.Position == 1 && junction.LastIncome == 15, "only the retreated destination lands");
        junction.Roll();
        Require(!junction.AwaitingJunction && junction.Position == 4, "Kreisverkehr once per round");
        int BossRun(BossRule rule)
        {
            var boss = new Run(config with { Targets = [10], BossRule = rule,
                Stock = [catalog["L46"], catalog["L47"]] }, 5);
            boss.Roll();
            Require(boss.Build(), "street for boss echo");
            UntilShop(boss);
            Require(boss.Buy(0) && boss.Buy(1), "Gegenspiel and Schlussauktion");
            boss.Leave();
            UntilShop(boss);
            boss.Leave();
            for (int i = 0; i < config.Map.Length; i++) boss.Roll();
            return boss.LastBossResult.Profit;
        }

        Require(BossRun(BossRule.None) == 153 && BossRun(BossRule.FirstEcho) == 191,
            "Gegenspiel rewards either actual blocked trigger or no blockage");
        Console.WriteLine("Sonderregeln: Tausch, Kreisverkehr, letzte Instanz und Archiv geprüft.");
    }

    static void UntilShop(Run run)
    {
        while (run.State == Phase.Play && !run.AwaitingVerdict && !run.AwaitingJunction) run.Roll();
        Require(run.State == Phase.Shop, "shop opened");
    }

    static void Require(bool condition, string rule)
    {
        if (!condition) throw new Exception(rule);
    }
}
