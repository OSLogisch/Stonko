using Microsoft.Xna.Framework;
using Stonko;

sealed partial class City
{
    readonly Color parchment = new(246,229,189), petrol = new(43,99,123), jade = new(57,170,145);
    static readonly Color[] Covers = [
        new(220,155,76),new(103,195,219),new(226,118,87),new(211,171,100),
        new(156,138,210),new(84,182,162),new(84,139,199),new(180,148,203),
        new(199,161,79),new(100,167,139),new(231,136,160),new(117,146,202)];

    void Center(int x,int y,string text,Color color,int size=2) =>
        Label(x-DisplayText(text).Length*3*size,y,text,color,size);

    void Print(int u,int v,int w,int h,Rectangle dst) =>
        batch.Draw(harbor,dst,new Rectangle(u,v,w,h),Color.White);

    void Figures()
    {
        Label(26,28,"Figur wählen",white,5);
        int unlocked=0;
        for (int i=0;i<loadouts.Figures.Length;i++)
        {
            int x=20+i%4*170,y=106+i/4*176;
            bool open=progress.Unlocked(RewardCategory.Figure,i);
            if (open) unlocked++;
            var color=Covers[i];
            var dark=Color.Lerp(ink,color,.36f);
            if (choice==i) Frame(x-5,y-5,164,166,gold,parchment);
            Frame(x,y,154,156,color,Over(x,y,154,156) ? parchment : Color.Lerp(color,white,.36f));
            Print(320+i%10*66,2388+i/10*51,66,51,new(x+8,y+8,138,107));
            Box(x+37,y+104,80,6,ink*.45f);
            Sprite(320+i*34,2490,34,46,x+43,y+16,2);
            Box(x+7,y+119,140,28,dark);
            string name=loadouts.Figures[i].Name;
            Center(x+77,y+126,name,white,name.Length>12 ? 1 : 2);
            if (!open)
            {
                Box(x+122,y+11,23,25,dark);
                Box(x+128,y+15,11,12,parchment);
                Box(x+131,y+18,5,8,dark);
                Box(x+126,y+22,15,10,parchment);
            }
        }
        Label(1040,40,$"{unlocked}/12 frei",white);
        var f=loadouts.Figures[choice];
        var accent=Covers[choice];
        var baseColor=Color.Lerp(ink,accent,.44f);
        Frame(712,106,464,494,baseColor,accent);
        Print(0,1088+260*boardIndex,400,105,new(720,114,448,177));
        Box(720,114,448,177,ink*.42f);
        Center(944,142,f.Name,white,4);
        for (int i=0;i<14;i++) Box(724+i*32,294,30,167,accent*.14f);
        Box(825,438,238,14,ink*.55f);
        Sprite(320+choice*34,2490,34,46,859,211,5);
        Frame(736,462,416,128,parchment,accent);
        Paragraph(752,474,f.Description,ink,32,5);
        Hint(752,570,f.Starter,ink,62);
        Frame(20,648,198,52,petrol,blue);
        Center(119,665,"Zurück",white);
        Frame(712,634,464,64,ruby,Color.Lerp(ruby,white,.3f));
        Center(944,652,progress.Unlocked(RewardCategory.Figure,choice) ? "[Enter] Weiter" : "Gesperrt",white,3);
    }

    void Illustration(Item item,Rectangle rect)
    {
        if (item.Code is not { } code) return;
        int id=int.Parse(code.AsSpan(1))-1;
        if (item.Single)
        {
            Frame(rect.X-2,rect.Y-2,rect.Width+4,rect.Height+4,parchment,gold);
            Print(id%20*48,3060+id/20*36,48,36,rect);
        }
        else
        {
            Frame(rect.X-5,rect.Y-5,rect.Width+10,rect.Height+10,parchment,item.Rarity=="G" ? parchment : gold);
            Print(id%20*48,2628+id/20*72,48,72,rect);
        }
    }

    // Slot numbers stay in simulation order, including additional offers.
    int marketFocus=-1;
    int StockCount => Math.Min(9,run.OfferCount-shopPage*9);
    bool SingleAt(int slot) => run.Offer(shopPage*9+slot)?.Single ?? slot>=4;
    Rectangle Rack(int slot)
    {
        bool single=SingleAt(slot);
        int rank=0,count=0;
        for (int i=0;i<StockCount;i++)
            if (SingleAt(i)==single) { count++; if (i<slot) rank++; }
        int step=888/Math.Max(4,count);
        int width=single ? Math.Min(104,step-12) : Math.Min(124,step-20);
        return new(270+step*rank+(step-width)/2-(single ? 26 : 0),single ? 373 : 122,width,single ? 72 : width*3/2);
    }

    int OfferSlot(int x,int y)
    {
        for(int i=0;i<StockCount;i++)
            if (Rack(i).Contains(x,y)) return i;
        return -1;
    }

    void Slot(Rectangle r)
    {
        var c=gray*.62f;
        foreach(int x in new[]{r.X,r.Right-2}) Box(x,r.Y+5,2,r.Height-10,c);
        foreach(int y in new[]{r.Y,r.Bottom-2}) Box(r.X+5,y,r.Width-10,2,c);
        foreach(int x in new[]{r.X+2,r.Right-5})
            foreach(int y in new[]{r.Y+2,r.Bottom-5}) Box(x,y,3,3,c);
    }

    void Info(Rectangle anchor,string title,string category,string description,string value="")
    {
        int x=anchor.Right+408<1200 ? anchor.Right+10 : anchor.Left-408;
        int h=106+22*(DisplayText(description).Length/25+1);
        int y=Math.Clamp(anchor.Y-10,12,706-h);
        if(anchor.Y>=500) y=anchor.Y-h-6;
        x=Math.Clamp(x,10,792);
        y=Math.Clamp(y,10,706-h);
        Box(x+9,y+11,390,h-3,Color.Black*.44f);
        Frame(x-2,y-2,402,h+4,gold,ink);
        Frame(x,y,398,h,parchment,gold);
        int mid=Math.Clamp(anchor.Center.Y,y+53,y+h-16);
        for(int i=0;i<10;i++)
            Box(x>anchor.X ? x-i : x+397+i,mid-10+i,2,21-i*2,parchment);
        Frame(x+6,y+6,386,42,category=="Artikel" ? petrol : new Color(85,45,61),gold);
        Center(x+199,y+18,title,white,title.Length>29 ? 1 : 2);
        Label(x+16,y+62,category,petrol);
        Label(x+224,y+62,value,ruby,value.Length>12 ? 1 : 2);
        string line=DisplayText(description);
        for(int row=0;line.Length>0;row++)
        {
            int end=line.Length<=30 ? line.Length : line.LastIndexOf(' ',30);
            if(end<=0) end=30;
            int left=x+16;
            foreach(var word in line[..end].Split(' '))
            {
                Label(left,y+89+row*18,word,word.Any(char.IsDigit) ? petrol : ink);
                left+=12*(word.Length+1);
            }
            line=line[end..].TrimStart();
        }
    }

    void ItemInfo(Item item,Rectangle rect,int index=-1)
    {
        string value="";
        if(index>=0)
        {
            int price=run.OfferPrice(index);
            value=!run.Available(index) ? $"Belegt ${price}" : (item.Single ? run.Bag.Count>=3 : run.Licenses.Count>=5)
                ? $"Voll ${price}" : price>run.Money ? $"${price} fehlt ${price-run.Money}" : $"${price}";
        }
        Info(rect,item.Name,item.Single ? "Artikel" : $"Lizenz {item.Rarity}",item.Hint,value);
    }

    static Rectangle Owned(int i) => i<5 ? new(292+i*85,516,50,75) : new(782+(i-5)*130,519,96,72);
    static int OwnedAt(int x,int y)
    {
        for(int i=0;i<8;i++) if(Owned(i).Contains(x,y)) return i;
        return -1;
    }
    string DistrictName => run.DistrictAt(run.Position)>0 ? rules.Districts[run.DistrictAt(run.Position)-1].Name :
        boards.Boards[Math.Max(0,rules.Board-1)].Name;
    void Market()
    {
        Label(26,62,$"{DistrictName} / Feld {run.Position:00}",mint,1);
        Frame(752,20,158,50,petrol,blue);
        Center(831,36,"[M] Karte",white);
        Frame(16,105,215,191,ink,blue);
        Label(32,128,"Rundengewinn",gray);
        Label(32,165,$"${run.Profit}",mint,run.Profit>999999 ? 2 : 3);
        Label(32,218,"Bossziel",gray);
        Label(32,252,$"${run.Target}",white,run.Target>999999 ? 2 : 3);
        Frame(16,314,215,58,run.CanRefresh ? jade : panel,petrol);
        Center(124,334,"[R] Neu ziehen",white);
        Center(124,386,"$20",gold);
        Frame(16,426,215,180,run.Lot==null ? panel : new Color(78,39,65),run.CanBid ? gold : blue);
        Center(124,444,"[A] Auktion",white);
        Mystery(124,478,1);
        Center(124,574,run.Lot==null ? "Kein Los" : run.Lot.Closed ? "Ergebnis" : run.CanBid ? "Mystery" : "Kein Platz",gold);
        Frame(16,646,215,57,ruby,gold);
        Center(124,666,"[Enter] Weiter",white);
        Frame(250,87,932,267,new Color(35,54,93),petrol);
        Frame(250,362,932,99,new Color(32,79,85),petrol);
        for(int i=0;i<28;i++)
        {
            var stripe=i%2==0 ? new Color(148,78,58) : new Color(203,122,78);
            Box(268+i*32,93,32,14,stripe);
            Box(271+i*32,107,26,5,stripe);
        }
        Frame(572,88,280,27,ink,gold);
        Center(710,95,"Lizenz-Händler",parchment);
        Box(265,309,900,8,new Color(127,75,48));
        Box(265,309,900,3,gold);
        Label(260,370,"Artikel",white,1);
        for (int i=0;i<StockCount;i++)
        {
            int index=shopPage*9+i;
            if (run.Offer(index) is not { } item) continue;
            var rect=Rack(i);
            int cx=rect.Center.X;
            bool focus=marketFocus>=0 ? marketFocus==i : rect.Contains(pointerX,pointerY);
            if (focus) rect.Y-=4;
            Illustration(item,rect);
            if (!run.Available(index)) Box(rect.X,rect.Y,rect.Width,rect.Height,ink*.65f);
            string price=run.Available(index) ? $"[{i+1}] ${run.OfferPrice(index)}" : "Belegt";
            int px=item.Single ? cx+80 : cx,py=item.Single ? 405 : 326;
            if(!item.Single) Frame(cx-66,317,132,31,focus ? ruby : new Color(126,83,42),gold);
            Center(px,py,price,focus ? white : item.Single ? gold : parchment,item.Single ? 1 : 2);
        }
        Frame(250,467,932,131,ink*.53f,petrol);
        Box(264,469,259,3,gold);
        Box(743,477,3,109,petrol);
        Box(759,469,210,3,jade);
        Label(270,481,$"Bestand   Lizenzen {run.Licenses.Count}/5",white);
        Label(769,481,$"Artikel {run.Bag.Count}/3",white);
        for(int i=0;i<8;i++)
        {
            var rect=Owned(i);
            var item=i<5 ? run.Licenses.ElementAtOrDefault(i) : run.Bag.ElementAtOrDefault(i-5);
            if(item==null) Slot(rect);
            else Illustration(item,rect);
        }
        Hint(260,680,notice!="" ? notice : run.BossRestriction.Length>0 ? run.BossRestriction :
            "[Tab] Details  [F1-F5] Ablegen  [Shift+F1-F5] Veredeln  [Z/X/C] Artikel  [K] Katalog  [Esc] Pause",gray,145);
    }

    void MarketDetail()
    {
        int slot=marketFocus>=0 ? marketFocus : OfferSlot(pointerX,pointerY);
        int i=marketFocus>=StockCount ? marketFocus-StockCount : OwnedAt(pointerX,pointerY);
        if(slot>=0 && slot<StockCount && run.Offer(shopPage*9+slot) is {} offer)
            {
                ItemInfo(offer,Rack(slot),shopPage*9+slot);
                if(tapped==slot) Label(260,699,"Erneut antippen zum Kaufen",gold,1);
            }
        else if(i>=0 && (i<5 ? run.Licenses.ElementAtOrDefault(i) : run.Bag.ElementAtOrDefault(i-5)) is {} item)
        {
            ItemInfo(item,Owned(i));
            if(i<5 && run.RefinementPrice(i)>=0) Label(34,619,$"F{i+1} +8 / ${run.RefinementPrice(i)}",gold,1);
        }
    }
}
