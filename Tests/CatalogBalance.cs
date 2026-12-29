using System.Diagnostics;
using Stonko;

internal static class CatalogBalance
{
    const int Seeds = 32;

    public static void Run(Rules baseRules)
    {
        var boards = BoardCatalog.Standard;
        var loadouts = LoadoutCatalog.Standard;
        long allocatedBefore = GC.GetAllocatedBytesForCurrentThread();
        var timer = Stopwatch.StartNew();
        int simulations = 0;
        Console.WriteLine("| Würfel | Stadt | Siege | Boss verfehlt je Ante | Dreifaches Ziel je Ante | Lizenzkäufe | Bis zum Boss behalten |");
        Console.WriteLine("| --- | --- | ---: | --- | --- | ---: | ---: |");
        for (int die = 0; die < loadouts.Dice.Length; die++)
        foreach (var difficulty in CityProgress.Cities)
        {
            int wins = 0, purchases = 0, retained = 0;
            var misses = new int[7];
            var excess = new int[7];
            for (int board = 0; board < boards.Boards.Length; board++)
            {
                var rules = loadouts.Apply(ShopCatalog.Apply(boards.Apply(difficulty.Apply(baseRules), board)), 0, die)
                    with { BossRule = difficulty.Restriction };
                for (int seed = 0; seed < Seeds; seed++)
                {
                    var result = Simulate(rules, seed);
                    if (seed == 0 && result != Simulate(rules, seed))
                        throw new Exception($"Keine deterministische Simulation fuer Brett {board + 1} / Wuerfel {die + 1}");
                    simulations++;
                    if (result.Won) wins++;
                    else misses[result.Ante - 1]++;
                    for (int ante = 0; ante < excess.Length; ante++)
                        if ((result.TripleMask & (1 << ante)) != 0) excess[ante]++;
                    purchases += result.Purchases;
                    retained += result.Retained;
                }
            }
            Console.WriteLine($"| {loadouts.Dice[die].Name} | {difficulty.Name} | {wins}/{Seeds * boards.Boards.Length} | " +
                $"{string.Join(", ", misses)} | {string.Join(", ", excess)} | {purchases} | {retained} |");
        }
        Console.WriteLine($"\n{simulations} Runs in {timer.Elapsed.TotalSeconds:F2} s, " +
            $"{(GC.GetAllocatedBytesForCurrentThread() - allocatedBefore) / simulations:N0} allokierte Bytes pro Run.");
    }

    static Result Simulate(Rules rules, int seed)
    {
        var run = new Run(rules, seed);
        int bought = 0, retained = 0, triple = 0;
        var purchasesThisAnte = new HashSet<Item>();
        for (int step = 0; step < 2400; step++)
        {
            if (run.State is Phase.Won or Phase.Lost)
                return new(run.State == Phase.Won, run.Ante, triple, bought, retained);
            if (run.State == Phase.Shop)
            {
                if (run.Licenses.Count == 5 && run.Round == 1 && run.Ante >= 3
                    && run.Licenses[0].Rarity == "G" && run.Money >= 170)
                    run.Drop(0);
                for (int slot = 0; slot < run.OfferCount && run.Licenses.Count < 5; slot++)
                {
                    if (run.Offer(slot) is not { Single: false } offer || run.Money - run.OfferPrice(slot) < 50
                        || !run.Buy(slot)) continue;
                    bought++;
                    purchasesThisAnte.Add(offer);
                }
                for (int slot = 4; slot < run.OfferCount && run.Bag.Count < 3; slot++)
                    if (run.Offer(slot)?.Code is "C02" or "C22" or "C25" or "C29" or "C30")
                        if (run.Money - run.OfferPrice(slot) >= 45) run.Buy(slot);
                if (run.CreativeCount > 0) run.TakeCreativeItem(0);
                run.Leave();
                continue;
            }
            int anteBefore = run.Ante, roundBefore = run.Round;
            if (run.AwaitingVerdict) run.ResolveVerdict();
            else if (run.AwaitingJunction) run.ResolveJunction(false);
            else
            {
                if (run.CanChooseDieUpgrade) run.UpgradeDie(1 + (seed & 1));
                if (run.NeedsDieSetup && rules.Die == 7)
                {
                    run.SetMold(5, 1);
                    if (run.DieUpgrade == 1) run.SetMold(4, 2);
                }
                if (run.NeedsDieSetup && rules.Die == 8) run.AnnounceFace(1 + seed % 6);
                if (run.DistrictAt(run.Position) > 0)
                {
                    if (run.Level(run.Position) == 0) run.Build();
                    else if (run.Level(run.Position) < 3 && run.Money - run.Price(run.Position) > 65) run.Build();
                }
                else if (run.DistrictAt(run.Position) < 0 && run.Level(run.Position) == 0 && run.Money > 100)
                    run.Build(seed % 3);
                if (run.Round == 3)
                    for (int slot = run.Bag.Count - 1; slot >= 0; slot--)
                        if (run.Bag[slot].Code is "C02" or "C22" or "C25" or "C29" or "C30") run.Use(slot);
                run.Roll();
            }

            if (roundBefore != 3 || run.AwaitingVerdict) continue;
            if (run.Ante != anteBefore || run.State is Phase.Won or Phase.Lost)
            {
                var boss = run.LastBossResult;
                if (boss.Profit >= 3L * boss.Target) triple |= 1 << (anteBefore - 1);
                retained += purchasesThisAnte.Count(run.Licenses.Contains);
                purchasesThisAnte.Clear();
            }
        }
        throw new Exception($"Simulation blieb stehen: Brett {rules.Board}, Wuerfel {rules.Die}, Seed {seed}");
    }

    readonly record struct Result(bool Won, int Ante, int TripleMask, int Purchases, int Retained);
}
