using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Stonko;

using var city = new City(args.Length > 0 ? int.Parse(args[0]) : Random.Shared.Next());
city.Run();

sealed partial class City : Game
{
    readonly GraphicsDeviceManager graphics;
    readonly Rules baseRules = Rules.Load();
    readonly BoardCatalog boards = BoardCatalog.Standard;
    readonly LoadoutCatalog loadouts = LoadoutCatalog.Standard;
    Rules rules;
    readonly CatalogSection[] catalog;
    const int CatalogPageSize = 6;
    int catalogSection, catalogPage, siteChoice, streetChoice, firstTarget, articleChoice = -1, shopPage;
    bool swapping;
    bool marking;
    bool showingCatalog, searching;
    string catalogQuery = "";
    CatalogEntry[] searchResults = [];
    CityProgress progress = new();
    readonly Color ink = new(20, 24, 38), panel = new(39, 49, 84), mint = new(75, 243, 182),
        gold = new(255, 204, 91), gray = new(182, 205, 221), white = new(255, 246, 222);
    readonly Color[] accents = [new(76, 202, 255), new(169, 219, 112), new(225, 145, 255)];
    SpriteBatch batch = null!;
    SpriteFont font = null!;
    static readonly string SavePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Stonko", "run.json");
    static readonly string ProfilePath = Path.Combine(Path.GetDirectoryName(SavePath)!, "cities.json");
    int seed, cityIndex;
    bool choosingBoard, choosingReward;
    int setupPage, boardIndex, figureIndex, dieIndex, choice, prototypeSide, moldSide = -1;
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
        picture = new(GraphicsDevice,1200,720);
        glow = new(GraphicsDevice,300,180);
        using var stream = File.OpenRead(Path.Combine(AppContext.BaseDirectory, "Harbor.png"));
        harbor = Texture2D.FromStream(GraphicsDevice, stream);
        font = Pixel.Create(harbor);
        IsMouseVisible = true;
    }
    protected override void UnloadContent()
    {
        picture.Dispose();
        glow.Dispose();
        batch.Dispose();
        harbor.Dispose();
    }

    protected override void Update(GameTime time)
    {
#if GALLERY
        if (dirty) { Gallery(); Exit(); return; }
#endif
        var keys = Keyboard.GetState();
        int from = run.Position, previousRound = run.Round, previousMoney = run.Money;
        var oldRun = run;
        var page = (screen, showingCatalog, choosingCity, choosingBoard, setupPage, run.State);
        if (transition > 0) { transition--; dirty = true; }
        if (animate && IsActive && (screen == Screen.Game || showingCatalog) && ++planTick % 5 == 0) { planTick %= 9600; dirty = true; }
        UpdateHud(ref keys);
        if (IsActive && keys != previous)
        {
            foreach (var key in keys.GetPressedKeys())
            {
                if (previous.IsKeyDown(key)) continue;
                dirty = true;
                notice = "";
                if (!Navigate(key)) notice = "Aktion nicht moeglich";
                else if (screen == Screen.Game && !choosingCity && !choosingBoard && setupPage == 0 && !showingCatalog)
                {
                    profileDirty |= progress.RecordAchievements(run);
                    if (run.State == Phase.Won) RecordVictory();
                    else StoreProfile();
                }
                break;
            }
        }
        if (oldRun == run && previousRound != 3 && run.Round == 3 && run.State == Phase.Play)
            screen = Screen.Boss;
        if (oldRun == run && animate && Playing && run.Money > previousMoney)
        {
            gain = run.Money - previousMoney;
            payout = 32;
        }
        if (oldRun != run) { motion = payout = 0; overlay = 0; distance = run.Position; }
        else if (run.Position != from)
        {
            travel = (run.Position - from + 20) % 20;
            if (travel > 10) travel -= 20;
            distance = (distance + travel + 400) % 400;
            motion = animate ? 18 : 0;
        }
        // A shop replaces the board. Never replay the last roll when leaving it.
        if (run.State == Phase.Shop) motion = payout = 0;
        if (!animate) transition = 0;
        else if (page != (screen, showingCatalog, choosingCity, choosingBoard, setupPage, run.State)) transition = 7;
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
        StoreProfile();
    }

    void StoreProfile()
    {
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
                var config = Stonko.Run.SavedConfiguration(copy);
                if ((uint)config.Board > boards.Boards.Length || (uint)config.Figure > loadouts.Figures.Length
                    || (uint)config.Die > loadouts.Dice.Length || (config.Figure == 0) != (config.Die == 0)
                    || config.Figure > 0 && config.Board == 0)
                    throw new InvalidDataException("Unbekannte Ausstattung.");
                for (int index = 0; progress.Available(index); index++)
                for (int board = -1; board < boards.Boards.Length; board++)
                {
                    if (config.Board > 0 && board != config.Board - 1) continue;
                    var candidate = Configuration(index, board);
                    if (config.Figure > 0) candidate = loadouts.Apply(candidate, config.Figure - 1, config.Die - 1);
                    if (!Stonko.Run.MatchesRules(candidate, config.RulesId))
                    {
                        candidate = candidate with { BossRule = BossRule.None };
                        if (!Stonko.Run.MatchesRules(candidate, config.RulesId))
                        {
                            candidate = Configuration(index, board, legacyShop: true);
                            if (!Stonko.Run.MatchesRules(candidate, config.RulesId)) continue;
                        }
                    }
                    copy.Position = 0;
                    run = Stonko.Run.Load(candidate, copy, out seed);
                    cityIndex = index;
                    rules = candidate;
                    choosingCity = choosingBoard = false;
                    setupPage = 0;
                    streetChoice = 0;
                    articleChoice = -1;
                    swapping = marking = choosingReward = false;
                    shopPage = 0;
                    moldSide = -1;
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
            return false;
        }
        return true;
    }

    Rules Configuration(int city, int board, bool legacyShop = false)
    {
        var difficulty = CityProgress.Cities[city].Apply(baseRules);
        if (board < 0) return difficulty;
        var configuration = boards.Apply(difficulty, board);
        return legacyShop ? configuration : ShopCatalog.Apply(configuration) with
        {
            BossRule = CityProgress.Cities[city].Restriction
        };
    }

    bool BoardAvailable(int index) => (uint)index < boards.Boards.Length
        && progress.Unlocked(RewardCategory.Board, index);

    bool Act(Keys key)
    {
        if ((key == Keys.K && !searching) || (showingCatalog && key == Keys.Escape && !searching))
        {
            showingCatalog = !showingCatalog;
            return true;
        }
        if (showingCatalog) return BrowseCatalog(key);
        if (key == Keys.F9) { SaveOrLoad(false); return true; }
        if (choosingCity)
        {
            if (choosingReward && key == Keys.Back) { choosingReward = false; return true; }
            if (choosingReward)
            {
                int category = (int)key - (int)Keys.D1;
                if (!ClaimReward(category)) return false;
                if (progress.Pending == 0) choosingReward = false;
                return true;
            }
            if (progress.Pending > 0 && key == Keys.P) { choosingReward = true; return true; }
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
            boardIndex = index;
            choice = 0;
            setupPage = 1;
            choosingBoard = false;
            return true;
        }
        if (setupPage != 0) return ChooseLoadout(key);
        if (key == Keys.F6) { SaveOrLoad(true); return true; }
        int n = (int)key - (int)Keys.D1;
        if (run.AwaitingTrade)
            return key == Keys.Back ? run.ResolveTrade(-1) : n is >= 0 and < 3 && run.ResolveTrade(n);
        if (run.AwaitingVerdict)
            return key == Keys.Enter ? run.ResolveVerdict() : n is >= 0 and < 5 && run.ResolveVerdict(n);
        if (run.AwaitingJunction)
            return (key is Keys.Y or Keys.Enter) && run.ResolveJunction(key == Keys.Y);
        if (swapping)
        {
            if (MoveTarget(key)) return true;
            swapping = false;
            if (key == Keys.Back) return true;
            return key == Keys.Enter && run.SwapForRound(firstTarget, ArticleTarget);
        }
        if (marking)
        {
            marking = false;
            if (key == Keys.Back) return true;
            return n is >= 0 and < 5 && run.MarkLicense(n, ArticleTarget);
        }
        if (articleChoice >= 0)
        {
            int slot = articleChoice;
            if (key == Keys.Back) { articleChoice = -1; return true; }
            if (run.ArticleTargetKind(slot) == "Neues Zielfeld")
            {
                if (MoveTarget(key)) return true;
                if (key != Keys.Enter) return false;
                articleChoice = -1;
                return run.Use(slot, ArticleTarget, firstTarget);
            }
            articleChoice = -1;
            return n is >= 0 and < 6 && run.Use(slot, ArticleTarget, n + 1);
        }
        if (run.State is Phase.Won or Phase.Lost)
        {
            if (run.State == Phase.Won && ClaimReward(n)) return true;
            if (run.State == Phase.Won && progress.Pending > 0) return false;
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
        if (rules.Figure == 9 && key is (Keys.PageDown or Keys.PageUp))
        {
            prototypeSide = (prototypeSide + (key == Keys.PageDown ? 1 : 5)) % 6;
            return true;
        }
        if (rules.Figure == 9 && key is (Keys.OemPlus or Keys.OemMinus))
            return run.SchedulePrototype(prototypeSide, key == Keys.OemPlus ? 1 : -1);
        if (run.State == Phase.Shop)
        {
            if (key == Keys.Enter) { run.Leave(); shopPage = 0; return true; }
            if (MoveTarget(key)) return true;
            if (key == Keys.Left && shopPage > 0) { shopPage--; return true; }
            if (key == Keys.Right && (shopPage + 1) * 9 < run.OfferCount) { shopPage++; return true; }
            if (key is (Keys.D1 or Keys.D2 or Keys.D3) && IsControl) return run.TakeCreativeItem(n);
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
            if (key >= Keys.F1 && key <= Keys.F5)
            {
                int slot = key - Keys.F1;
                if (IsControl) return run.MoveLicense(slot, IsShift ? 1 : -1);
                return IsShift ? run.Refine(slot) : run.Drop(slot);
            }
            if (key is Keys.Z or Keys.X or Keys.C) return UseArticle(key == Keys.Z ? 0 : key == Keys.X ? 1 : 2);
            if (IsShift && (uint)n < 9) return run.SwapFigureOffer(n + 9 * shopPage);
            return n >= 0 && run.Buy(n + 9 * shopPage);
        }
        if (run.CanChooseDieUpgrade) return n is 0 or 1 && run.UpgradeDie(n + 1);
        if (rules.Die == 8 && run.NeedsDieSetup && (uint)n < 6) return run.AnnounceFace(n + 1);
        if (rules.Die == 7 && key == Keys.G) { moldSide = -2; return true; }
        if (moldSide != -1 && (uint)n < 6)
        {
            if (moldSide == -2) { moldSide = n; return true; }
            int side = moldSide;
            moldSide = -1;
            return run.SetMold(side, n + 1);
        }
        if (key == Keys.Tab)
            return run.PendingFace == 0 ? run.PreviewDie() : run.RerollCampus();
        if (key == Keys.D) return run.UseDiePerk();
        if (key == Keys.U) return run.ToggleOverdraft();
        if (key == Keys.V) return run.UseTransfer();
        if (key == Keys.M) { marking = true; return true; }
        if (key == Keys.H) { firstTarget = ArticleTarget; swapping = true; return true; }
        if (key == Keys.Q) return run.BuyViaSideDoor(run.Position - 1);
        if (key == Keys.E) return run.BuyViaSideDoor(run.Position + 1);
        if (key == Keys.T && rules.Figure == 3) return run.ToggleCourier(streetChoice);
        if (key == Keys.T && rules.Figure == 6) return run.StopAtSite(siteChoice * 5 + 5);
        if (rules.Figure == 6 && key is Keys.PageDown or Keys.PageUp)
        {
            siteChoice = (siteChoice + (key == Keys.PageDown ? 1 : 2)) % 3;
            return true;
        }
        if (key is Keys.OemPlus or Keys.OemMinus)
        {
            int change = key == Keys.OemPlus ? 1 : -1;
            return IsShift ? run.AdjustShortcut(change) : run.ShiftByFigure(change);
        }
        if (key == Keys.Space)
        {
            if (run.NeedsDieSetup) return false;
            int ante = run.Ante;
            run.Roll();
            if (run.Ante != ante) notice = $"Boss {ante} besiegt!";
            return true;
        }
        if (key == Keys.B && run.DistrictAt(run.Position) > 0) return run.Build();
        if (MoveTarget(key)) return true;
        if (key >= Keys.F1 && key <= Keys.F3)
            return UseArticle(key - Keys.F1);
        return run.DistrictAt(run.Position) < 0 && run.Build(n);
    }

    bool ClaimReward(int category)
    {
        if ((uint)category >= 3 || !progress.CanClaim((RewardCategory)category)) return false;
        int reward = progress.Claim((RewardCategory)category);
        profileDirty = true;
        StoreProfile();
        notice = category switch
        {
            0 => boards.Boards[reward].Name,
            1 => loadouts.Figures[reward].Name,
            _ => loadouts.Dice[reward].Name
        };
        return true;
    }

    string RewardChoices() => $"Praemie  {(progress.CanClaim(RewardCategory.Board) ? "[1] Brett  " : "")}" +
        $"{(progress.CanClaim(RewardCategory.Figure) ? "[2] Figur  " : "")}" +
        (progress.CanClaim(RewardCategory.Die) ? "[3] Wuerfel" : "");

    int ArticleTarget => streetChoice == 0 ? run.Position : streetChoice;

    bool MoveTarget(Keys key)
    {
        if (key is not (Keys.OemOpenBrackets or Keys.OemCloseBrackets)) return false;
        int direction = key == Keys.OemOpenBrackets ? -1 : 1;
        int tile = (ArticleTarget + direction + rules.Map.Length) % rules.Map.Length;
        streetChoice = tile == 0 ? (direction > 0 ? 1 : rules.Map.Length - 1) : tile;
        return true;
    }

    bool UseArticle(int slot)
    {
        if (run.ArticleTargetKind(slot) is not null)
        {
            articleChoice = slot;
            firstTarget = ArticleTarget;
            return true;
        }
        return run.Use(slot, ArticleTarget);
    }

    bool IsControl => Keyboard.GetState().IsKeyDown(Keys.LeftControl) || Keyboard.GetState().IsKeyDown(Keys.RightControl);
    bool IsShift => Keyboard.GetState().IsKeyDown(Keys.LeftShift) || Keyboard.GetState().IsKeyDown(Keys.RightShift);

    bool ChooseLoadout(Keys key)
    {
        if (key == Keys.Back)
        {
            if (--setupPage == 0) choosingBoard = true;
            choice = 0;
            return true;
        }
        int count = setupPage == 1 ? loadouts.Figures.Length : loadouts.Dice.Length;
        if (key is Keys.Left or Keys.Up or Keys.Right or Keys.Down)
        {
            int step = key switch { Keys.Down => 4, Keys.Up => -4, Keys.Right => 1, _ => -1 };
            choice = (choice + count + step) % count;
            return true;
        }
        if (key != Keys.Enter || !progress.Unlocked(setupPage == 1 ? RewardCategory.Figure : RewardCategory.Die, choice))
            return false;
        if (setupPage == 1)
        {
            figureIndex = choice;
            setupPage++;
            choice = 0;
        }
        else
        {
            dieIndex = choice;
            rules = loadouts.Apply(Configuration(cityIndex, boardIndex), figureIndex, dieIndex);
            run = new(rules, seed);
            streetChoice = siteChoice = prototypeSide = 0;
            moldSide = -1;
            setupPage = 0;
        }
        return true;
    }

    void DrawLoadout()
    {
        bool figures = setupPage == 1;
        int count = figures ? loadouts.Figures.Length : loadouts.Dice.Length;
        Label(24, 130, figures ? "Figur wählen" : "Würfel wählen", mint, 4);
        for (int i = 0; i < count; i++)
        {
            int x = 24 + i%4 * 282, y = 198 + i/4 * LoadoutHeight;
            bool open = progress.Unlocked(figures ? RewardCategory.Figure : RewardCategory.Die, i);
            string name = figures ? loadouts.Figures[i].Name : loadouts.Dice[i].Name;
            bool focus = Over(x,y,282,LoadoutHeight);
            var print = Prints[i];
            Frame(x,y,274,LoadoutHeight-8,Color.Lerp(ink,print,focus || i == choice ? .52f : .26f),i == choice ? gold : print);
            int h = LoadoutHeight-16;
            Box(x+5,y+4,66,h,Color.Lerp(ink,print,.76f));
            for (int row=0; row<h-6; row+=8)
                Box(x+5,y+6+row,66,3,ink*.22f);
            Box(x+71,y+4,2,h,print);

            Sprite(i*32,figures ? 780 : 812,32,32,x+8,y+(figures ? 8 : 24),2);
            Label(x+78,y+18,name,open ? white : gray,name.Length <= 15 ? 2 : 1);
            if (figures) Label(x+78,y+39,loadouts.Figures[i].Appearance,gold,1);
            else Label(x+78,y+54,string.Join(" ",loadouts.Dice[i].Faces),gold);
            Label(x+78,y+LoadoutHeight-37,open ? i == choice ? "Ausgewählt" : "Frei" : "Gesperrt",open ? mint : gray,1);
        }
        Frame(22, 480, 1156, 138, panel, blue);
        Sprite(choice*32, figures ? 780 : 812, 32, 32, 36, 498, 3);
        if (figures)
        {
            var figure = loadouts.Figures[choice];
            Label(150, 510, figure.Appearance, mint);
            Paragraph(150, 546, figure.Description, white, 84);
        }
        else
        {
            var die = loadouts.Dice[choice];
            Paragraph(150, 490, $"Seiten {string.Join(" ", die.Faces)}  {die.Description}", white, 84);
            Paragraph(150, 534, die.UpgradeA, mint, 84);
            Paragraph(150, 578, die.UpgradeB, gold, 84);
        }
        Label(24, 626, "[PFEILE] Auswahl   [ENTER] Bestätigen   [BACKSPACE] Zurück", gray);
    }

    void Box(int x, int y, int w, int h, Color color) => batch.Draw(harbor, new Rectangle(x, y, w, h), Pixel.Solid, color);
    void Label(int x, int y, string text, Color color, int scale = 2)
    {
        string caption = DisplayText(text);
        if (scale >= 3)
        {
            batch.DrawString(font, caption, new Vector2(x+1,y+scale), Color.Black * .55f, 0, Vector2.Zero, scale, SpriteEffects.None, 0);
            batch.DrawString(font, caption, new Vector2(x+scale/3,y), color, 0, Vector2.Zero, scale, SpriteEffects.None, 0);
        }
        batch.DrawString(font, caption, new Vector2(x,y), color, 0, Vector2.Zero, scale, SpriteEffects.None, 0);
    }

    protected override void Draw(GameTime time)
    {
        dirty = false;
        if (crt != 0) GraphicsDevice.SetRenderTarget(picture);
        GraphicsDevice.Clear(ink);
        var view = GraphicsDevice.Viewport;
        float scale = Math.Min(view.Width / 1200f, view.Height / 720f);
        batch.Begin(samplerState: SamplerState.PointClamp, transformMatrix: Matrix.CreateTranslation(transition * transition / 3, 0, 0) * Matrix.CreateScale(scale, scale, 1));
        if (screen == Screen.Game || showingCatalog) CityPlan();
        if (!showingCatalog && screen != Screen.Game) { DrawMenu(); FinishFrame(); return; }
        if (!Playing)
        {
            Box(0,0,1200,720,ink*.55f);
            Box(12, 12, 1176, 72, panel);
            Logo(24, 22);
            if (showingCatalog || choosingCity || choosingBoard || setupPage != 0)
                Scene(772, 12, 400, 72, showingCatalog ? Math.Max(0, rules.Board-1) : setupPage != 0 ? boardIndex : 0);
        }
        if (showingCatalog)
        {
            DrawCatalog();
            FinishFrame();
            return;
        }
        if (choosingCity)
        {
            Label(24, 130, "Run / Schwierigkeit", white, 4);
            for (int i = 0; i < CityProgress.Cities.Count; i++)
            {
                var difficulty = CityProgress.Cities[i];
                string status = i < progress.Cleared ? " - BESIEGT" :
                    progress.Available(i) ? "" : " - GESPERRT";
                Frame(20, 198 + 50 * i, 740, 46, Over(0, 198 + 50*i, 760, 50) ? blue : panel, progress.Available(i) ? gold : gray);
                Sprite(i*32,812,32,32,31,205+50*i,1);
                Label(76, 210 + 50 * i,
                    $"{i + 1}  {difficulty.Name}   {difficulty.TargetPercent}% BOSSZIEL{status}",
                    progress.Available(i) ? mint : gray, 3);
            }
            Scene(772, 126, 400, 260, 0);
            for (int k = 0; k < 3; k++)
            {
                Sprite(800,120,68,110,772+132*k,256,1);
                Sprite(800,120,68,110,836+132*k,256,1);
                Building(48-k,774+132*k,148,2);
            }
            if (!choosingReward)
            {
                Frame(24, 516, 1148, 110, panel, blue);
                Label(44, 535, "Sieben Antes / Je zwei Vorrunden und eine Bossrunde", gold);
                Label(44, 576, "Nur der Gewinn der Bossrunde zählt für das Ziel. Ein Sieg öffnet die nächste Stadt.", white);
            }
            if (!choosingReward) Label(24, 420, "[K] Katalog   [F9] Spielstand laden   [ESC] Menue", gray);
            if (choosingReward)
            {
                Frame(20, 396, 1158, 224, panel, gold);
                Label(48, 428, "Gewinnpraemie", white, 3);
                Label(48, 486, RewardChoices(), gold);
                Label(48, 550, "[Backspace] Zurück", gray);
                Sprite(0, 780, 32, 32, 858, 444, 4);
                Sprite(0, 812, 32, 32, 1000, 444, 4);
            }
            else if (progress.Pending > 0) Label(24, 464, "[P] Gewinnpraemie waehlen", gold);
            Label(24, 660, notice, gold);
            FinishFrame();
            return;
        }
        if (choosingBoard)
        {
            Label(24, 130, "Brett wählen", white, 4);
            for (int i = 0; i < boards.Boards.Length; i++)
            {
                var board = boards.Boards[i];
                bool available = BoardAvailable(i);
                Frame(18, 200 + 72*i, 1164, 70, Over(0, 202 + 72*i, 1200, 72) ? blue : panel, available ? blue : ink);
                Scene(24, 202 + 72 * i, 132, 66, i);
                Label(170, 207 + 72 * i, $"{i + 1}  {board.Name}{(available ? "" : " / GESPERRT")}",
                    available ? mint : gray, 3);
                Paragraph(170, 231 + 72 * i, board.Description, gray, 82);
            }
            Label(24, 620, "[BACKSPACE] Staedte   [K] Katalog", gray);
            Label(24, 660, notice, gold);
            FinishFrame();
            return;
        }
        if (setupPage != 0)
        {
            DrawLoadout();
            FinishFrame();
            return;
        }
        if (run.State != Phase.Shop) { HarborBoard(); FinishFrame(); return; }
        Label(260, 32, run.Endless ? $"ENDLESS {run.Ante}" : $"ANTE {run.Ante}/7", white, 3);
        Label(480, 32, run.Round == 3 ? "BOSS" : $"EQUIP {run.Round}/2", gold, 3);
        Label(852, 26, $"${run.Money}", mint, 4);
        Shop();
        Sidebar();
        Label(24, 680, $"{CityProgress.Cities[cityIndex].Name}    SEED {seed}    K KATALOG    ESC PAUSE", gray);
        Label(850, 680, notice, gold, 1);
        FinishFrame();
    }

    CatalogEntry[] CatalogEntries => catalogQuery.Length == 0 ? catalog[catalogSection].Entries : searchResults;

    bool BrowseCatalog(Keys key)
    {
        if (searching && catalogQuery.Length >= 70 && key is >= Keys.A and <= Keys.Z or >= Keys.D0 and <= Keys.D9 or Keys.Space) return true;
        if (key == Keys.OemQuestion)
        {
            searching = !searching;
            return true;
        }
        if (searching)
        {
            if (key == Keys.Escape || key == Keys.Enter)
            {
                searching = false;
                if (key == Keys.Escape) UpdateCatalogSearch("");
                return true;
            }
            if (key == Keys.Back)
            {
                if (catalogQuery.Length > 0) UpdateCatalogSearch(catalogQuery[..^1]);
                return true;
            }
            if (key is >= Keys.A and <= Keys.Z) { UpdateCatalogSearch(catalogQuery + key); return true; }
            if (key is >= Keys.D0 and <= Keys.D9)
            {
                UpdateCatalogSearch(catalogQuery + (key - Keys.D0));
                return true;
            }
            if (key == Keys.Space) { UpdateCatalogSearch(catalogQuery + " "); return true; }
        }
        int section = (int)key - (int)Keys.D1;
        if ((uint)section < catalog.Length)
        {
            catalogSection = section;
            UpdateCatalogSearch("");
            return true;
        }

        int lastPage = Math.Max(0, (CatalogEntries.Length - 1) / CatalogPageSize);
        if (key == Keys.Left && catalogPage > 0) catalogPage--;
        else if (key == Keys.Right && catalogPage < lastPage) catalogPage++;
        else return false;
        return true;
    }

    void UpdateCatalogSearch(string query)
    {
        catalogPage = 0;
        catalogQuery = query;
        searchResults = query.Length == 0 ? [] : catalog.SelectMany(section => section.Entries)
            .Where(entry => SearchText(entry.Name).Contains(query, StringComparison.OrdinalIgnoreCase)
                || SearchText(entry.Description).Contains(query, StringComparison.OrdinalIgnoreCase)).ToArray();
    }

    static string DisplayText(string text) => text.ToUpperInvariant()
        .Replace("ẞ", "SS").Replace("ß", "SS").Replace("×", "X").Replace("–", "-");

    static string SearchText(string text) => text.ToUpperInvariant().Replace("Ä", "AE").Replace("Ö", "OE")
        .Replace("Ü", "UE").Replace("ẞ", "SS").Replace("ß", "SS").Replace("×", "X").Replace("–", "-");

    void Paragraph(int x, int y, string text, Color color, int columns, int rows = 3, int size = 2)
    {
        string line = DisplayText(text);
        for (int row = 0; row < rows; row++)
        {
            if (line.Length <= columns)
            {
                Label(x, y, line, color, size);
                return;
            }
            int cut = line.LastIndexOf(' ', columns);
            if (cut <= 0) cut = columns;
            Label(x, y, line[..cut], color, size);
            line = line[cut..].TrimStart();
            y += size * 9;
        }
#if GALLERY
        if (line.Length > 0) throw new InvalidDataException($"Catalog overflow: {text}");
#endif
    }

    void DrawCatalog()
    {
        Label(24, 112, "Katalog", white, 4);
        Label(236, 119, catalogQuery.Length > 0 ? "Suche" : catalog[catalogSection].Name, mint, 3);
        Label(1000, 119, $"{CatalogEntries.Length} Einträge", gray);
        for (int i = 0; i < catalog.Length; i++)
        {
            bool active = i == catalogSection || Over(24+126*i,164,126,36);
            Frame(24+126*i,164,124,34,active ? blue : panel,active ? gold : ink);
            Label(30 + 126 * i, 177, $"{i + 1} {catalog[i].Name}", i == catalogSection ? mint : gray, 1);

        }
        if (searching || catalogQuery.Length > 0)
            Label(24, 204, $"Suche: {catalogQuery}{(searching ? " / ENTER" : "")}", mint);
        var entries = CatalogEntries;
        int first = catalogPage * CatalogPageSize;
        int count = Math.Min(CatalogPageSize, entries.Length - first);
        for (int i = 0; i < count; i++)
        {
            int x = 24 + i%2*580, y = 226 + i/2*134;
            var entry = entries[first + i];
            bool open = entry.Category is not { } category || progress.Unlocked(category, entry.Index);
            bool focus = Over(x,y,572,130);
            Frame(x,y,572,128,focus ? blue : panel,focus ? gold : blue);
            CatalogIcon(entry, first + i, x+10, y+28);
            Label(x+84,y+12,entry.Name,open ? gold : gray,entry.Name.Length > 39 ? 1 : 2);
            Paragraph(x+84,y+32,open ? entry.Description : $"Gesperrt. {entry.Description}",white,39,5);
        }

        if (entries.Length > CatalogPageSize)
        {
            int pages = (entries.Length + CatalogPageSize - 1) / CatalogPageSize;
            Label(24, 638, $"[Links]     [Rechts]     Seite {catalogPage + 1}/{pages}", gray);
        }
        if (entries.Length == 0) Label(24, 236, "Keine Karten gefunden", gray);
        Label(24, 680, "[K / ESC] Zurück   [/] Katalog durchsuchen", gray);
    }

    void Instructions()
    {
        Frame(132, 182, 936, 350, ink, white);
        if (run.State is Phase.Won or Phase.Lost)
        {
            Scene(640, 214, 400, 174, Math.Max(0, rules.Board - 1));
            Building(run.State == Phase.Won ? 48 : Facade(run.Position), 756, 254, 2);
            if (run.State == Phase.Won) Label(790, 304, "STONKO", white);
            Label(166, 252, run.State == Phase.Won ? "SIEG!" : "ZIEL VERFEHLT", gold, 4);
            Label(166, 324, $"Bossgewinn {run.Profit} / {run.Target}", white);
            if (run.State == Phase.Won && progress.Pending == 0) Label(166, 370, "[ENTER] Endless spielen", mint);
            if (progress.Pending == 0 || run.State == Phase.Lost) Label(166, 414, "[R] Wiederholen   [N] Neuer Seed   [M] Staedte", mint);
            if (progress.Pending > 0 && run.State == Phase.Won)
                Label(166, 450, RewardChoices(), gold);
            return;
        }
        if (run.AwaitingVerdict)
        {
            Label(160, 246, "Letzte Instanz", mint, 3);
            Label(160, 300, $"Bossgewinn {run.Profit} / {run.Target}", white);
            Label(160, 336, "[1-5] Lizenz fuer letztes Echo opfern", gold);
            Label(160, 385, "[ENTER] Ohne Opfer pruefen", gray);
            return;
        }
        if (run.AwaitingJunction)
        {
            Label(160, 246, $"Kreisverkehr / geplantes Feld {run.JunctionTarget:00}", mint);
            Label(160, 305, "[Y] Zwei Felder zurueck   [ENTER] Landen", gold);
            return;
        }
        if (run.CanChooseDieUpgrade)
        {
            var die = loadouts.Dice[rules.Die - 1];
            Label(160, 232, "Wuerfelupgrade waehlen", mint, 3);
            Sprite((rules.Die-1)*32,812,32,32,920,196,2);
            Frame(156, 282, 888, 94, panel, blue);
            Frame(156, 390, 888, 94, panel, gold);
            Paragraph(178, 304, $"[1] {die.UpgradeA}", white, 68);
            Paragraph(178, 412, $"[2] {die.UpgradeB}", white, 68);
            return;
        }
        Label(160, 210, $"Wurf {run.LastRoll}    +{run.LastIncome}    {run.Next}", gray);
        if (rules.Die == 8 && run.NeedsDieSetup)
            Label(160, 238, "[1-6] Auftragszahl waehlen", gold);
        else if (rules.Die == 7 && (moldSide != -1 || run.NeedsDieSetup))
            Label(160, 238, moldSide == -2 ? "[1-6] Seite waehlen" : moldSide >= 0
                ? "[1-6] Neuen Wert waehlen" : "[G] Seite umformen", gold);
        else if (run.CanUseCampus || run.PendingFace > 0)
            Label(160, 238, run.PendingFace == 0 ? "[TAB] Campus-Wurf zeigen" :
                $"Vorschau {run.PendingFace}   {(run.CanUseCampus ? "[TAB] Neuwurf" : "")}", mint);
        else if (run.Direction < 0) Label(160, 238, "Richtung 19 bis 1", mint);
        if (rules.Die > 0)
            Label(160, 430, $"{loadouts.Dice[rules.Die - 1].Name}   [TAB] Vorschau   [D] Wuerfelperk" +
                (rules.Die == 6 && run.DieUpgrade == 2 ? "   [Q/E] Nachbar kaufen" : rules.Die == 7 ? "   [G] Form" : ""), gray, 1);
        if (rules.Figure > 0)
            Label(160, 447, $"{loadouts.Figures[rules.Figure - 1].Name}   " + (rules.Figure switch
            {
                3 => "[T] Ziel markieren",
                6 => $"[BILD] Anlage {5 + siteChoice * 5}   [T] Halt",
                9 => $"[BILD] Seite {prototypeSide + 1}   [+/-] Prototyp",
                11 => "[+/-] Weg aendern",
                _ => ""
            }), gray, 1);
        Label(160, 270, "[LEER] Wuerfeln", white, 3);
        if (rules.CatalogShop)
        {
            int selected = ArticleTarget;
            string name = run.StreetAt(selected)?.Name ?? (run.SiteType(selected) > 0 ? rules.Sites[run.SiteType(selected) - 1].Name : "");
            Label(160, 468, $"[  ] Ziel {selected:00} {name}", gray);
            if (swapping) Label(160, 492, "[  ] Zweite Strasse   [ENTER] Brettumbau", gold);
            else if (marking) Label(160, 492, "[1-5] Lizenz fuer Zielmarke", gold);
            else if (articleChoice >= 0) Label(160, 492, $"[{(run.ArticleTargetKind(articleChoice) == "Neues Zielfeld" ? "ENTER" : "1-6")}] " +
                $"{run.ArticleTargetKind(articleChoice)}   [BACKSPACE] Zurück", gold);
            else Label(160, 492, "[M] Marke   [H] Bebauungsplan   [U] Gebuehr   [V] Umstieg   [SHIFT +/-] Abkuerzung", gray, 1);
        }
        int pos = run.Position, field = run.DistrictAt(pos), lv = run.Level(pos);
        if (field < 0 && lv == 0)
        {
            for (int i = 0; i < rules.Sites.Length; i++)
            {
                var s = rules.Sites[i];
                Label(160, 330 + i * 33, $"[{i + 1}] {s.Name} ${run.SitePrice(i)}  {s.Hint}", gold, 1);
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
        Frame(418,88,178,46,Over(420,90,172,42) ? blue : panel,mint);
        Label(424, 103, "[ENTER] Weiter", white);
        if (run.AwaitingTrade)
        {
            Label(24, 165, "Wechselstube", mint, 3);
            for (int i = 0; i < run.TradeCount; i++)
            {
                var item = run.TradeItem(i);
                Frame(24,204+i*74,790,68,panel,mint);
                Card(item,30,206+i*74,2);
                Label(100,215+i*74,$"[{i+1}] {item.Name}",gold);
                Hint(100,239+i*74,item.Hint,white,114);
            }
            Label(24, 450, "[BACKSPACE] Tausch abbrechen", gray);
            return;
        }
        if (run.CanRefresh)
        {
            Frame(602,88,230,46,Over(600,90,230,42) ? blue : panel,gold);
            Label(610,103,"[R] Neu ziehen $20",gold);
        }
        int first = shopPage * 9, count = Math.Min(9, run.OfferCount - first);
        for (int i = 0; i < count; i++)
        {
            int index = first + i;
            if (run.Offer(index) is not { } item) continue;
            int x = 24 + i%3 * 264, y = 145 + i/3 * 135;
            bool focus = Over(x,y,260,131);
            y -= focus ? 5 - pulse*pulse/13 : 0;
            bool available = run.Available(index);
            Color trim = !available ? gray : item.Single ? gold : mint;
            var print = item.Single ? ruby : item.Rarity switch { "G" => blue, "U" => Prints[2], "S" => Prints[3], _ => Prints[4] };
            Frame(x, y, 258, 128, Color.Lerp(ink,print,focus ? .6f : .32f), focus ? white : print);
            Box(x+6,y+5,68,64,print);
            Box(x+6,y+69,246,2,trim);
            Card(item, x+8, y+6, 2);
            Label(x+80, y+15, $"[{i+1}] " + (item.Single ? "Einmal" : $"Lizenz {item.Rarity}"), trim, 1);
            Label(x+80, y+34, available ? $"${run.OfferPrice(index)}" : "Belegt", trim, 3);
            Label(x+10, y+73, item.Name, available ? white : gray, item.Name.Length > 19 ? 1 : 2);
            Paragraph(x+10, y+90, item.Hint, white, 39, 4, 1);
        }
        if (run.OfferCount > 9) Label(24, 557, $"[PFEILE] Seite {shopPage + 1}/{(run.OfferCount + 8) / 9}", mint, 1);
        if (run.CreativeCount > 0)
        {
            string choices = string.Join("   ", Enumerable.Range(0, run.CreativeCount)
                .Select(i => $"[STRG+{i + 1}] {run.CreativeItem(i).Name}"));
            Label(24, 578, $"Gratiswahl  {choices}", gold, 1);
        }
        if (articleChoice >= 0 && run.ArticleTargetKind(articleChoice) == "Neues Zielfeld")
            Label(24, 595, $"[  ] Ziel {ArticleTarget:00}   [ENTER] Tauschen   [BACKSPACE] Zurück", gold, 1);

        Label(24, 615, "[F1-F5] Ablegen   [SHIFT+F1-F5] Veredeln   [Z/X/C] Artikel", gray);
        Label(24, 605, "[STRG+F1-F5] Lizenz nach links   [STRG+SHIFT+F1-F5] Nach rechts", gray, 1);
        if (rules.Figure == 4) Label(24, 635, "[SHIFT+1-9] Angebot tauschen", mint, 1);
        if (rules.Figure == 9) Label(24, 635, $"[BILD] Seite {prototypeSide + 1}   [+/-] Prototyp", mint, 1);
        if (articleChoice >= 0 && run.ArticleTargetKind(articleChoice) != "Neues Zielfeld") Label(24, 635, $"[1-6] {run.ArticleTargetKind(articleChoice)}   [BACKSPACE] Zurück", gold);
        int tile = 5 + siteChoice * 5, type = run.SiteType(tile);
        if (type > 0 || run.SiteType(5) > 0 || run.SiteType(10) > 0 || run.SiteType(15) > 0)
            Label(24, 650, type == 0 ? "[F7] Anlage waehlen" : run.SiteUpgraded(tile)
                ? $"[F7] Anlage {tile} {rules.Sites[type - 1].Name} ausgebaut"
                : $"[F7] Anlage {tile} {rules.Sites[type - 1].Name}   [F8] Ausbau ${Stonko.Run.SiteUpgradePrice}", gold);
    }

    void Sidebar()
    {
        Frame(840, 90, 336, 564, panel, blue);
        Label(856, 112, "Rundengewinn", gray);
        Label(856, 146, $"${run.Profit}", white, 3);
        Label(856, 191, $"Bossziel ${run.Target}", gold);
        if (run.BossRestriction.Length > 0) Label(856, 215, run.BossRestriction, gold, 1);
        Box(856, 230, 300, 8, ink);
        Box(856, 230, (int)Math.Min(300, 300L * run.Profit / run.Target), 8, run.Round == 3 ? mint : gray);
        if (!run.AwaitingTrade && Over(24,145,790,405))
        {
            int slot = OfferSlot(pointerX,pointerY) + shopPage*9;
            if (slot < run.OfferCount && run.Offer(slot) is { } offer)
            {
                Frame(850,249,316,394,ink,offer.Single ? gold : mint);
                Card(offer,928,267,5);
                Label(864,441,offer.Name,gold,offer.Name.Length <= 23 ? 2 : 1);
                Paragraph(864,476,offer.Hint,white,24,8);
                return;
            }
        }
        if (run.Licenses.Count == 0) Sprite(800, 260, 160, 82, 848, 296, 2);
        Label(856, 266, $"Lizenzen {run.Licenses.Count}/5", mint);
        for (int i = 0; i < run.Licenses.Count; i++)
        {
            var item = run.Licenses[i];
            Card(item, 844, 291 + i * 34, 1);
            Label(880, 300 + i * 34, $"F{i + 1} {item.Name}", white, 1);
            int refine = run.RefinementPrice(i);
            if (refine >= 0) Label(1085, 304 + i * 34, $"+8 / ${refine}", gold, 1);
            else if (item.Code is { } code) Label(1120, 304 + i * 34, code, gray, 1);
        }
        Label(856, 482, $"Einmal {run.Bag.Count}/3", gold);
        for (int i = 0; i < run.Bag.Count; i++)
        {
            var item = run.Bag[i];
            Card(item, 844, 509 + i * 34, 1);
            Label(880, 518 + i * 34, $"{(run.State == Phase.Shop ? "ZXC"[i].ToString() : "F" + (i + 1))} {item.Name}", white, 1);
            if (item.Code is { } code) Label(1120, 522 + i * 34, code, gray, 1);
        }
    }
}
