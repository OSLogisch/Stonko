using Stonko;

internal static class ArticleCases
{
    public static void Verify(Rules rules)
    {
        var catalog = ShopCatalog.Items.ToDictionary(item => item.Code!);
        var scenario = BoardCatalog.Standard.Apply(rules, 0) with
        {
            Faces = [1], Capital = 5000
        };

        var building = new Run(scenario with { Stock = [catalog["C31"], catalog["C10"], catalog["C38"]] }, 12);
        FirstShop(building);
        for (int i = 0; i < 3; i++) Require(building.Buy(i), "buy building tool");
        building.Leave();
        Require(!building.Use(0, 13), "cannot buy before investment");
        building.Roll();
        int money = building.Money;
        int profit = building.Profit;
        Require(building.Use(0, 13) && building.Level(13) == 1 && building.Money == money - 48, "Fernkauf");
        Require(building.Use(0, 13) && building.Level(13) == 2 && building.Money == money - 144, "Expressumbau");
        Require(building.Use(0, 13) && building.Level(13) == 1 && building.Money == money - 87 &&
            building.Profit == profit, "Leerstand uses paid cost outside profit");

        var routings = new Run(scenario with { Faces = [3], Stock = [catalog["C04"], catalog["C05"], catalog["C08"]] }, 13);
        routings.Roll();
        Require(routings.Build(), "target Zunftweg");
        FirstShop(routings);
        for (int i = 0; i < 3; i++) Require(routings.Buy(i), "buy path tool");
        routings.Leave();
        Require(routings.PreviewDie() && routings.Use(1), "Magnet accepts first owned target");
        routings.Roll();
        Require(routings.Position == 3 && routings.LastRoll == 3 && routings.LastIncome == 49, "Magnet preserves roll");
        Require(routings.PreviewDie() && routings.Use(1), "Ausweichroute skips original target");
        routings.Roll();
        Require(routings.Position == 7 && routings.LastIncome == 20, "Ausweichroute moves one beyond");
        Require(routings.PreviewDie() && routings.Use(0), "Umkehrschein valid after field zero");
        routings.Roll();
        Require(routings.Position == 4 && routings.LastRoll == 3, "Umkehrschein moves backwards");

        var fees = new Run(scenario with { Stock = [catalog["L78"], catalog["L31"], catalog["C24"]] }, 12);
        fees.Roll();
        Require(fees.Build(), "own first street for optional fee");
        FirstShop(fees);
        for (int i = 0; i < 3; i++) Require(fees.Buy(i), "buy fee effects");
        fees.Leave();
        Require(fees.ToggleOverdraft() && fees.Use(0), "arm and defer optional fee");
        fees.Roll();
        Require(fees.LastIncome == 60 && fees.Profit == 60, "deferred fee and savings");
        FirstShop(fees);
        Require(fees.Profit == 155, "deferred fees do not reduce round profit");
        Console.WriteLine("Artikel: Wegkorrekturen, Fernbau, Rückerstattung und Gebühren geprüft.");
    }

    static void FirstShop(Run run)
    {
        while (run.State == Phase.Play) run.Roll();
        Require(run.State == Phase.Shop, "shop opened");
    }

    static void Require(bool condition, string rule)
    {
        if (!condition) throw new Exception(rule);
    }
}
