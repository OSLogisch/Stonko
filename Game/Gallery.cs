#if GALLERY
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Stonko;
using Microsoft.Xna.Framework.Input;

sealed partial class City
{
    RenderTarget2D galleryOutput = null!;
    void AudioCheck()
    {
        LoadAudio();
        if(samples.Count!=37 || loops.Count!=3) throw new InvalidOperationException("Audio assets");
        foreach(var sample in samples.Where(x=>!loops.ContainsKey(x.Key)))
        {
            Cue(sample.Key);
            Thread.Sleep(120);
        }
        for(int i=0;i<3;i++)
        {
            if(i==1)
            {
                screen=Screen.Game;
                choosingCity=false;
                rules=loadouts.Apply(Configuration(0,0),0,0);
                run=new(rules,77);
            }
            if(i==2) for(int k=0;k<40 && run.State==Phase.Play;k++) run.Roll();
            for(int j=0;j<25;j++) { Mix(); Thread.Sleep(33); }
            string name=new[]{"menu","run","shop"}[i];
            if(current!=name || loops[name].State!=Microsoft.Xna.Framework.Audio.SoundState.Playing)
                throw new InvalidOperationException(name);
            Console.WriteLine($"{name} playing");
        }
    }
    void ProfileBoard(RenderTarget2D target)
    {
        GraphicsDevice.SetRenderTarget(target);
        var time = new GameTime();
        Draw(time);
        var idle = GraphicsDevice.Metrics;
        for (int i = 0; i < 300; i++)
        {
            TickAnimation();
            if (dirty) throw new InvalidOperationException("Idle board requested redraw");
        }
        travel = 3;
        motion = 18;
        var started = System.Diagnostics.Stopwatch.GetTimestamp();
        long allocated = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 18; i++)
        {
            TickAnimation();
            if (!dirty) throw new InvalidOperationException("Missing motion frame");
            Draw(time);
        }
        allocated = GC.GetAllocatedBytesForCurrentThread() - allocated;
        var elapsed = System.Diagnostics.Stopwatch.GetElapsedTime(started);
        var end = GraphicsDevice.Metrics;
        GraphicsDevice.SetRenderTarget(null);
        TickAnimation();
        if (dirty || motion != 0 || end.DrawCount - idle.DrawCount != 18 * (crt == 0 ? 1 : 6))
            throw new InvalidOperationException("Camera did not settle in 18 frames");
        Console.WriteLine($"Board {rules.Board}: 300 idle camera ticks with plan frozen, 0 redraws; 18 frames, " +
            $"{end.DrawCount - idle.DrawCount} draw calls, {end.PrimitiveCount - idle.PrimitiveCount} primitives, " +
            $"{allocated / 18} managed bytes/frame, {elapsed.TotalMilliseconds / 18:F2} ms/frame submission");
    }

    // Built only for CI. Render the production draw path without touching player saves.
    void Gallery()
    {
        using var target = new RenderTarget2D(GraphicsDevice, 1200, 720);
        galleryOutput = target;
        void Capture(string name)
        {
            GraphicsDevice.SetRenderTarget(target);
            Draw(new GameTime());
            GraphicsDevice.SetRenderTarget(null);
            using var file = File.Create(name + ".png");
            target.SaveAsPng(file, 1200, 720);
        }

        void CheckMenu(Screen expected)
        {
            if (screen != expected || showingCatalog) throw new InvalidOperationException($"Expected {expected}");
            Capture($"menu-{expected}");
            Navigate(Keys.D3);
            if (!showingCatalog) throw new InvalidOperationException("Catalog");
            Navigate(Keys.Escape);
            foreach (var (key, page) in new[] { (Keys.D4, Screen.Awards), (Keys.D5, Screen.Stats), (Keys.D6, Screen.Options) })
            {
                Navigate(key);
                if (screen != page || showingCatalog) throw new InvalidOperationException($"Expected {page}");
                Capture($"{expected}-{page}");
                if (screen == Screen.Options)
                {
                    int original = crt;
                    for (int i=0;i<3;i++)
                    {
                        Navigate(Keys.C);
                        Capture($"{expected}-crt-{crt}");
                    }
                    if (original != crt) throw new InvalidOperationException("CRT toggle");
                    Navigate(Keys.Enter);
                    if (animate) throw new InvalidOperationException("Motion toggle");
                    Navigate(Keys.Enter);
                }
                Navigate(Keys.Escape);
                if (screen != expected) throw new InvalidOperationException($"Return to {expected}");
            }
        }
        pointerX = 100;
        pointerY = 338;
        Capture("menu-hover");
        pointerX = pointerY = -1;
        transition = 6;
        Capture("menu-transition");
        transition = 0;
        CheckMenu(Screen.Home);
        Navigate(Keys.Enter);
        Capture("setup-city");
        Navigate(Keys.D1);
        Capture("setup-board");
        Navigate(Keys.D1);
        if (setupPage != 1) throw new InvalidOperationException("Figure selection");
        for (int i = 0; i < 12; i++)
            if (LoadoutIndex(92+i%4*170,180+i/4*176) != i) throw new InvalidOperationException("Figure hit area");
        for (choice = 0; choice < loadouts.Figures.Length; choice++) Capture($"setup-figure-{choice}");
        choice = 0;
        Navigate(Keys.Enter);
        if (setupPage != 2) throw new InvalidOperationException("Die selection");
        for (choice = 0; choice < loadouts.Dice.Length; choice++) Capture($"setup-die-{choice}");
        choice = 0;
        Navigate(Keys.Enter);
        Navigate(Keys.Escape);
        CheckMenu(Screen.Pause);
        Navigate(Keys.Escape);
        if (screen != Screen.Game || !Playing) throw new InvalidOperationException("Resume");
        for (int i = 0; i < boards.Boards.Length; i++)
        {
            rules = loadouts.Apply(Configuration(0, i), i, i);
            run = new(rules, seed);
            distance = 0;
            Capture($"district-{i+1}");
            if (i == 0)
            {
                planTick = 150;
                Capture("plan-pan");
                planTick = 0;
            }
            ProfileBoard(target);
            travel = 3;
            motion = 9;
            Capture($"motion-{i+1}");
            motion = 0;
            if (i == 0)
            {
                overlay = 1; Capture("city-map");
                overlay = 2; Capture("controls");
                overlay = 0;
                HandleAction(Keys.Space);
                distance = run.Position;

                payout = 15;
                Capture("earnings");
                payout = 0;
            }
        }
        distance = 0;
        showingCatalog = true;
        searching = true;
        UpdateCatalogSearch("L5");
        Capture("catalog-search");
        searching = false;
        UpdateCatalogSearch("");
        for (catalogSection = 0; catalogSection < catalog.Length; catalogSection++)
        {
            for (catalogPage = 0; catalogPage * CatalogPageSize < CatalogEntries.Length; catalogPage++)
                Capture($"collection-{catalogSection+1}-{catalogPage+1}");
        }
        catalogSection = catalogPage = 0;
        showingCatalog = false;
        // Use normal city rules and input for the extra captures.
        rules=Configuration(0,0) with { CatalogShop=false, Faces=[1],Capital=650,
            Stock=ShopCatalog.Items.Where(i=>i.Code is "L09" or "L11" or "L89").ToArray() };
        run=new(rules,77);
        run.Roll();
        if(!run.Build()) throw new InvalidOperationException("Income setup");
        while(run.State==Phase.Play) run.Roll();
        for(int i=0;i<3;i++) if(!run.Buy(i)) throw new InvalidOperationException("Income cards");
        run.Leave();
        animate=true;
        HandleAction(Keys.Space);
        if(entries.Sum(e=>e.Cash)!=run.Money-cashBefore) throw new InvalidOperationException("Receipt");
        distance=run.Position;
        payout=Duration-6;
        Capture("income-1");
        while(payout>30 && ActiveSlot()<0) payout--;
        if(ActiveSlot()<0) throw new InvalidOperationException("Missing license");
        Capture("income-2");
        payout=15;
        Capture("income-3");
        entries=[];
        payout=0;
        rules=loadouts.Apply(Configuration(0,0),0,0);
        bool eventSeen=false,wonLot=false,folded=false;
        for(int s=1;s<=100 && !(eventSeen && wonLot && folded);s++)
        {
            run=new(rules,s);
            for(int k=0;k<50 && run.State==Phase.Play;k++)
            {
                int count=run.EventCount;
                if(!Navigate(Keys.Space)) throw new InvalidOperationException("Roll");
                distance=run.Position;
                if(!eventSeen && run.EventCount>count)
                {
                    eventOpen=eventSeen=true;
                    Capture("event");
                    Navigate(Keys.Enter);
                }
            }
            if(!run.CanBid) continue;
            Navigate(Keys.M);
            if(!shopMap) throw new InvalidOperationException("Map");
            Capture("shop-map");
            Navigate(Keys.Escape);
            Navigate(Keys.A);
            if(!auction) throw new InvalidOperationException("Auction");
            if(!folded)
            {
                Capture("auction");
                Navigate(Keys.F);
                Capture("auction-fold");
                folded=true;
            }
            else
            {
                while(run.CanBid)
                {
                    Navigate(Keys.D1);
                    if(!Navigate(Keys.Enter)) throw new InvalidOperationException("Bid");
                    bump=0;
                    if(!run.Lot!.Closed) Capture("auction-bid");
                }
                Capture("auction-win");
                wonLot=true;
            }
            Navigate(Keys.Enter);
            if(auction || !run.Lot!.Closed) throw new InvalidOperationException("Return to market");
            if(wonLot)
            {
                run.Buy(0);
                run.Buy(4);
                Capture("market-owned");
            }
        }
        if(!eventSeen || !wonLot || !folded) throw new InvalidOperationException("Missing encounters");
        foreach (bool win in new[] { false, true })
        {
            rules = loadouts.Apply(Configuration(0, 0), 0, 0) with
            {
                Targets = Enumerable.Repeat(win ? 1 : 999999, 7).ToArray(),
                Capital = 5000, Faces = [1,1,1,1,1,1]
            };
            run = new(rules, seed);
            for (int step = 0; step < 1500 && run.State is Phase.Shop or Phase.Play; step++)
            {
                if (run.State == Phase.Shop)
                {
                    if (win && run.Ante == 1 && run.Round == 1)
                    {
                        Capture("market");
                        for(int i=0;i<StockCount;i++)
                        {
                            var hit=Rack(i).Center;
                            if (OfferSlot(hit.X,hit.Y)!=i) throw new InvalidOperationException("Market hit area");
                        }
                        Navigate(Keys.Tab);
                        if (marketFocus!=0) throw new InvalidOperationException("Keyboard offer focus");
                        Capture("market-focus");
                        marketFocus=-1;
                        pointerX=Rack(0).Center.X;
                        pointerY=Rack(0).Center.Y;
                        Capture("market-hover");
                        pointerX = pointerY = -1;
                        for (int i = 0; i < run.OfferCount; i++) run.Buy(i);
                    }
                    run.Leave();
                    if (win && run.Ante == 1)
                    {
                        if (run.Round == 3) screen = Screen.Boss;
                        Capture(run.Round == 3 ? "boss" : "inventory");
                        if (screen == Screen.Game)
                        {
                            hover = 0;
                            Capture("license-hover");
                            hover = 5;
                            Capture("article-hover");
                            hover = -1;
                        }
                        screen = Screen.Game;
                    }
                }
                else if (run.CanChooseDieUpgrade)
                {
                    if (win) Capture("upgrade");
                    run.UpgradeDie(1);
                }
                else if (run.AwaitingJunction) run.ResolveJunction(false);
                else if (run.AwaitingVerdict) run.ResolveVerdict();
                else run.Roll();
            }
            if (run.State != (win ? Phase.Won : Phase.Lost)) throw new InvalidOperationException("Gallery outcome");
            if (win) progress.RecordVictory(0, run);
            Capture(win ? "victory" : "defeat");
        }
        choosingCity = choosingReward = true;
        Capture("rewards");
        choosingCity = choosingReward = false;
        if (!run.StartEndless()) throw new InvalidOperationException("Endless");
        Capture("endless");
    }
}
#endif
