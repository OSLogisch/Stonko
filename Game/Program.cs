using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Stonko;

using var city = new City(args.Length > 0 ? int.Parse(args[0]) : Random.Shared.Next());
city.Run();

sealed class City : Game
{
    readonly GraphicsDeviceManager graphics;
    readonly Rules baseRules = Rules.Load();
    readonly BoardCatalog boards = BoardCatalog.Standard;
    Rules rules;
    readonly CatalogSection[] catalog;
    const int CatalogPageSize = 9;
    int catalogSection, catalogPage, siteChoice, streetChoice;
    bool showingCatalog;
    CityProgress progress = new();
    readonly Color ink = new(13, 23, 38), panel = new(28, 44, 64), mint = new(90, 241, 180),
        gold = new(255, 204, 91), gray = new(165, 188, 208), white = new(242, 249, 255);
    readonly Color[] accents = [new(76, 202, 255), new(169, 219, 112), new(225, 145, 255)];
    SpriteBatch batch = null!;
    Texture2D dot = null!, atlas = null!;
    SpriteFont font = null!;
    static readonly string SavePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Stonko", "run.json");
    static readonly string ProfilePath = Path.Combine(Path.GetDirectoryName(SavePath)!, "cities.json");
    int seed, cityIndex;
    bool choosingBoard;
    bool choosingCity = true, profileDirty;
    Run run;
    KeyboardState previous;
    string notice = "";
    bool dirty = true;

    public City(int seed)
    {
        graphics = new(this) { PreferredBackBufferWidth = 1200, PreferredBackBufferHeight = 720 };
        Window.Title = "STONKO";
        TargetElapsedTime = TimeSpan.FromSeconds(1.0 / 30);
        Activated += (_, _) => dirty = true;
        Window.ClientSizeChanged += (_, _) => dirty = true;
        this.seed = seed;
        rules = baseRules;
        catalog = CatalogSection.FromRules(baseRules);
        run = new(rules, seed);
        streetChoice = 0;
        try
        {
            using var file = File.OpenRead(ProfilePath);
            progress = CityProgress.Load(file);
        }
        catch (FileNotFoundException) { }
        catch (DirectoryNotFoundException) { }
        catch (Exception error) when (StorageError(error))
        {
            notice = "Stadtfortschritt konnte nicht geladen werden";
        }
    }
    protected override void LoadContent()
    {
        batch = new(GraphicsDevice);
        dot = new(GraphicsDevice, 1, 1);
        dot.SetData(new[] { Color.White });
        atlas = new(GraphicsDevice, 256, 7);
        font = Pixel.Create(atlas);
    }
    protected override void UnloadContent()
    {
        batch.Dispose();
        atlas.Dispose();
        dot.Dispose();
    }

    protected override void Update(GameTime time)
    {
        var keys = Keyboard.GetState();
        if (IsActive && keys != previous)
        {
            foreach (var key in keys.GetPressedKeys())
            {
                if (previous.IsKeyDown(key)) continue;
                dirty = true;
                notice = "";
                if (key == Keys.Escape && !showingCatalog) Exit();
                else if (!Act(key)) notice = "Aktion nicht moeglich";
                break;
            }
        }
        previous = keys;
        if (!dirty) SuppressDraw();
    }

    static bool StorageError(Exception error) =>
        error is IOException or UnauthorizedAccessException or InvalidDataException
            or System.Text.Json.JsonException;

    static void WriteFile(string path, Action<Stream> write)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        string temporary = path + ".tmp";
        using (var file = File.Create(temporary)) write(file);
        File.Move(temporary, path, overwrite: true);
    }

    void RecordVictory()
    {
        profileDirty |= progress.RecordVictory(cityIndex, run);
        if (!profileDirty) return;
        try
        {
            WriteFile(ProfilePath, progress.Save);
            profileDirty = false;
            notice = "Stadtfortschritt gespeichert";
        }
        catch (Exception error) when (StorageError(error))
        {
            notice = "Stadtfortschritt konnte nicht gespeichert werden";
        }
    }

    bool SaveOrLoad(bool save)
    {
        try
        {
            if (save)
            {
                WriteFile(SavePath, run.Save);
                notice = "Spielstand gespeichert";
                RecordVictory();
            }
            else
            {
                using var file = File.OpenRead(SavePath);
                using var copy = new MemoryStream();
                file.CopyTo(copy);
                string rulesId = Stonko.Run.SavedRulesId(copy);
                for (int index = 0; progress.Available(index); index++)
                for (int board = -1; board < boards.Boards.Length; board++)
                {
                    var candidate = Configuration(index, board);
                    if (!Stonko.Run.MatchesRules(candidate, rulesId))
                    {
                        candidate = Configuration(index, board, legacyShop: true);
                        if (!Stonko.Run.MatchesRules(candidate, rulesId)) continue;
                    }
                    copy.Position = 0;
                    run = Stonko.Run.Load(candidate, copy, out seed);
                    cityIndex = index;
                    rules = candidate;
                    choosingCity = choosingBoard = false;
                    notice = "Spielstand geladen";
                    RecordVictory();
                    return true;
                }
                throw new InvalidDataException("Spielregeln fehlen.");
            }
        }
        catch (Exception error) when (StorageError(error))
        {
            notice = save ? "Speichern fehlgeschlagen" : "Kein lesbarer Spielstand";
        }
        return true;
    }

    Rules Configuration(int city, int board, bool legacyShop = false)
    {
        var difficulty = CityProgress.Cities[city].Apply(baseRules);
        if (board < 0) return difficulty;
        var configuration = boards.Apply(difficulty, board);
        return legacyShop ? configuration : ShopCatalog.Apply(configuration);
    }

    bool BoardAvailable(int index) => (uint)index < boards.Boards.Length
        && index <= progress.Cleared + (progress.Cleared == CityProgress.Cities.Count ? 1 : 0);

    bool Act(Keys key)
    {
        if (key == Keys.K || (showingCatalog && key == Keys.Escape))
        {
            showingCatalog = !showingCatalog;
            return true;
        }
        if (showingCatalog) return BrowseCatalog(key);
        if (key == Keys.F9) return SaveOrLoad(false);
        if (choosingCity)
        {
            int index = (int)key - (int)Keys.D1;
            if (!progress.Available(index)) return false;
            cityIndex = index;
            choosingCity = false;
            choosingBoard = true;
            return true;
        }
        if (choosingBoard)
        {
            if (key == Keys.Back)
            {
                choosingBoard = false;
                choosingCity = true;
                return true;
            }
            int index = (int)key - (int)Keys.D1;
            if (!BoardAvailable(index)) return false;
            rules = Configuration(cityIndex, index);
            run = new(rules, seed);
            streetChoice = 0;
            choosingBoard = false;
            return true;
        }
        if (key == Keys.F6) return SaveOrLoad(true);
        int n = (int)key - (int)Keys.D1;
        if (run.State is Phase.Won or Phase.Lost)
        {
            if (key == Keys.M)
            {
                choosingCity = true;
                return true;
            }
            if (key == Keys.Enter && run.StartEndless())
            {
                notice = "Endless gestartet";
                return true;
            }
            if (key != Keys.R && key != Keys.N) return false;
            if (key == Keys.N) seed = Random.Shared.Next();
            run = new(rules, seed);
            streetChoice = 0;
            return true;
        }
        if (run.State == Phase.Shop)
        {
            if (key == Keys.Enter) { run.Leave(); return true; }
            if (key == Keys.F7)
            {
                for (int offset = 1; offset <= 3; offset++)
                {
                    int pick = (siteChoice + offset) % 3;
                    if (run.SiteType(5 + pick * 5) == 0) continue;
                    siteChoice = pick;
                    return true;
                }
                return false;
            }
            if (key == Keys.F8) return run.UpgradeSite(5 + siteChoice * 5);
            if (key == Keys.R) return run.Refresh();
            if (key >= Keys.F1 && key <= Keys.F5) return run.Drop(key - Keys.F1);
            return run.Buy(n);
        }
        if (key == Keys.Tab)
            return run.PendingFace == 0 ? run.PreviewCampusRoll() : run.RerollCampus();
        if (key == Keys.Space)
        {
            int ante = run.Ante;
            run.Roll();
            if (run.State == Phase.Won) RecordVictory();
            if (run.Ante != ante) notice = $"Boss {ante} besiegt!";
            return true;
        }
        if (key == Keys.B && rules.Map[run.Position] > 0) return run.Build();
        if (key == Keys.OemOpenBrackets || key == Keys.OemCloseBrackets)
        {
            int direction = key == Keys.OemOpenBrackets ? -1 : 1;
            for (int distance = 1; distance < rules.Map.Length; distance++)
            {
                int tile = (streetChoice + direction * distance + rules.Map.Length) % rules.Map.Length;
                if (rules.Map[tile] <= 0 || run.Level(tile) == 0) continue;
                streetChoice = tile;
                return true;
            }
            return false;
        }
        if (key >= Keys.F1 && key <= Keys.F3)
            return run.Use(key - Keys.F1, streetChoice == 0 ? run.Position : streetChoice);
        return rules.Map[run.Position] < 0 && run.Build(n);
    }

    void Box(int x, int y, int w, int h, Color color) => batch.Draw(dot, new Rectangle(x, y, w, h), color);
    void Label(int x, int y, string text, Color color, int scale = 2) =>
        batch.DrawString(font, text.ToUpperInvariant().Replace("Ä", "AE").Replace("Ö", "OE").Replace("Ü", "UE").Replace("ẞ", "SS").Replace("ß", "SS").Replace("×", "X").Replace("–", "-"), new Vector2(x, y), color, 0, Vector2.Zero, scale, SpriteEffects.None, 0);

    protected override void Draw(GameTime time)
    {
        dirty = false;
        GraphicsDevice.Clear(ink);
        var view = GraphicsDevice.Viewport;
        float scale = Math.Min(view.Width / 1200f, view.Height / 720f);
        batch.Begin(samplerState: SamplerState.PointClamp, transformMatrix: Matrix.CreateScale(scale, scale, 1));
        Label(24, 25, "STONKO", mint, 5);
        if (showingCatalog)
        {
            DrawCatalog();
            batch.End();
            return;
        }
        if (choosingCity)
        {
            Label(24, 130, "Stadt waehlen", white, 4);
            for (int i = 0; i < CityProgress.Cities.Count; i++)
            {
                var difficulty = CityProgress.Cities[i];
                string status = i < progress.Cleared ? " - BESIEGT" :
                    progress.Available(i) ? "" : " - GESPERRT";
                Label(24, 210 + 50 * i,
                    $"{i + 1}  {difficulty.Name}   {difficulty.TargetPercent}% BOSSZIEL{status}",
                    progress.Available(i) ? mint : gray, 3);
            }
            Label(24, 420, "[K] Katalog   [F9] Spielstand laden   [ESC] Ende", gray);
            Label(24, 660, notice, gold);
            batch.End();
            return;
        }
        if (choosingBoard)
        {
            Label(24, 130, "Brett waehlen", white, 4);
            for (int i = 0; i < boards.Boards.Length; i++)
            {
                var board = boards.Boards[i];
                bool available = BoardAvailable(i);
                Label(24, 210 + 72 * i, $"{i + 1}  {board.Name}{(available ? "" : " / GESPERRT")}",
                    available ? mint : gray, 3);
                Label(24, 242 + 72 * i, board.Description, gray, 1);
            }
            Label(24, 620, "[BACKSPACE] Staedte   [K] Katalog", gray);
            Label(24, 660, notice, gold);
            batch.End();
            return;
        }
        Label(260, 32, run.Endless ? $"ENDLESS {run.Ante}" : $"ANTE {run.Ante}/7", white, 3);
        Label(480, 32, run.Round == 3 ? "BOSS" : $"EQUIP {run.Round}/2", gold, 3);
        Label(852, 26, $"${run.Money}", mint, 4);
        if (run.State == Phase.Shop) Shop();
        else Board();
        Sidebar();
        Label(24, 680, $"{CityProgress.Cities[cityIndex].Name}    SEED {seed}    K KATALOG    ESC ENDE", gray);
        Label(850, 680, notice, gold);
        batch.End();
    }

    bool BrowseCatalog(Keys key)
    {
        int section = (int)key - (int)Keys.D1;
        if ((uint)section < catalog.Length)
        {
            catalogSection = section;
            catalogPage = 0;
            return true;
        }

        int lastPage = Math.Max(0, (catalog[catalogSection].Entries.Length - 1) / CatalogPageSize);
        if (key == Keys.Left && catalogPage > 0) catalogPage--;
        else if (key == Keys.Right && catalogPage < lastPage) catalogPage++;
        else return false;
        return true;
    }

    void DrawCatalog()
    {
        Label(24, 112, "Katalog", white, 4);
        for (int i = 0; i < catalog.Length; i++)
            Label(24 + 164 * i, 180, $"{i + 1} {catalog[i].Name}", i == catalogSection ? mint : gray);

        var entries = catalog[catalogSection].Entries;
        int first = catalogPage * CatalogPageSize;
        int count = Math.Min(CatalogPageSize, entries.Length - first);
        for (int i = 0; i < count; i++)
        {
            int y = 235 + 42 * i;
            Box(24, y, 1152, 36, panel);
            Label(38, y + 10, entries[first + i].Name, white);
            Label(360, y + 10, entries[first + i].Description, gray, 1);
        }

        if (entries.Length > CatalogPageSize)
        {
            int pages = (entries.Length + CatalogPageSize - 1) / CatalogPageSize;
            Label(24, 638, $"[PFEILE] Seite {catalogPage + 1}/{pages}", gray);
        }
        Label(24, 680, "[K / ESC] Zurueck", gray);
    }

    void Board()
    {
        for (int i = 0; i < rules.Map.Length; i++)
        {
            int col = i < 7 ? i : i < 11 ? 6 : i < 17 ? 16 - i : 0;
            int row = i < 7 ? 0 : i < 11 ? i - 6 : i < 17 ? 4 : 20 - i;
            int x = 24 + col * 114, y = 90 + row * 114, id = rules.Map[i], level = run.Level(i);
            bool here = i == run.Position;
            var color = id > 0 ? accents[(id - 1) % accents.Length] : id == 0 ? mint : gold;
            if (here) Box(x - 3, y - 3, 114, 114, mint);
            else if (i == streetChoice && i != 0) Box(x - 2, y - 2, 112, 112, gold);
            Box(x, y, 108, 108, panel);
            Box(x, y, 108, 5, color);
            Label(x + 7, y + 15, $"{i:00}", gray);
            if (here) Label(x + 58, y + 15, "DU", mint);
            string name = id == 0 ? "Start" : id > 0 ? run.StreetAt(i)?.Name ?? rules.Districts[id - 1].Name : level == 0 ? "Bauplatz" : "Infra";
            Label(x + 6, y + 43, name, color, 1);
            if (id > 0)
            {
                Label(x + 6, y + 69, level == 0 ? $"${run.Price(i)}" : $"+{run.Rent(i)}", level == 0 ? gray : mint);
                for (int j = 0; j < level; j++) Box(x + 6 + j * 22, y + 92, 18, 7, mint);
            }
            else if (id < 0 && level > 0) Label(x + 6, y + 76, rules.Sites[level - 1].Name, white, 1);
        }
        if (run.State is Phase.Won or Phase.Lost)
        {
            Label(166, 252, run.State == Phase.Won ? "SIEG!" : "ZIEL VERFEHLT", gold, 4);
            Label(166, 324, $"Bossgewinn {run.Profit} / {run.Target}", white);
            if (run.State == Phase.Won) Label(166, 370, "[ENTER] Endless spielen", mint);
            Label(166, 414, "[R] Wiederholen   [N] Neuer Seed   [M] Staedte", mint);
            return;
        }
        Label(160, 210, $"Wurf {run.LastRoll}    +{run.LastIncome}    {run.Next}", gray);
        if (run.CanUseCampus || run.PendingFace > 0)
            Label(160, 238, run.PendingFace == 0 ? "[TAB] Campus-Wurf zeigen" :
                $"Vorschau {run.PendingFace}   {(run.CanUseCampus ? "[TAB] Neuwurf" : "")}", mint);
        else if (run.Direction < 0) Label(160, 238, "Richtung 19 bis 1", mint);
        Label(160, 270, "[LEER] Wuerfeln", white, 3);
        if (rules.CatalogShop)
        {
            int selected = streetChoice == 0 ? run.Position : streetChoice;
            string name = run.StreetAt(selected)?.Name ?? "";
            Label(160, 468, $"[  ] Ziel fuer Artikel {name}", gray);
        }
        int pos = run.Position, field = rules.Map[pos], lv = run.Level(pos);
        if (field < 0 && lv == 0)
        {
            for (int i = 0; i < rules.Sites.Length; i++)
            {
                var s = rules.Sites[i];
                Label(160, 330 + i * 40, $"[{i + 1}] {s.Name} ${run.SitePrice(i)}  {s.Hint}", gold);
            }
        }
        else if (field > 0)
        {
            var d = rules.Districts[field - 1];
            Label(160, 330, $"{run.StreetAt(pos)?.Name ?? d.Name} / Miete {run.Rent(pos)} / Basis {d.Rent}", gray);
            if (run.StreetAt(pos) is { } street) Label(160, 360, street.Description, gray, 1);
            Label(160, 394, lv == rules.Levels.Length ? "Voll ausgebaut" : $"[B] {rules.Levels[lv]} ${run.Price(pos)}", gold, 3);
        }
        else
        {
            Label(160, 340, field == 0 ? "Eine Runde bis Start. Shop nach Equip." : rules.Sites[lv - 1].Hint, white);
            Label(160, 395, "Kaufe Felder. Erreiche das Bossziel.", gray);
        }
    }

    void Shop()
    {
        Label(24, 98, "MARKT", gold, 3);
        Label(420, 102, "[ENTER] Weiter", mint);
        if (run.CanRefresh) Label(600, 102, "[R] Neu ziehen $20", mint);
        for (int i = 0; i < run.OfferCount; i++)
        {
            if (run.Offer(i) is not { } item) continue;
            int y = 150 + i * 50;
            Box(24, y, 790, 46, panel);
            var color = run.Available(i) ? item.Single ? gold : white : gray;
            Label(34, y + 6, $"[{i + 1}] {item.Name}", color);
            Label(490, y + 6, item.Single ? "Einmal" : $"Lizenz {item.Rarity}", color, 1);
            Label(675, y + 6, run.Available(i) ? $"${run.OfferPrice(i)}" : "Belegt", color);
            Label(34, y + 27, item.Hint, color, 1);
        }
        Label(24, 620, "[F1-F5] Lizenz ablegen ohne Erstattung", gray);
        int tile = 5 + siteChoice * 5, type = run.SiteType(tile);
        if (type > 0 || run.SiteType(5) > 0 || run.SiteType(10) > 0 || run.SiteType(15) > 0)
            Label(24, 650, type == 0 ? "[F7] Anlage waehlen" : run.SiteUpgraded(tile)
                ? $"[F7] Anlage {tile} {rules.Sites[type - 1].Name} ausgebaut"
                : $"[F7] Anlage {tile} {rules.Sites[type - 1].Name}   [F8] Ausbau ${Stonko.Run.SiteUpgradePrice}", gold);
    }

    void Sidebar()
    {
        Box(840, 90, 336, 564, panel);
        Label(856, 112, "Rundengewinn", gray);
        Label(856, 146, $"${run.Profit}", white, 3);
        Label(856, 198, $"Bossziel ${run.Target}", gold);
        Box(856, 230, 300, 8, ink);
        Box(856, 230, (int)Math.Min(300, 300L * run.Profit / run.Target), 8, run.Round == 3 ? mint : gray);
        Label(856, 266, $"Lizenzen {run.Licenses.Count}/5", mint);
        for (int i = 0; i < run.Licenses.Count; i++)
        {
            var item = run.Licenses[i];
            Label(856, 300 + i * 34, $"F{i + 1} {item.Name}", white);
            if (item.Code is { } code) Label(1120, 304 + i * 34, code, gray, 1);
        }
        Label(856, 482, $"Einmal {run.Bag.Count}/3", gold);
        for (int i = 0; i < run.Bag.Count; i++)
        {
            var item = run.Bag[i];
            Label(856, 518 + i * 34, $"{(run.State == Phase.Shop ? "  " : "F" + (i + 1))} {item.Name}", white);
            if (item.Code is { } code) Label(1120, 522 + i * 34, code, gray, 1);
        }
    }
}
