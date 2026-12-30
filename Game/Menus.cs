using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Stonko;

sealed partial class City
{
    enum Screen { Game, Home, Pause, Stats, Awards, Options, Boss }
    Screen screen = Screen.Home, parent;
    static readonly string[] HomeRows = ["Neuer Run", "Spielstand laden", "Katalog", "Erfolge", "Statistik", "Optionen", "Beenden"];
    static readonly string[] PauseRows = ["Weiter", "Speichern", "Katalog", "Erfolge", "Statistik", "Optionen", "Speichern und beenden"];
    static readonly (RewardCategory Type, int Id, string Task)[] Awards =
    [
        (RewardCategory.Board, 4, "Volles Netz ab Ante 4"),
        (RewardCategory.Figure, 9, "1000 Dollar besitzen"),
        (RewardCategory.Figure, 10, "Dreifaches Ziel erreichen"),
        (RewardCategory.Figure, 11, "Hotel im kompletten Viertel"),
        (RewardCategory.Die, 6, "Eine Anlage ausbauen"),
        (RewardCategory.Die, 7, "Endless bis Ante 10")
    ];

    bool Navigate(Keys key)
    {
        if (showingCatalog) return Act(key);
        if (screen == Screen.Game)
        {
            if(eventOpen) { eventOpen=false; if(key is Keys.Enter or Keys.Escape or Keys.Back) return true; }
            if(shopMap || auction) return MarketAction(key);
            if (key != Keys.Escape) return Act(key);
            if (choosingBoard || setupPage != 0 || choosingReward) return Act(Keys.Back);
            screen = choosingCity ? Screen.Home : Screen.Pause;
            return true;
        }
        if (screen == Screen.Boss)
        {
            if (key is Keys.Enter or Keys.Escape) screen = Screen.Game;
            return true;
        }
        if (screen is Screen.Stats or Screen.Options or Screen.Awards)
        {
            if (key is Keys.Escape or Keys.Back) screen = parent;
            else if(screen==Screen.Options && key is Keys.M or Keys.S or Keys.L) Volume(key);
            else if (screen == Screen.Options && key == Keys.C) crt = (crt+1)%3;
            else if (screen == Screen.Options && key is Keys.Enter or Keys.Space)
            {
                animate = !animate;
                motion = payout = 0;
            }
            return true;
        }
        bool home = screen == Screen.Home;
        if (key == Keys.K || key == Keys.D3) return Act(Keys.K);
        if (key == Keys.F9 || home && key == Keys.D2)
        {
            if (SaveOrLoad(false)) screen = Screen.Game;
            return true;
        }
        if (!home && key is Keys.F6 or Keys.D2) { SaveOrLoad(true); return true; }
        if (key is Keys.D1 or Keys.Enter || !home && key == Keys.Escape) screen = Screen.Game;
        else if (key is Keys.D4 or Keys.D5 or Keys.D6)
        {
            parent = screen;
            screen = key == Keys.D4 ? Screen.Awards : key == Keys.D5 ? Screen.Stats : Screen.Options;
        }
        else if (key == Keys.D7 || home && key == Keys.Escape)
        {
            if (home || SaveOrLoad(true)) Exit();
        }
        return true;
    }

    void DrawMenu()
    {
        int n = Math.Max(0, rules.Board - 1);
        Print(0,1088+n*260+145,400,115,new(0,372,1200,348));
        Print(0,3554,400,132,new(0,0,1200,396));
        for (int i = 0; i < 6; i++)
        {
            int x = 408 + 136 * i;
            Box(x, 397, 136, 22, ruby);
            Sprite(800, 120, 68, 132, x, 310, 2);
            Building(n * 8 + i * 2, x + 4, 232, 2);
        }
        Sprite(0, 780, 32, 32, 782, 336, 3);
        if (screen is Screen.Home or Screen.Pause)
        {
            Frame(490, 588, 676, 84, ink, blue);
            Label(510, 606, boards.Boards[n].Name, mint, 3);
            Label(510, 644, $"Seed {seed}", gray);
            Sprite(32 * Math.Max(0, rules.Die-1), 812, 32, 32, 1084, 596, 2);
        }
        Frame(34, 36, 442, 640, ink, gold);
        Label(76, 64, "STONKO", ruby, 9);
        Label(72, 58, "STONKO", gold, 9);
        string title = screen switch {
            Screen.Home => "Hauptmenü", Screen.Pause => "Pause", Screen.Stats => "Statistik",
            Screen.Options => "Optionen", Screen.Awards => "Erfolge", _ => $"Boss / Ante {run.Ante}" };
        Label(72, 146, title, mint, 3);
        if (screen is Screen.Home or Screen.Pause)
        {
            var rows = screen == Screen.Home ? HomeRows : PauseRows;
            for (int i = 0; i < rows.Length; i++)
            {
                int y = 208 + i * 60;
                bool focus = Over(62, y, 384, 50);
                int x = focus ? 72 - pulse*pulse/7 : 62;
                Frame(x, y, 384, 50, focus ? blue : i == 0 ? ruby : panel, focus || i == 0 ? gold : blue);
                Sprite(128 + i*32, 844, 32, 32, x+8, y+8, 1);
                Label(x+48, y + 13, $"{i+1} {rows[i]}", white, rows[i].Length <= 16 ? 3 : 2);
            }
        }
        else
        {
            Frame(62, 194, 1072, 410, ink, gold);
            if (screen == Screen.Awards)
            {
                for (int i = 0; i < Awards.Length; i++)
                {
                    var (type, id, task) = Awards[i];
                    bool open = progress.Unlocked(type, id);
                    int x = 78 + i%2 * 520, y = 212 + i/2 * 126;
                    Frame(x,y,510,116,panel,open ? mint : blue);
                    if (type == RewardCategory.Board) Scene(x+10,y+18,80,80,id);
                    else Sprite(id*32,type == RewardCategory.Die ? 812 : 780,32,32,x+16,y+22,2);
                    string name = type == RewardCategory.Board ? boards.Boards[id].Name :
                        type == RewardCategory.Die ? loadouts.Dice[id].Name : loadouts.Figures[id].Name;
                    Label(x+102,y+16,name,gold,3);
                    Label(x+102,y+53,task,white);
                    Label(x+102,y+82,open ? "Frei" : "Gesperrt",open ? mint : gray);
                }
            }
            if (screen == Screen.Stats)
            {
                Label(104, 245, $"Staedte  {progress.Cleared}/3     Offene Praemien  {progress.Pending}", white, 3);
                int[] totals = [boards.Boards.Length, loadouts.Figures.Length, loadouts.Dice.Length];
                string[] labels = ["Bretter", "Figuren", "Wuerfel"];
                for (int i = 0; i < totals.Length; i++)
                {
                    int count = Enumerable.Range(0, totals[i]).Count(j => progress.Unlocked((RewardCategory)i,j));
                    Label(104, 321+i*62, $"{labels[i]}  {count}/{totals[i]}", gold);
                    Frame(376,310+i*62,678,38,panel,blue);
                    for (int slot = 0; slot < totals[i]; slot++)
                    {
                        int width = 660 / totals[i];
                        Box(386+slot*width,321+i*62,width-4,14,slot < count ? mint : ink);
                    }
                }
                if (parent == Screen.Pause) Label(104,528,$"Ante {run.Ante}    Kapital {run.Money}    Gewinn {run.Profit}    Seed {seed}",white);
            }
            if (screen == Screen.Options)
            {
                Frame(695,208,418,282,ink,gold);
                Print(0,3554,400,132,new(704,218,400,260));
                for (int k = 0; k < 3; k++)
                {
                    Box(704+132*k, 406, 132, 28, ruby);
                    Sprite(800,120,66,77,704+132*k,318,2);
                }
                Sprite(0, 780, 32, 32, 846, 288, 4);
                Frame(90, 248, 556, 66, panel, animate ? mint : blue);
                Label(104, 270, $"Animationen   {(animate ? "An" : "Aus")}", mint, 3);
                Label(104, 344, "[Enter] Bewegung umschalten", white);
                Label(104, 454, $"[C] CRT   {DisplayModes[crt]}", gold, 3);
                Label(104, 396, "Kamera / Ertrag / Menüwechsel", gray);
                Label(104,516,$"[L] Musik {music*10}%   [S] Effekte {sfx*10}%",white);
                Label(104,558,$"[M] Stumm   {(muted ? "An" : "Aus")}",mint);
            }
            if (screen == Screen.Boss)
            {
                Scene(704, 226, 400, 260, n);
                Building(48, 808, 286, 3);
                Label(864, 357, "STONKO", white, 3);
                Label(102, 236, $"{CityProgress.Cities[cityIndex].Name} / {boards.Boards[n].Name}", mint);
                Label(102, 292, $"Ziel  ${run.Target}", gold, 4);
                Paragraph(102, 364, run.BossRestriction.Length == 0
                    ? "Keine Sonderregel. Erreiche das Gewinnziel bis zum nächsten Startfeld."
                    : run.BossRestriction, white, 46);
                Label(102, 466, $"Kapital  ${run.Money}", white);
                Label(102, 518, $"Lizenzen {run.Licenses.Count}/5", gold);
                for (int i = 0; i < run.Licenses.Count; i++) Card(run.Licenses[i], 284+i*68, 506, 2);
                Sprite(Math.Max(0, rules.Figure-1)*32, 780, 32, 32, 726, 390, 3);
                Sprite(Math.Max(0, rules.Die-1)*32, 812, 32, 32, 980, 390, 3);
                Label(716, 522, $"Artikel {run.Bag.Count}/3", gold);
                for (int i = 0; i < run.Bag.Count; i++) Card(run.Bag[i], 874+i*68, 506, 2);
            }
            Label(72, 638, screen == Screen.Boss ? "[Enter] Start" : "[Esc] Zurück", gray);
        }
        if (notice.Length > 0) { Frame(490, 534, 676, 46, ink, gold); Hint(510, 548, notice, gold, 102); }
    }
}
