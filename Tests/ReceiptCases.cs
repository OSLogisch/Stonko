using Stonko;

static class ReceiptCases
{
    public static void Verify(Rules rules)
    {
        var stock=ShopCatalog.Items.ToDictionary(x=>x.Code!);
        var fixture=BoardCatalog.Standard.Apply(rules,0) with
        {
            Capital=1500,Faces=[1],Stock=[stock["L09"],stock["L11"],stock["L89"],stock["L36"]]
        };
        var run=new Run(fixture,77);
        void Check(Action act)
        {
            int cash=run.Money,progress=run.Profit;
            run.BeginReceipt();
            act();
            run.EndReceipt();
            if(run.Receipt.Sum(x=>(long)x.Cash)!=run.Money-cash ||
                run.Receipt.Sum(x=>(long)x.Progress)!=run.Profit-progress)
                throw new Exception("Unreconciled action");
        }
        Check(()=>run.Roll());
        Check(()=>run.Build());
        Check(()=>run.Rent(1));
        if(run.Receipt.Count!=0) throw new Exception("Preview booked");
        while(run.State==Phase.Play) run.Roll();
        for(int i=0;i<3;i++) Check(()=>run.Buy(i));
        run.Leave();
        using var memory=new MemoryStream();
        run.Save(memory);
        memory.Position=0;
        var twin=Run.Load(fixture,memory,out _);
        Check(()=>run.Roll());
        twin.Roll();
        if(run.Money!=twin.Money || run.Profit!=twin.Profit || run.Position!=twin.Position ||
            !run.Receipt.Any(e=>e.Source=="L09" && e.Detail=="x2.4") ||
            !run.Receipt.Any(e=>e.Source=="L11" && e.Detail=="+12%") ||
            !run.Receipt.Any(e=>e.Source=="Echo" && e.Cash>0)) throw new Exception("Receipt chain");
        Console.WriteLine($"L09/L11/L89, Seed 77: {string.Join(", ",run.Receipt.Select(e=>e.Source+" "+(e.Detail ?? e.Cash.ToString())))} = {run.LastIncome}");
        while(run.State==Phase.Play) run.Roll();
        Check(()=>run.Buy(3));
        Check(()=>run.Drop(0));
        if(run.Receipt.Single().Cash!=stock["L09"].Cost/2) throw new Exception("Sale");
        for(int seed=0;seed<50;seed++)
        {
            run=new Run(ShopCatalog.Apply(fixture),seed);
            for(int j=0;j<5;j++) Check(()=>run.Roll());
            if(run.LastEvent==1 && run.Receipt.Any(x=>x.Cash==-15)) return;
        }
        throw new Exception("Missing fee");
    }
}
