using Stonko;

internal static class BalanceExamples
{
    public static void Print(Rules rules)
    {
        // Fixed board and loadout isolate parity from random offers.
        var board=BoardCatalog.Standard.Apply(rules,0) with { Capital=2500 };
        var assets=ShopCatalog.Items.ToDictionary(i=>i.Code!);
        foreach(string[] build in new[]{new[]{"L65","L17","L11"},new[]{"L65","L17","C02"}})
        {
            var fixture=LoadoutCatalog.Standard.Apply(board,0,4) with
                { Faces=[2], Stock=build.Select(code=>assets[code]).ToArray() };
            var run=new Run(fixture,77);
            while(run.State==Phase.Play)
            {
                if(run.DistrictAt(run.Position)>0 && !run.Build()) throw new Exception("Build");
                run.Roll();
            }
            for(int i=0;i<3;i++) if(!run.Buy(i)) throw new Exception("Buy");
            run.Leave();
            if(run.Bag.Count>0 && !run.Use(0)) throw new Exception("Shift");
            while(run.State==Phase.Play) run.Roll();
            Console.WriteLine($"W05 {string.Join("/",build)} fixed 2, round 2 profit {run.Profit}");
        }
        var bids=new List<(string Category,int Price)>();
        for(int seed=1;seed<=500;seed++)
        {
            var run=new Run(ShopCatalog.Apply(board),seed);
            while(run.State==Phase.Play) run.Roll();
            if(run.Lot is not {} lot) continue;
            while(!lot.Closed)
                if(!run.Bid(lot.Price+1)) throw new Exception("Bid");
            bids.Add((lot.Category,lot.Price));
        }
        foreach(var group in bids.GroupBy(b=>b.Category))
            Console.WriteLine($"{group.Key} N={group.Count()} mean winning price {group.Average(x=>x.Price):F1}");
    }
}
