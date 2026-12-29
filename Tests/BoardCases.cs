using Stonko;

internal static class BoardCases
{
    public static void Verify(Rules baseRules)
    {
        var catalog = BoardCatalog.Standard;
        Require(catalog.Boards.Length == 5 && catalog.Districts.Length == 12 && catalog.Streets.Length == 48,
            "board catalog counts");
        var allStreets = new HashSet<int>();
        for (int i = 0; i < catalog.Boards.Length; i++)
        {
            var config = catalog.Apply(baseRules, i);
            Require(config.Map[0] == 0 && config.Map[5] == -1 && config.Map[10] == -1 && config.Map[15] == -1
                && config.Map.Skip(1).Count(id => id > 0) == 16, "board layout");
            foreach (int street in config.Streets!.Where(id => id > 0)) allStreets.Add(street);
            foreach (int district in catalog.Boards[i].Districts)
                Require(config.Map.Count(id => id == district) == 4, "complete districts on boards");
        }
        Require(allStreets.Count == 48, "all streets reachable");

        var founder = catalog.Apply(baseRules, 0) with { Faces = [1], Capital = 5000 };
        var run = new Run(founder, 17);
        run.Roll();
        Require(run.Build() && run.Money == 4985 && run.Profit == 5, "Kupfergasse refund");
        run.Roll();
        Require(run.Build(), "Marktsteg purchase");
        run.Roll();
        Require(run.Build() && run.Rent(3) == 40, "Zunftweg flat with district share");
        run.Roll();
        Require(run.Build() && run.Rent(3) == 57, "completed Altstadt");
        while (run.Position != 6) run.Roll();
        Require(run.Build(), "Lindenbogen purchase");
        run.Roll();
        Require(run.Build() && run.Rent(6) == 52, "Lindenbogen next to Birkenallee");
        while (run.Position != 11) run.Roll();
        Require(run.Build() && run.Price(11) == 48 && run.Build(), "Hammerweg house discount");
        run.Roll();
        Require(run.Build() && run.Build() && run.Rent(12) == 68, "Werkstattgasse permanent increase");
        using var stream = new MemoryStream();
        run.Save(stream);
        stream.Position = 0;
        var loaded = Run.Load(founder, stream, out int seed);
        Require(seed == 17 && loaded.Rent(12) == 68 && loaded.StreetAt(12)?.Name == "Werkstattgasse",
            "board save round trip");

        var harbor = new Run(catalog.Apply(baseRules, 1) with { Faces = [1], Capital = 5000 }, 1);
        harbor.Roll();
        Require(harbor.Build() && harbor.SitePrice(1) == 40, "Ankerweg and Hafenstadt discounts");
        while (harbor.Position != 5) harbor.Roll();
        Require(harbor.Build(1) && harbor.SitePrice(1) == 70, "single Ankerweg discount");

        var village = new Run(catalog.Apply(baseRules, 2) with { Faces = [1], Capital = 5000 }, 1);
        for (int tile = 1; tile <= 4; tile++)
        {
            village.Roll();
            Require(village.Build(), "Gartenstadt purchase");
        }
        Require(village.Profit == 80 && village.Rent(1) == 25, "Kleinstadt reward and Gartenstadt rent");
        village.Roll();
        for (int tile = 6; tile <= 9; tile++)
        {
            village.Roll();
            Require(village.Build(), "Campus purchase");
        }
        Require(village.PreviewCampusRoll() && village.RerollCampus() && !village.RerollCampus(),
            "Campus can reroll only once");

        var ringRules = catalog.Apply(baseRules, 4) with { Faces = [2], Capital = 5000 };
        var ring = new Run(ringRules, 1);
        while (ring.State == Phase.Play) ring.Roll();
        ring.Leave();
        ring.Roll();
        Require(ring.Direction == -1 && ring.Position == 18 && ring.Profit == 10, "reverse round from Start");
        for (int tile = 16; tile > 0; tile -= 2)
        {
            ring.Roll();
            Require(ring.Position == tile, "reverse path");
        }
        ring.Roll();
        Require(ring.Position == 0 && ring.State == Phase.Shop && ring.Profit == 100, "reverse lap boundary");
        Infrastructure(baseRules, catalog);
        Console.WriteLine("Brettkatalog: 48 Straßen auf fünf Brettern, Effekte und Speicherstand geprüft.");
    }

    static void Infrastructure(Rules baseRules, BoardCatalog catalog)
    {
        var scenario = catalog.Apply(baseRules, 0) with { Faces = [1], Capital = 5000 };
        var station = new Run(scenario, 1);
        for (int i = 1; i <= 5; i++)
        {
            station.Roll();
            if (i >= 4) Require(station.Build(), "Uhrengasse and station purchase");
        }
        Require(!station.UpgradeSite(5), "upgrade is exclusive to shop");
        while (station.State == Phase.Play) station.Roll();
        int money = station.Money;
        Require(station.UpgradeSite(5) && station.Money == money - 80 && !station.UpgradeSite(5),
            "upgrade price and single use");
        Require(station.Buy(6), "Plus eins for Regionalhalt");
        station.Leave();
        for (int i = 0; i < 3; i++) station.Roll();
        Require(station.Use(0), "skip Uhrengasse");
        station.Roll();
        Require(station.Position == 5 && station.LastIncome == 17, "Regionalhalt payout");

        var harbor = new Run(catalog.Apply(baseRules, 1) with { Faces = [1], Capital = 5000 }, 1);
        for (int i = 1; i <= 7; i++)
        {
            harbor.Roll();
            if (i >= 5) Require(harbor.Build(1), "port and two commercial streets");
        }
        while (harbor.State == Phase.Play) harbor.Roll();
        Require(harbor.UpgradeSite(5) && harbor.Buy(6), "Freihafen purchase");
        harbor.Leave();
        for (int i = 0; i < 5; i++) harbor.Roll();
        Require(harbor.Use(0), "skip Schienenhof");
        harbor.Roll();
        Require(harbor.Position == 7 && harbor.LastIncome == 55, "Freihafen payout with baseline");

        var airportRules = catalog.Apply(baseRules, 0) with { Faces = [5], Capital = 5000 };
        var airport = new Run(airportRules, 2);
        airport.Roll();
        Require(airport.Build(2), "airport purchase");
        while (airport.State == Phase.Play) airport.Roll();
        Require(airport.UpgradeSite(5) && airport.Buy(6), "Direktflug purchase");
        airport.Leave();
        Require(airport.Use(0), "reach Lindenbogen");
        airport.Roll();
        Require(airport.Position == 6 && airport.Build(), "target purchase for later landing");
        while (airport.State == Phase.Play) airport.Roll();
        Require(airport.Buy(6), "second Plus eins");
        airport.Leave();
        Require(airport.Use(0), "reach Lindenbogen again");
        airport.Roll();
        Require(airport.LastIncome == 74, "Direktflug applies to next landing");
    }

    static void Require(bool condition, string rule)
    {
        if (!condition) throw new Exception(rule);
    }
}
