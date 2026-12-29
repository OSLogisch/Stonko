using Stonko;

internal static class CatalogRentCases
{
    public static void Verify(Rules rules)
    {
        var catalog = ShopCatalog.Items.ToDictionary(item => item.Code!);
        var scenario = BoardCatalog.Standard.Apply(rules, 0) with
        {
            Capital = 5000, Faces = [1],
            Stock = new[] { "L54", "L10", "L35", "L48", "L86" }.Select(code => catalog[code]).ToArray()
        };
        var run = new Run(scenario, 16);
        for (int i = 0; i < 18; i++) run.Roll();
        Require(run.StreetAt(18)?.Name == "Turmplatz" && run.Build() && run.Build() && run.Build(), "Turmplatz hotel");
        while (run.State == Phase.Play) run.Roll();
        for (int i = 0; i < scenario.Stock.Length; i++) Require(run.Buy(i), "buy combination");
        run.Leave();
        Require(run.MarkLicense(2, 18) && run.MarkLicense(3, 18), "mark street and district");
        for (int i = 0; i < 18; i++) run.Roll();
        Require(run.LastIncome == 3312, "Turmplatz documented payout including step money");

        var bridge = new Run(scenario with { Stock = [catalog["L04"], catalog["L55"], catalog["L91"], catalog["L51"], catalog["L49"]] }, 1);
        bridge.Roll();
        Require(bridge.Build(), "buy Kupfergasse");
        bridge.Roll();
        bridge.Roll();
        Require(bridge.Build(), "buy Zunftweg with gap");
        while (bridge.State == Phase.Play) bridge.Roll();
        for (int i = 0; i < 4; i++) Require(bridge.Buy(i), "buy bridge and copy combination");
        Require(bridge.Rent(1) == 57, "bridge and copied Makler");
        Require(bridge.RefinementPrice(3) == 70 && bridge.Refine(3) && bridge.Rent(1) == 80,
            "Durchschrift uses the current refinement");
        var loadouts = LoadoutCatalog.Standard;
        foreach (int strength in new[] { 0, 1, 2 })
        {
            var items = new List<Item>
            {
                catalog["L50"], catalog["L66"], catalog["C31"], catalog["C10"], catalog["C10"]
            };
            if (strength > 0) items.Add(catalog["L97"]);
            if (strength > 1) items.Add(catalog["L35"]);
            var courier = new Run(loadouts.Apply(scenario, 2, 4) with { Faces = [2], Stock = items.ToArray() }, 3);
            while (courier.State == Phase.Play) courier.Roll();
            for (int i = 0; i < items.Count; i++) Require(courier.Buy(i), "prepare documented transit build");
            courier.Leave();
            courier.Roll();
            Require(courier.Use(0, 13) && courier.Use(0, 13) && courier.Use(0, 13), "remote hotel on skipped street");
            while (courier.State == Phase.Play) courier.Roll();
            courier.Leave();
            Require(courier.ToggleCourier(13), "mark Meisterplatz for delivery");
            if (strength == 2) Require(courier.MarkLicense(3, 13), "mark Meisterplatz for Wagniskapital");
            for (int i = 0; i < 7; i++) courier.Roll();
            Require(courier.LastIncome == new[] { 134, 238, 696 }[strength], "documented transit share");
        }

        var warehouseConfig = BoardCatalog.Standard.Apply(rules, 3) with
        {
            Faces = [1], Capital = 5000, Stock = [catalog["L40"], catalog["L41"], catalog["L71"],
                catalog["C30"], catalog["C30"], catalog["C30"]]
        };
        var warehouse = new Run(warehouseConfig, 10);
        for (int i = 0; i < 3; i++) warehouse.Roll();
        Require(warehouse.Build() && warehouse.StreetAt(3)?.Name == "Lichtpassage", "buy Lichtpassage");
        while (warehouse.State == Phase.Play) warehouse.Roll();
        for (int i = 0; i < 6; i++) Require(warehouse.Buy(i), "prepare documented article build");
        warehouse.Leave();
        int before = warehouse.Money;
        for (int i = 0; i < 3; i++) Require(warehouse.Use(0), "consume three articles");
        Require(warehouse.Money - before == 204, "Wiederverwertung earns 54 separately");
        for (int i = 0; i < 3; i++) warehouse.Roll();
        Require(warehouse.LastIncome == 105, "documented Lichtpassage rent plus step money");
        var shadow = new Run(scenario with { Stock = [catalog["L91"], catalog["L56"], catalog["L52"]] }, 1);
        shadow.Roll();
        Require(shadow.Build(), "buy road adjacent to hotel");
        shadow.Roll();
        Require(shadow.Build() && shadow.Build() && shadow.Build(), "build adjacent hotel");
        while (shadow.State == Phase.Play) shadow.Roll();
        for (int i = 0; i < 3; i++) Require(shadow.Buy(i), "buy fractional rent combination");
        Require(shadow.Rent(1) == 107, "two fractional Schattenwurf bonuses round only after Fonds");
        Console.WriteLine("Katalogproben: Mietfaktoren, Baulücke, Durchschrift und Echoreihenfolge geprüft.");
    }

    static void Require(bool condition, string rule)
    {
        if (!condition) throw new Exception(rule);
    }
}
