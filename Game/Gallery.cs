#if GALLERY
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Stonko;

sealed partial class City
{
    // Built only for CI. Render the production draw path without touching player saves.
    void Gallery()
    {
        using var target = new RenderTarget2D(GraphicsDevice, 1200, 720);
        void Capture(string name)
        {
            GraphicsDevice.SetRenderTarget(target);
            Draw(new GameTime());
            GraphicsDevice.SetRenderTarget(null);
            using var file = File.Create(name + ".png");
            target.SaveAsPng(file, 1200, 720);
        }

        foreach (var menu in new[] { Screen.Home, Screen.Pause, Screen.Stats, Screen.Options, Screen.Awards })
        {
            screen = menu;
            Capture($"menu-{menu}");
        }
        screen = Screen.Game;
        Capture("setup-city");
        choosingCity = false;
        choosingBoard = true;
        Capture("setup-board");
        choosingBoard = false;
        setupPage = 1;
        for (choice = 0; choice < loadouts.Figures.Length; choice++) Capture($"setup-figure-{choice}");
        setupPage = 2;
        for (choice = 0; choice < loadouts.Dice.Length; choice++) Capture($"setup-die-{choice}");
        choice = 0;
        setupPage = 0;
        for (int i = 0; i < boards.Boards.Length; i++)
        {
            rules = loadouts.Apply(Configuration(0, i), i, i);
            run = new(rules, seed);
            Capture($"district-{i+1}");
            if (i == 0)
            {
                overlay = 1; Capture("city-map");
                overlay = 2; Capture("controls");
                overlay = 0;
                run.Roll();
                gain = run.LastIncome;
                payout = 15;
                Capture("earnings");
                payout = 0;
            }
        }
        showingCatalog = true;
        for (catalogSection = 0; catalogSection < catalog.Length; catalogSection++)
        {
            for (catalogPage = 0; catalogPage * CatalogPageSize < CatalogEntries.Length; catalogPage++)
                Capture($"collection-{catalogSection+1}-{catalogPage+1}");
        }
        catalogSection = catalogPage = 0;
        showingCatalog = false;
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
                        for (int i = 0; i < run.OfferCount; i++) run.Buy(i);
                    }
                    run.Leave();
                    if (win && run.Ante == 1)
                    {
                        if (run.Round == 3) screen = Screen.Boss;
                        Capture(run.Round == 3 ? "boss" : "inventory");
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
