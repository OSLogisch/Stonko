using Stonko;

internal static class DiceVariantCases
{
    public static void Verify(Rules baseRules)
    {
        var board = BoardCatalog.Standard.Apply(baseRules, 0) with { Targets = [1, 1, 1], Capital = 5000 };
        var loadouts = LoadoutCatalog.Standard;
        var catalog = ShopCatalog.Items.ToDictionary(item => item.Code!);

        Run Upgrade(int die, int variant, int[] faces, Action<Run>? prepare = null, Item[]? items = null)
        {
            var config = loadouts.Apply(board, 0, die - 1) with { Faces = faces, Stock = items ?? [] };
            var run = new Run(config, 4);
            prepare?.Invoke(run);
            while (run.Ante < 3)
            {
                if (run.State == Phase.Shop)
                {
                    if (run.Bag.Count == 0 && items is { Length: > 0 })
                        for (int slot = 0; slot < items.Length; slot++) run.Buy(slot);
                    run.Leave();
                }
                else
                {
                    if (die == 7 && run.NeedsDieSetup) Require(run.SetMold(2, 1), "prepare Formwandler");
                    if (die == 8 && run.NeedsDieSetup) Require(run.AnnounceFace(faces[0]), "prepare Auftrag");
                    run.Roll();
                }
            }
            Require(run.UpgradeDie(variant), $"unlock W{die:00}/{variant}");
            return run;
        }

        static void BuyFirst(Run run)
        {
            run.Roll();
            Require(run.Build(), "buy first road");
        }

        var standard = Upgrade(1, 1, [1]);
        Require(standard.UseDiePerk(), "Tempomat chooses 3");
        standard.Roll();
        Require(standard.LastRoll == 3, "Tempomat result");
        standard = Upgrade(1, 2, [2]);
        standard.Roll();
        Require(standard.LastIncome == 18, "Trinkgeld first 2");
        standard.Roll();
        Require(standard.LastIncome == 10, "Trinkgeld paid once per result");

        var shortTrip = Upgrade(2, 1, [1], r => { BuyFirst(r); Require(r.Build(), "buy house"); });
        shortTrip.Roll();
        Require(shortTrip.LastIncome == 37, "Hausbesuch waives house penalty");
        shortTrip = Upgrade(2, 2, [3]);
        shortTrip.Roll();
        Require(shortTrip.UseDiePerk() && shortTrip.Position == 4 && shortTrip.LastIncome == 5 && !shortTrip.UseDiePerk(),
            "Bremsprobe adds a landing without a new face");

        var express = Upgrade(3, 1, [4]);
        Require(express.UseDiePerk(), "Schnellzug chooses 6");
        express.Roll();
        Require(express.LastRoll == 6, "Schnellzug result");
        express = Upgrade(3, 2, [1], BuyFirst, [catalog["C02"]]);
        Require(express.Use(0), "skip first road with Express");
        express.Roll();
        Require(express.LastIncome == 19, "Panoramafenster and Express add 60 percentage points");

        var contrast = Upgrade(4, 1, [1]);
        Require(contrast.PreviewDie() && contrast.UseDiePerk(), "Pendel flips preview");
        contrast.Roll();
        Require(contrast.LastRoll == 6, "Pendel result");
        contrast = Upgrade(4, 2, [1, 6], items: [catalog["C06"], catalog["C06"]]);
        Require(contrast.Use(0, parameter: 1), "choose 1");
        contrast.Roll();
        Require(contrast.Use(0, parameter: 6), "choose 6");
        contrast.Roll();
        Require(contrast.LastIncome == 80, "Spitze and Kontrast both pay on 1-6");

        var even = Upgrade(5, 1, [2]);
        Require(even.PreviewDie() && even.UseDiePerk(), "Spurwechsel");
        even.Roll();
        Require(even.Position == 1 && even.LastRoll == 2, "Spurwechsel alters only distance");
        even = Upgrade(5, 2, [2], items: [catalog["C31"]]);
        even.Roll();
        Require(even.Use(0, 3), "buy skipped odd street");
        even.Roll();
        Require(even.LastIncome == 15, "Durchmarsch pays 15 percent of unbuilt Zunftweg");

        var side = Upgrade(6, 1, [1], r => { BuyFirst(r); r.Roll(); Require(r.Build(), "buy second road"); });
        side.Roll();
        side.Roll();
        Require(side.LastIncome == 61, "Zickzack multiplies second own landing before Marktsteg cash");
        side = Upgrade(6, 2, [1]);
        side.Roll();
        Require(side.BuyViaSideDoor(2) && side.Level(1) == 0 && side.Level(2) == 1 && !side.BuyViaSideDoor(0),
            "Seitentür purchases adjacent property instead");

        var mold = Upgrade(7, 1, [1, 1, 2, 3, 4, 5]);
        Require(mold.SetMold(2, 1) && mold.SetMold(3, 1) && !mold.SetMold(4, 1), "Gussform changes two sides");
        mold = Upgrade(7, 2, [1, 1, 2, 1, 1, 1]);
        Require(mold.SetMold(2, 1) && mold.PreviewDie() && mold.UseDiePerk() && !mold.UseDiePerk(),
            "Ausschuss rerolls a duplicate only once");

        var contract = Upgrade(8, 1, [2], r => { Require(r.AnnounceFace(2), "first order"); BuyFirst(r); });
        Require(contract.AnnounceFace(2), "Großauftrag selection");
        contract.Roll();
        Require(contract.LastIncome == 80, "Großauftrag amplifies the hit landing");
        contract = Upgrade(8, 2, [2]);
        Require(contract.AnnounceFace(2), "Abonnement selection");
        contract.Roll();
        Require(contract.LastIncome == 35, "first Abonnement hit");
        contract.Roll();
        Require(contract.LastIncome == 35, "second Abonnement hit");
        Console.WriteLine("Alle 16 Würfelvarianten einzeln geprüft.");
    }

    static void Require(bool condition, string rule)
    {
        if (!condition) throw new Exception(rule);
    }
}
