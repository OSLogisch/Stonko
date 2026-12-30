using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Stonko;

sealed partial class City
{
    Texture2D harbor = null!;
    readonly Color ruby = new(195, 74, 82), blue = new(48, 91, 127);
    int tapped=-1;
    int distance, payout, motion, travel, overlay, hover = -1;
    bool animate = true, pressed, closing;
    bool Playing => !showingCatalog && !choosingCity && !choosingBoard && setupPage == 0 && run.State != Phase.Shop;
    bool Decision => run.State is Phase.Won or Phase.Lost || run.AwaitingVerdict ||
        run.AwaitingJunction || run.CanChooseDieUpgrade;

    void Hint(int x, int y, string text, Color color, int columns)
    {
        text = SearchText(text);
        int split = text.Length > columns ? text.LastIndexOf(' ', columns) : -1;
        if (split < 0) Label(x, y, text, color, 1);
        else
        {
            Label(x, y, text[..split], color, 1);
            Label(x, y + 10, text[(split + 1)..], color, 1);
        }
    }

    int pulse, pointerX = -1, pointerY = -1, transition;
    bool Over(int x, int y, int w, int h) =>
        pointerX >= x && pointerX < x+w && pointerY >= y && pointerY < y+h;

    void Frame(int x, int y, int w, int h, Color fill, Color edge)
    {
        Color rim = edge == white ? blue : edge;
        Box(x+5,y+5,w-10,h,Color.Black * .65f);
        Box(x+6,y,w-12,h,rim);
        Box(x,y+6,w,h-12,rim);
        Box(x+3,y+3,w-6,h-6,rim);
        Box(x+7,y+3,w-14,h-7,fill);
        Box(x+3,y+7,w-6,h-14,fill);
        Box(x+8,y+3,w-16,3,Color.Lerp(fill,white,.22f));
        Box(x+7,y+h-9,w-14,6,Color.Lerp(fill,ink,.5f));
    }

    void Sprite(int u, int v, int w, int h, int x, int y, int zoom) =>
        batch.Draw(harbor, new Rectangle(x, y, w * zoom, h * zoom), new Rectangle(u, v, w, h), Color.White);

    void Scene(int x, int y, int w, int h, int n) =>
        Sprite(n % 2 * 400 + (w == 400 ? 0 : n % 2 == 0 ? 32 : 260), n / 2 * 260 + Math.Min(14, 260 - h), w, h, x, y, 1);

    void Logo(int x, int y)
    {
        Label(x + 4, y + 6, "STONKO", ink, 5);
        Label(x + 2, y + 4, "STONKO", ruby, 5);
        Label(x, y, "STONKO", white, 5);
        Box(x, y + 44, 142, 3, gold);
        for (int i = 0; i < 3; i++) Box(x + 148 + i*10, y + 44 - i*3, 6, 3 + i*3, mint);
    }

    void Building(int i, int x, int y, int size) =>
        Sprite(400 + i % 9 * 64, 520 + i / 9 * 64, 64, 64, x, y, size);

    void Card(Item item, int x, int y, int size)
    {
        if (item.Code is not { } code) return;
        int id = int.Parse(code.AsSpan(1)) - 1 + (item.Single ? 0 : 40);
        if (animate) y += transition * transition * (1 + id % 3) / 8;
        Sprite(id % 32 * 32, 928 + id / 32 * 32, 32, 32, x, y, size);
    }

    void CatalogIcon(CatalogEntry entry, int index, int x, int y)
    {
        int section = catalogSection;
        if (catalogQuery.Length > 0)
        {
            section = Array.FindIndex(catalog, s => Array.IndexOf(s.Entries, entry) >= 0);
            index = Array.IndexOf(catalog[section].Entries, entry);
        }
        if (section == 0)
        {
            if (index == 0) Scene(x,y,64,64,0);
            else Sprite(0,
                index == 1 ? 780 : 812,32,32,x,y,2);
        }
        if (section is 1 or 2)
            Card(ShopCatalog.Items.First(i => entry.Name.StartsWith(i.Code + " ")), x, y, 2);
        if (section is 3 or 4 or 5)
        {
            int id = section == 3 ? 49 + index : section == 4 ? 4 * index : index;
            Sprite(800 + id % 7 * 32, 1088 + id / 7 * 32, 32, 32, x, y, 2);
        }
        if (section == 6) Scene(x, y, 64, 64, index);
        if (section is 7 or 8) Sprite(entry.Index * 32, section == 7 ? 780 : 812, 32, 32, x, y, 2);
    }

    void TickAnimation()
    {
        if (pulse > 0) { pulse--; dirty = true; }
        if (screen != Screen.Game || !Playing) return;
        if (payout > 0) { payout--; dirty = true; }
        if (motion > 0)
        {
            motion--;
            dirty=true;
            if(motion==0) Cue("pawn-land");
            else if(motion%6==0) Cue(Random.Shared.Next(2)==0 ? "pawn-step-1" : "pawn-step-2");
            else if(motion==15) Cue("dice-settle");
        }
    }

    const int LoadoutHeight = 138;
    int LoadoutIndex(int x, int y)
    {
        if (setupPage==1)
            return x>=20 && x<700 && y>=106 && y<634 && (x-20)%170<154 && (y-106)%176<156
                ? (x-20)/170+4*((y-106)/176) : -1;
        return x>=24 && x<1152 && y>=198 && y<474 ? (x-24)/282+4*((y-198)/LoadoutHeight) : -1;
    }

    void UpdateHud(ref KeyboardState keys)
    {
        TickAnimation();
        var mouse = Mouse.GetState();
        bool down = mouse.LeftButton == ButtonState.Pressed;
        bool click = down && !pressed && IsActive;
        pressed = down;
        if (closing)
        {
            closing = keys.IsKeyDown(Keys.Escape);
            if (closing) keys = default;
        }
        float scale = Math.Min(GraphicsDevice.Viewport.Width / 1200f, GraphicsDevice.Viewport.Height / 720f);
        int x = (int)(mouse.X / scale), y = (int)(mouse.Y / scale);
        float v=(y-360)/360f;
        int inset=(int)Math.Round(v*v*4*crt);
        x=(x-inset)*1200/(1200-2*inset);
        // Track hit regions, never invalidate an idle screen for movement inside one.
        int Region(int px, int py)
        {
            if (showingCatalog && px >= 24 && px < 1184 && py >= 226 && py < 628) return 10+(px-24)/580+2*((py-226)/134);
            if (showingCatalog) return py >= 164 && py < 200 && px >= 24 && px < 1158 ? (px-24)/126 : -1;
            if (screen is Screen.Home or Screen.Pause)
                return px >= 62 && px < 446 && py >= 208 && py < 628 && (py-208)%60 < 50 ? (py-208)/60 : -1;
            if (screen != Screen.Game) return -1;
            if (choosingCity) return px >= 0 && px < 760 && py >= 198 && py < 348 ? (py-198)/50 : -1;
            if (choosingBoard) return py >= 202 && py < 562 ? (py-202)/72 : -1;
            if (setupPage != 0) return LoadoutIndex(px,py);
            if (run.State==Phase.Shop)
                return OwnedAt(px,py) is int owned && owned>=0 ? 10+owned : OfferSlot(px,py);
            return -1;
        }
        if (Region(x,y) != Region(pointerX,pointerY)) { if(Region(x,y)>=0) Cue("ui-hover"); dirty = true; pulse = animate ? 8 : 0; }
        if(x!=pointerX || y!=pointerY) tapped=-1;
        if (marketFocus>=0 && (x!=pointerX || y!=pointerY || click)) { marketFocus=-1; dirty=true; }
        pointerX = x;
        pointerY = y;
        if (click && showingCatalog)
        {
            if (y >= 660) keys = new(Keys.Escape);
            else if (y >= 620) keys = new(x < 140 ? Keys.Left : Keys.Right);
            else if (y >= 164 && y < 200 && x >= 24 && x < 1158 && !searching)
                keys = new((Keys)((int)Keys.D1 + (x - 24) / 126));
            return;
        }
        if (screen != Screen.Game && !showingCatalog)
        {
            if (click && screen == Screen.Boss) keys = new(Keys.Enter);
            else if (click && screen is Screen.Options or Screen.Awards or Screen.Stats)
            {
                if (y >= 610) keys = new(Keys.Escape);
                else if (screen == Screen.Options) keys = new(Keys.Enter);
            }
            else if (click && screen is Screen.Home or Screen.Pause && x >= 62 && x < 446 && y >= 208 && y < 628 && (y-208)%60 < 50)
                keys = new((Keys)((int)Keys.D1 + (y-208)/60));
            return;
        }
        if (!showingCatalog && (eventOpen || shopMap || auction))
        {
            if(click)
            {
                if(eventOpen || shopMap || run.Lot?.Closed==true) keys=new(Keys.Enter);
                else if(x>=866 && x<1152 && y>=392 && y<570)
                    keys=new(y<442 ? x<1010 ? Keys.D1 : Keys.D2 : y<515 ? Keys.Enter : Keys.F);
                else if(y>606) keys=new(Keys.Escape);
            }
            return;
        }
        if (click && !showingCatalog)
        {
            if (choosingCity && !choosingReward && y >= 198 && y < 348 && x < 760)
                keys = new((Keys)((int)Keys.D1 + (y-198)/50));
            else if (choosingBoard && y >= 202 && y < 562)
                keys = new((Keys)((int)Keys.D1 + (y-202)/72));
            else if (setupPage != 0 && LoadoutIndex(x,y)>=0)
            {
                int index = LoadoutIndex(x,y);
                if (index < (setupPage == 1 ? loadouts.Figures.Length : loadouts.Dice.Length))
                {
                    if (choice == index) keys = new(Keys.Enter);
                    choice = index;
                    dirty = true;
                }
            }
            else if (setupPage==1 && y>=634 && x>=712 && x<1176) keys=new(Keys.Enter);
            else if (setupPage==1 && y>=648 && x<218) keys=new(Keys.Back);
            else if ((setupPage == 2 || choosingBoard) && y >= 600) keys = new(Keys.Back);
            else if (!choosingCity && !choosingBoard && setupPage == 0 && run.State == Phase.Shop && !run.AwaitingTrade)
            {
                if (x>=16 && x<231 && y>=646 && y<703) keys=new(Keys.Enter);
                if (run.CanRefresh && x>=16 && x<231 && y>=314 && y<372) keys=new(Keys.R);
                if(Over(752,20,158,50)) keys=new(Keys.M);
                if(Over(16,426,215,180)) keys=new(Keys.A);
                int index=OfferSlot(x,y);
                if(index>=0)
                {
                    if(tapped==index) { keys=new((Keys)((int)Keys.D1+index)); tapped=-1; }
                    else { tapped=index; marketFocus=index; dirty=true; }
                }
                else tapped=-1;
            }
        }
        if (!Playing || Decision || swapping || marking || articleChoice >= 0 || run.NeedsDieSetup || moldSide != -1) { hover = -1; overlay = 0; return; }
        int slot = y >= 538 && y < 692 && x >= 450 && x < 1020 ? (x - 450) / 114 :
            x >= 1040 && y >= 368 && y < 668 ? 5 + (y - 368) / 100 : -1;
        if (slot != hover) { if(slot>=0) Cue("ui-hover"); hover = slot; pulse = animate ? 8 : 0; dirty = true; }
        if (overlay != 0 && (click || keys.IsKeyDown(Keys.Escape)))
        {
            if(click && overlay>=15 && overlay==10+slot) keys=new((Keys)((int)Keys.F1+slot-5));
            overlay = 0; dirty = true;
            if (keys.IsKeyDown(Keys.Escape)) { closing = true; keys = default; }
            return;
        }
        if (keys != default && keys != previous) overlay = 0;
        if (!click) return;
        dirty = true;
        if (x < 230 && y >= 375)
        {
            if (y < 522) overlay = 1;
            else if (y < 610) { if (x < 115) overlay = 2; else keys = new(Keys.K); }
            else { parent = Screen.Pause; screen = x < 115 ? Screen.Options : Screen.Pause; }
        }
        else if (slot >= 5 && slot - 5 < run.Bag.Count) overlay=10+slot;
        else if (slot >= 0 && slot < run.Licenses.Count) overlay = 10 + slot;
        else if (x >= 230 && x < 440 && y >= 492) keys = new(Keys.Space);
        else if (x >= 1030 && y < 315) keys = new(Keys.B);
    }

    Color Stripe(int i)
    {
        int id = run.DistrictAt(i);
        return id == 0 ? ruby : id < 0 ? gold : accents[(id - 1) % accents.Length];
    }

    int Facade(int i) => i == 0 ? 48 : run.DistrictAt(i) < 0 ? 48 + run.SiteType(i) :
        Math.Max(0, Array.IndexOf(boards.Streets, run.StreetAt(i)));

    void Waterfront()
    {
        // Unwrap only the visible stretch. Scrolling does not advance the simulation.
        int n = Math.Max(0, rules.Board - 1);

        double t = motion / 18.0;
        double offset = travel * t * t * (3 - 2 * t);
        int sky = 1088 + n * 260;
        void Strip(int speed, int u, int v, int y, int height)
        {
            int cut = ((int)Math.Round((distance - offset) * speed) % 400 + 400) % 400;
            Sprite(u + cut, v, 400 - cut, height, 230, y, 2);
            if (cut > 0) Sprite(u, v, cut, height, 1030 - cut * 2, y, 2);
        }
        // Mirror at the shore so both ends meet without a vertical seam.
        int phase = ((int)Math.Round((distance - offset) * 2) % 800 + 800) % 800;
        int split = phase % 400;
        int district=run.Position==0 ? 6 : Math.Max(0,run.DistrictAt(run.Position>0 && run.DistrictAt(run.Position)<=0 ? run.Position-1 : run.Position)-1);
        void Coast(int x, int start, int width, bool flip)
        {
            if (width == 0) return;
            batch.Draw(harbor, new Rectangle(x,46,width*2,264),
                new Rectangle(district%2*400+(flip ? 400-start-width : start),3140+district/2*138,width,132), Color.White,
                0, Vector2.Zero, flip ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0);
        }
        Print(0,sky+150,400,54,new(230,310,800,108));
        Coast(230, split, 400-split, phase >= 400);
        Coast(1030-2*split, 0, split, phase < 400);
        Strip(7, 400, sky, 0, 120);
        Strip(15, 400, sky + 120, 120, 60);
        int center = (int)Math.Round(offset);
        for (int j = -4; j <= 4; j++)
        {
            int i = (run.Position + j - center + 40) % 20;
            int x = 552 + j * 136 + 2 * (int)Math.Round((offset - center) * 68);
            const int y = 300;
            int left = Math.Max(230, x), right = Math.Min(1030, x + 136);
            if (left >= right) continue;
            Box(left, y - 2, right - left, 32, Stripe(i));
            Sprite(800 + (left - x) / 2, 120, (right - left) / 2, 132, left, y - 88, 2);
            int level = run.Level(i);
            if (i == 0 || run.DistrictAt(i) > 0 || level > 0)
            {
                int building = Facade(i);
                int width = (Math.Min(right, x + 128) - left) / 2;
                if (width <= 0) continue;
                Sprite(400 + building % 9 * 64 + (left - x) / 2, 520 + building / 9 * 64, width, 64, left, y - 166, 2);
                if (x < 230 || x + 136 > 1030) continue;
                if (i == 0) Label(x + 35, y - 116, "STONKO", white);
                if(ShowReceipt && payout>20 && animate && entries[ActiveIndex].Tile==i && ActiveSlot()<0)
                {
                    Box(x+3,y-168,126,4,gold);
                    Box(x+3,y-168,4,126,gold);
                    Box(x+125,y-168,4,126,gold);
                    Box(x+3,y-46,126,4,gold);
                }
                if (level > 0) Frame(x + 8, y - 66, 26 + level * 10, 20, ink, gold);
                for (int k = 0; k < level; k++) Box(x + 16 + k * 10, y - 60, 7, 8, gold);
            }
            if(run.EventField(i) && x>=230 && x+136<=1030) { Frame(x+8,250,32,40,ruby,gold); Label(x+17,259,"?",white,3); }
            if (x >= 230 && x + 136 <= 1030 && Math.Abs(j + offset - center) > .47)
                Label(x + 38, y + 40, i == 0 ? "START" : run.DistrictAt(i) < 0 ? "INFRA" : level == 0 ? $"${run.Price(i)}" : $"+{run.Rent(i)}", ink);
        }
        Strip(82, 400, sky + 180, 400, 9);
        int lift = (int)(26 * Math.Abs(Math.Sin(offset * Math.PI)));
        Box(590 + lift/2, 352, 60-lift, 6, new Color(181, 112, 100));
        Sprite(320+Math.Max(0,rules.Figure-1)*34,2490,34,46,586,264-lift,2);
    }

    void Map(int x, int y, int z)
    {
        for (int i = 0; i < 20; i++)
        {
            int col = i < 7 ? i : i < 11 ? 6 : i < 17 ? 16 - i : 0;
            int row = i < 7 ? 0 : i < 11 ? i - 6 : i < 17 ? 4 : 20 - i;
            int u = x + col * z, v = y + row * z;
            if (i == run.Position || i == streetChoice && i != 0)
                Box(u - 2, v - 2, z + 1, z + 1, i == run.Position ? white : gold);
            Box(u, v, z - 3, z - 3, Stripe(i));
            if (i == run.Position) Box(u + 5, v + 5, z - 13, z - 13, ink);
            for (int k = 0; k < run.Level(i); k++)
                Box(u + 2 + k * 5, v + z - 8, 4, 4, white);
            if(run.EventField(i)) Label(u+1,v+1,"?",ink,1);
            if (z > 30) Label(u + 10, v + 15, $"{i:00}", i == run.Position ? white : ink);
        }
    }

    static readonly string[] HudButtons = ["Info", "Katalog", "Option", "Menue"];


    void HarborBoard()
    {
        Frame(225,7,810,476,petrol,blue);
        Frame(228,10,804,468,ink,petrol);
        Waterfront();
        Logo(24, 20);

        Label(248,19,DistrictName,mint);
        Label(902,15,$"Feld {run.Position:00}",white);
        Frame(10,84,208,60,ruby,Color.Lerp(ruby,parchment,.3f));
        Center(114,102,run.Endless ? $"Endless {run.Ante}" : $"Ante {run.Ante}/7",white,run.Endless ? 2 : 3);
        Label(18,163,run.Round==3 ? "Boss" : $"Runde {run.Round}",gray);
        Label(18,196,$"${DisplayBalance(false)}",gold,run.Money>999999 ? 3 : 4);
        Frame(8,248,214,115,panel,petrol);
        Label(20,264,"Ziel",gray);
        Label(130,264,"Plus",mint);
        Label(32,349,"[I] Abrechnung",gray,1);
        Label(20,299,$"${run.Target}",parchment,run.Target>999999 ? 1 : 2);
        Label(130,299,$"${DisplayBalance(true)}",mint,run.Profit>99999 ? 1 : 2);
        Box(22,335,184,8,ink);
        Box(22,335,(int)Math.Clamp(184L*DisplayBalance(true)/run.Target,0,184),8,jade);
        Frame(8,375,214,141,ink,petrol);
        Map(59,383,16);
        Frame(28,467,174,38,petrol,blue);
        Center(115,478,"Karte",white);
        for (int i = 0; i < 4; i++)
        {
            int x = 8 + i % 2 * 110, y = 530 + i / 2 * 90;
            Frame(x, y, 104, 80, i == 1 ? blue : panel, i == 1 ? mint : blue);
            Sprite(i * 32, 844, 32, 32, x + 35, y + 7, 1);
            Label(x + 10, y + 47, HudButtons[i], white);
        }
        int pos = run.Position, id = run.DistrictAt(pos), level = run.Level(pos);
        string name = id == 0 ? "Start" : id < 0 ? level == 0 ? "Bauplatz" : rules.Sites[level - 1].Name :
            run.StreetAt(pos)?.Name ?? rules.Districts[id - 1].Name;
        Frame(1036, 10, 158, 300, white, white);
        Frame(1040, 14, 150, 167, blue, ink);
        Label(1048, 28, name, white, SearchText(name).Length > 11 ? 1 : 2);
        if (id < 0 && level == 0)
        {
            for (int j = 0; j < 3; j++) Building(49 + j, 1048 + 36 * j, 90 - j * 16, 1);
        }
        else Building(Facade(pos), 1050, 48, 2);
        if (id == 0) Label(1084, 99, "STONKO", white);
        Label(1046, 193, $"Feld {pos:00}", ink);
        if (id > 0)
        {
            Label(1046, 220, $"Miete {run.Rent(pos)}", ink);
            Label(1046, 247, level == 0 ? "Frei" : rules.Levels[level - 1], ink);
            Label(1046, 277, level == rules.Levels.Length ? "Ausgebaut" : $"[B] ${run.Price(pos)}", ruby);
        }
        else if (id < 0 && level == 0)
            for (int i = 0; i < rules.Sites.Length; i++)
                Label(1046, 222 + i * 28, $"[{i + 1}] {rules.Sites[i].Name} ${run.SitePrice(i)}", ink, 1);
        else Label(1046, 226, id == 0 ? "Los gehts!" : "Anlage", ruby);
        Box(1036,322,158,378,ink*.46f);
        Label(1046, 340, $"Artikel {run.Bag.Count}/3", white);
        Box(448,492,578,214,ink*.35f);
        Frame(246, 492, 190, 158, new Color(106,40,56), gold);
        Frame(254,500,174,142,new Color(83,32,52),ruby);
        Label(267,512,"Würfel",parchment);
        Sprite(Math.Max(0, rules.Die - 1) * 32, 812, 32, 32, 292, 534, 3);
        int face = motion > 0 ? motion % 6 + 1 : run.PendingFace > 0 ? run.PendingFace : run.LastRoll;
        if (face is >= 1 and <= 6)
        {
            for (int k = 0; k < face; k++)
            {
                int dx = k == face - 1 && face % 2 == 1 ? 0 : (k % 2 == 0 ? -1 : 1);
                int dy = dx == 0 ? 0 : face <= 3 ? dx : (k / 2 - 1) * (face == 4 ? 2 : 1) + (face == 4 ? 1 : 0);
                Box(337 + dx * 11 - dy * 10, 557 + dx * 5 + dy * 5, 7, 7, ink);
            }
        }
        Frame(246,662,190,40,ruby,gold);
        Label(259, 676, $"[Leer] Wurf {face}", white);
        Label(458, 506, $"Lizenzen {run.Licenses.Count}/5", white);
        for (int i = 0; i < 8; i++)
        {
            bool bag = i >= 5;
            int j = bag ? i - 5 : i, x = bag ? 1044 : 450 + j * 114, y = bag ? 368 + j * 100 : 543;
            if (ActiveSlot()==i)
            {
                y-=8;
                Frame(x-3,y-9,112,163,gold,parchment);
            }
            if (hover == i && ActiveSlot()!=i) y -= 7 - pulse*pulse/10;
            int width = bag ? 142 : 106;
            var item = bag ? run.Bag.ElementAtOrDefault(j) : run.Licenses.ElementAtOrDefault(j);
            if (item==null)
            {
                Slot(new(x+5,y,width-10,bag ? 88 : 144));
            }
            else if (bag)
            {
                Frame(x+6,y,130,88,Color.Lerp(panel,Covers[j+7],.45f),hover==i ? gold : petrol);
                Illustration(item,new(x+8,y,126,88));
                Label(x+14,y+66,$"F{j+1}",white,1);
            }
            else Illustration(item,new(x+5,y,96,144));
        }
        Box(230,418,800,54,ink);
        string status=notice!="" ? notice : run.BossRestriction.Length>0 ? run.BossRestriction :
            run.PendingFace>0 ? $"Vorschau {run.PendingFace}  {(run.CanUseCampus ? "[TAB] Neuwurf" : "")}" :
            $"{name}   Zug +${run.LastIncome}   {run.Next}";
        Center(630,436,status,mint,status.Length>62 ? 1 : 2);
        Center(630,462,run.StreetAt(pos)?.Description ?? "[Tab] Vorschau   [D] Perk   [K] Katalog   [F6/F9] Speichern/Laden",gray,1);
        if(ShowReceipt && !eventOpen && overlay==0 && hover<0) DrawReceipt();
        if (Decision || swapping || marking || articleChoice >= 0 || run.NeedsDieSetup || moldSide != -1 || overlay == 2)
            Instructions();
        else if (overlay == 1)
        {
            FullMap();
        }
        else
        {
            int slot = overlay >= 10 ? overlay - 10 : hover;
            var item = slot < 0 ? null : slot < 5 ? run.Licenses.ElementAtOrDefault(slot) : run.Bag.ElementAtOrDefault(slot - 5);
            if (item != null)
            {
                ItemInfo(item,slot<5 ? new(450+114*slot,539,106,144) : new(1044,368+(slot-5)*100,134,88));
            }
        }
        if(eventOpen) EventView();
    }

    void FullMap()
    {
        int pos=run.Position;
            Frame(126, 95, 950, 502, ink, white);
            Map(156, 194, 55);
            Label(156, 130, "Stadtplan", gold, 3);
            Label(156, 510, "Klick / Esc", gray);
            for (int i = 0; i < rules.Map.Length; i++)
            {
                int district = run.DistrictAt(i), lv = run.Level(i);
                string title = district == 0 ? "Start" : district < 0 ? lv == 0 ? "Bauplatz" : rules.Sites[lv - 1].Name :
                    run.StreetAt(i)?.Name ?? rules.Districts[district - 1].Name;
                if(run.EventField(i)) title="? "+title;
                string value = district > 0 ? lv == 0 ? $"${run.Price(i)}" : $"+{run.Rent(i)}" : "";
                int row = 120 + i * 23;
                Box(570, row, 12, 12, Stripe(i));
                Label(594, row, $"{i:00} {title}", i == pos ? mint : white);
                Label(926, row, value, gold);
            }
    }
}
