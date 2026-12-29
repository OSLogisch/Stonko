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
        Console.WriteLine("Katalogproben: Mietfaktoren, Baulücke, Durchschrift und Echoreihenfolge geprüft.");
    }

    static void Require(bool condition, string rule)
    {
        if (!condition) throw new Exception(rule);
    }
}
