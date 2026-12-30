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
        if (item.Single) Print(id%20*32,2988+id/20*32,32,32,rect);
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
        int width=single ? Math.Min(104,step-12) : Math.Min(144,step-20);
        return new(270+step*rank+(step-width)/2,single ? 478 : 132,width,single ? 72 : width*3/2);
    }

    int OfferSlot(int x,int y)
    {
        for(int i=0;i<StockCount;i++)
            if (Rack(i).Contains(x,y)) return i;
        return -1;
    }

    void Market()
    {
        Frame(16,105,215,191,ink,blue);
        Label(32,128,"Rundengewinn",gray);
        Label(32,165,$"${run.Profit}",mint,3);
        Label(32,218,"Bossziel",gray);
        Label(32,252,$"${run.Target}",white,3);
        Frame(16,314,215,58,run.CanRefresh ? jade : panel,petrol);
        Center(124,334,"[R] Neu ziehen",white);
        Center(124,386,"$20",gold);
        Frame(16,421,215,157,ink,blue);
        Label(28,435,$"Lizenzen {run.Licenses.Count}/5",white);
        Item? detail=null;
        for (int i=0;i<5;i++)
        {
            int x=32+i*38;
            Box(x,465,27,42,panel);
            if (i>=run.Licenses.Count) continue;
            var item=run.Licenses[i];
            Illustration(item,new(x,465,27,42));
            if (Over(x-4,460,36,54))
            {
                detail=item;
                int price=run.RefinementPrice(i);
                if (price>=0) Label(30,592,$"F{i+1} +8 / ${price}",gold);
            }
        }
        for (int i=0;i<run.Bag.Count;i++)
        {
            Illustration(run.Bag[i],new(29+64*i,524,40,40));
            Label(71+64*i,548,"ZXC"[i].ToString(),white,1);
            if (Over(26+64*i,520,58,48)) detail=run.Bag[i];
        }
        Frame(16,646,215,57,ruby,Color.Lerp(ruby,white,.3f));
        Center(124,666,"[Enter] Weiter",white);
        Frame(250,82,932,328,new Color(35,54,93),petrol);
        Frame(250,424,932,172,new Color(32,79,85),petrol);
        Label(275,98,"Lizenzen",white);
        Label(275,442,"Artikel",white);
        for (int i=0;i<StockCount;i++)
        {
            int index=shopPage*9+i;
            if (run.Offer(index) is not { } item) continue;
            var rect=Rack(i);
            int cx=rect.Center.X;
            bool focus=marketFocus>=0 ? marketFocus==i : rect.Contains(pointerX,pointerY);
            if (focus) { detail=item; rect.Y-=6; }
            if (item.Single)
            {
                Frame(rect.X,rect.Y,rect.Width,rect.Height,Color.Lerp(panel,Covers[(i+4)%12],.52f),focus ? gold : petrol);
                Illustration(item,new(cx-32,rect.Y+4,64,64));
            }
            else Illustration(item,rect);
            if (!run.Available(index)) Box(rect.X,rect.Y,rect.Width,rect.Height,ink*.65f);
            int y=item.Single ? 558 : 363;
            string price=run.Available(index) ? $"[{i+1}] ${run.OfferPrice(index)}" : "Belegt";
            if (!item.Single) Frame(cx-67,y-5,134,36,focus ? ruby : new Color(126,83,42),gold);
            Center(cx,y+4,price,focus ? white : item.Single ? gold : parchment);
        }
        Frame(250,662,932,46,ink,petrol);
        if (detail!=null)
        {
            Label(264,677,detail.Name,gold,detail.Name.Length>18 ? 1 : 2);
            Hint(495,675,detail.Hint,white,110);
        }
        else Hint(265,677,notice!="" ? notice : run.BossRestriction.Length>0 ? run.BossRestriction :
            "[Tab] Details   [F1-F5] Ablegen   [SHIFT+F1-F5] Veredeln   [Z/X/C] Artikel   [K] Katalog   [Esc] Pause",gray,145);
    }
}
