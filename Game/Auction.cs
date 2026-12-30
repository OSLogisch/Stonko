using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Stonko;

sealed partial class City
{
    bool auction,shopMap,eventOpen;
    int raise=1,bump;
    static readonly string[] Rivals=["Krüger","Stein","Hafen AG"];
    void Mystery(int cx,int y,int z)
    {
        Frame(cx-26*z,y,52*z,78*z,parchment,gold);
        Print(800,3140,48,74,new(cx-24*z,y+2*z,48*z,74*z));
        Center(cx,y+27*z,"?",parchment,3*z);
        if(z>1) Center(cx,y+61*z,"Mystery",white,2);
    }
    bool MarketAction(Keys key)
    {
        if (shopMap) { shopMap=false; return true; }
        if (key==Keys.F6 || key==Keys.F9) return Act(key);
        if (run.Lot is not {} lot) return false;
        if (key is Keys.Escape or Keys.Back || lot.Closed && key==Keys.Enter)
        {
            if(lot.Started && !lot.Closed) run.Fold();
            auction=false;
            return true;
        }
        if(lot.Closed) return false;
        if(key==Keys.F) return run.Fold();
        if(key==Keys.Enter)
        {
            if(!run.Bid(lot.Price+raise)) return false;
            bump=animate ? 12 : 0;
            raise=1;
            return true;
        }
        int delta=key switch { Keys.Left=>-1,Keys.Right=>1,Keys.D1=>10,Keys.D2=>25,Keys.Down=>-10,_=>0 };
        raise=Math.Clamp(raise+delta,1,Math.Max(1,run.Money-lot.Price));
        return delta!=0;
    }
    void AuctionView()
    {
        if(run.Lot is not {} lot) return;
        CityPlan();
        Box(0,0,1200,720,ink*.39f);
        Label(34,32,"Versteigerung",white,4);
        Label(905,32,$"${run.Money}",gold,3);
        Label(36,132,"Mitbieter",white);
        for(int i=0;i<3;i++)
        {
            int y=172+i*139;
            bool leader=lot.Leader==i;
            Frame(28,y,290,121,leader ? petrol : Color.Lerp(ink,Covers[4+i*3],.36f),leader ? gold : Covers[4+i*3]);
            Sprite(320+(i+4)*34,2490,34,46,39,y+12,2);
            Label(124,y+14,Rivals[i],white);
            Label(124,y+44,$"${lot.Bids[i]}",gold,3);
            Label(124,y+88,leader ? "Höchstgebot" : lot.Closed || lot.Limits[i]<=lot.Price ? "Ausgestiegen" : "Aktiv",gray);
        }
        Frame(340,126,488,464,panel,blue);
        Center(584,150,$"Los 01   /   {lot.Category}",gold);
        Frame(355,187,458,301,new Color(69,36,55),new Color(135,73,70));
        for(int j=0;j<14;j++) Box(366+j*31,198,14,275,new Color(130,53,67)*.24f);
        Print(850,3140,122,20,new(401,414,366,60));
        int y0=207-bump;
        if(!lot.Closed) Mystery(584,y0,3);
        else if(run.Prize is {} item)
            Illustration(item,item.Single ? new(448,y0+22,272,204) : new(504,y0,160,240));
        else EventArt(lot.Event,584,y0+43);
        Frame(364,494,440,34,new Color(91,62,71),petrol);
        Center(584,503,lot.Closed ? run.Prize?.Name ?? Stonko.Run.Events[lot.Event].Title :
            $"Seltenheit   {lot.Rarity}",parchment);
        if(lot.Closed) Paragraph(362,534,run.Prize?.Hint ?? Stonko.Run.Events[lot.Event].Effect,white,72,5,1);
        Frame(850,126,320,464,ink,blue);
        Center(1010,153,"Aktuelles Gebot",white);
        Center(1010,201-bump,$"${lot.Price}",gold,4);
        Center(1010,254,lot.Leader>=0 ? Rivals[lot.Leader] : lot.Closed ? "Du gewinnst!" : "Kein Gebot",mint);
        if(!lot.Closed)
        {
            Center(1010,309,"Gebot  [Links/Rechts]",gray);
            Center(1010,340,$"${(long)lot.Price+raise}",white,3);
            for(int i=0;i<2;i++)
            {
                Frame(866+148*i,392,136,48,petrol,blue);
                Center(934+148*i,408,i==0 ? "[1] +10" : "[2] +25",white);
            }
            Frame(866,453,285,52,ruby,gold);
            Center(1008,471,run.Money<=lot.Price ? "Zu wenig Geld" : "[Enter] Bieten",white);
            Frame(866,520,285,49,panel,blue);
            Center(1008,536,"[F] Passen",white);
        }
        else {
            Frame(866,430,285,58,ruby,gold);
            Center(1010,453,"[Enter] Zum Markt",white);
        }
        Center(600,646,lot.Started && !lot.Closed ? "[Esc] Passen und zurück" : "[Esc] Zurück    Nur der Gewinner zahlt",white);
    }
    void EventArt(int id,int cx,int y)
    {
        Frame(cx-120,y,240,158,Color.Lerp(panel,Covers[id],.55f),gold);
        Building(new[]{49,5,50,17,30,12}[id],cx-64,y+10,2);
    }
    void EventView()
    {
        int id=run.LastEvent;
        var card=Stonko.Run.Events[id];
        EventArt(id,603,143);
        Info(new(809,318,200,30),card.Title,"Ereignis",card.Effect);
        Frame(480,444,246,34,ink,blue);
        Center(603,454,"Klick / Enter",white);
    }
}
