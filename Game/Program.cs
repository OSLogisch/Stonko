using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Stonko;

using var city = new City(args.Length > 0 ? int.Parse(args[0]) : Random.Shared.Next());
city.Run();

sealed class City : Game
{
    readonly GraphicsDeviceManager graphics;
    readonly Rules rules = Rules.Load();
    readonly Color ink = new(13, 23, 38), panel = new(28, 44, 64), mint = new(90, 241, 180),
        gold = new(255, 204, 91), gray = new(165, 188, 208), white = new(242, 249, 255);
    readonly Color[] accents = [new(76, 202, 255), new(169, 219, 112), new(225, 145, 255)];
    SpriteBatch batch = null!;
    Texture2D dot = null!, atlas = null!;
    SpriteFont font = null!;
    static readonly string SavePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Stonko", "run.json");
    int seed;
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
        run = new(rules, seed);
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
                if (key == Keys.Escape) Exit();
                else if (!Act(key)) notice = "Aktion nicht moeglich";
                break;
            }
        }
        previous = keys;
        if (!dirty) SuppressDraw();
    }

    bool SaveOrLoad(bool save)
    {
        try
        {
            if (save)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(SavePath)!);
                string temporary = SavePath + ".tmp";
                using (var file = File.Create(temporary)) run.Save(file);
                File.Move(temporary, SavePath, overwrite: true);
                notice = "Spielstand gespeichert";
            }
            else
            {
                using var file = File.OpenRead(SavePath);
                run = Stonko.Run.Load(rules, file, out seed);
                notice = "Spielstand geladen";
            }
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException
            or InvalidDataException or System.Text.Json.JsonException)
        {
            notice = save ? "Speichern fehlgeschlagen" : "Kein lesbarer Spielstand";
        }
        return true;
    }

    bool Act(Keys key)
    {
        if (key is Keys.F6 or Keys.F9) return SaveOrLoad(key == Keys.F6);
        int n = (int)key - (int)Keys.D1;
        if (run.State is Phase.Won or Phase.Lost)
        {
            if (key == Keys.Enter && run.StartEndless())
            {
                notice = "Endless gestartet";
                return true;
            }
            if (key != Keys.R && key != Keys.N) return false;
            if (key == Keys.N) seed = Random.Shared.Next();
            run = new(rules, seed);
            return true;
        }
        if (run.State == Phase.Shop)
        {
            if (key == Keys.Enter) { run.Leave(); return true; }
            if (key >= Keys.F1 && key <= Keys.F5) return run.Drop(key - Keys.F1);
            return run.Buy(n);
        }
        if (key == Keys.Space)
        {
            int ante = run.Ante;
            run.Roll();
            if (run.Ante != ante) notice = $"Boss {ante} besiegt!";
            return true;
        }
        if (key == Keys.B && rules.Map[run.Position] > 0) return run.Build();
        if (key >= Keys.F1 && key <= Keys.F3) return run.Use(key - Keys.F1);
        return rules.Map[run.Position] < 0 && run.Build(n);
    }

    void Box(int x, int y, int w, int h, Color color) => batch.Draw(dot, new Rectangle(x, y, w, h), color);
    void Label(int x, int y, string text, Color color, int scale = 2) =>
        batch.DrawString(font, text.ToUpperInvariant(), new Vector2(x, y), color, 0, Vector2.Zero, scale, SpriteEffects.None, 0);

    protected override void Draw(GameTime time)
    {
        dirty = false;
        GraphicsDevice.Clear(ink);
        var view = GraphicsDevice.Viewport;
        float scale = Math.Min(view.Width / 1200f, view.Height / 720f);
        batch.Begin(samplerState: SamplerState.PointClamp, transformMatrix: Matrix.CreateScale(scale, scale, 1));
        Label(24, 25, "STONKO", mint, 5);
        Label(260, 32, $"ANTE {run.Ante}/7", white, 3);
        Label(480, 32, run.Round == 3 ? "BOSS" : $"EQUIP {run.Round}/2", gold, 3);
        Label(852, 26, $"${run.Money}", mint, 4);
        if (run.State == Phase.Shop) Shop();
        else Board();
        Sidebar();
        Label(24, 680, $"SEED {seed}    ESC ENDE", gray);
        Label(850, 680, notice, gold);
        batch.End();
    }

    void Board()
    {
        for (int i = 0; i < rules.Map.Length; i++)
        {
            int col = i < 7 ? i : i < 11 ? 6 : i < 17 ? 16 - i : 0;
            int row = i < 7 ? 0 : i < 11 ? i - 6 : i < 17 ? 4 : 20 - i;
            int x = 24 + col * 114, y = 90 + row * 114, id = rules.Map[i], level = run.Level(i);
            bool here = i == run.Position;
            var color = id > 0 ? accents[id - 1] : id == 0 ? mint : gold;
            if (here) Box(x - 3, y - 3, 114, 114, mint);
            Box(x, y, 108, 108, panel);
            Box(x, y, 108, 5, color);
            Label(x + 7, y + 15, $"{i:00}", gray);
            if (here) Label(x + 58, y + 15, "DU", mint);
            string name = id == 0 ? "Start" : id > 0 ? rules.Districts[id - 1].Name : level == 0 ? "Bauplatz" : "Infra";
            Label(x + 6, y + 43, name, color);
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
            Label(166, 414, "[R] Wiederholen   [N] Neuer Run", mint);
            return;
        }
        Label(160, 226, $"Wurf {run.LastRoll}    +{run.LastIncome}    {run.Next}", gray);
        Label(160, 270, "[LEER] Wuerfeln", white, 3);
        int pos = run.Position, field = rules.Map[pos], lv = run.Level(pos);
        if (field < 0 && lv == 0)
        {
            for (int i = 0; i < rules.Sites.Length; i++)
            {
                var s = rules.Sites[i];
                Label(160, 330 + i * 40, $"[{i + 1}] {s.Name} ${s.Cost}  {s.Hint}", gold);
            }
        }
        else if (field > 0)
        {
            var d = rules.Districts[field - 1];
            Label(160, 335, $"{d.Name} / Miete {run.Rent(pos)} / Basis {d.Rent}", gray);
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
        for (int i = 0; i < rules.Stock.Length; i++)
        {
            var item = rules.Stock[i];
            int y = 150 + i * 50;
            Box(24, y, 790, 46, panel);
            var color = run.Available(i) ? item.Single ? gold : white : gray;
            Label(34, y + 15, $"[{i + 1}] {item.Name}", color);
            Label(245, y + 15, item.Single ? "Einmal" : "Lizenz", color);
            Label(365, y + 15, item.Hint, color);
            Label(675, y + 15, run.Available(i) ? $"${item.Cost}" : "Belegt", color);
        }
        Label(24, 620, "[F1-F5] Lizenz ablegen ohne Erstattung", gray);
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
            Label(1024, 304 + i * 34, item.Hint, gray, 1);
        }
        Label(856, 482, $"Einmal {run.Bag.Count}/3", gold);
        for (int i = 0; i < run.Bag.Count; i++)
        {
            var item = run.Bag[i];
            Label(856, 518 + i * 34, $"{(run.State == Phase.Shop ? "  " : "F" + (i + 1))} {item.Name}", white);
            Label(1024, 522 + i * 34, item.Hint, gray, 1);
        }
    }
}
