using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Stonko;

sealed partial class City
{
    Stonko.Run.Entry[] entries=[];
    int cashBefore,profitBefore,receiptPage=-1;
    const int Rows=6;
    int Duration => 30+Math.Min(entries.Length,8)*6;
    int Visible => !animate || receiptPage>=0 || payout<=30 ? entries.Length :
        1+(Duration-payout)*entries.Length/(Duration-30);
    bool ShowReceipt => entries.Length>0 && (payout>0 || receiptPage>=0);
    int ActiveIndex => receiptPage>=0 ? Math.Min(entries.Length-1,(receiptPage+1)*Rows-1) : Visible-1;

    bool HandleAction(Keys key)
    {
        if(key==Keys.I && screen==Screen.Game && Playing && entries.Length>0)
        {
            receiptPage=(receiptPage+1)*Rows>=entries.Length ? -1 : receiptPage+1;
            payout=0;
            return true;
        }
        if(receiptPage>=0 && key==Keys.Escape) { receiptPage=-1; return true; }
        receiptPage=-1;
        var original=run;
        int money=run.Money, profit=run.Profit,round=run.Round;
        run.BeginReceipt();
        bool ok=Navigate(key);
        original.EndReceipt();
        if(original!=run || round!=run.Round || run.State!=Phase.Play) { entries=[]; payout=0; }
        else if(run.Receipt.Count>0 || key==Keys.Space && ok)
        {
            entries=run.Receipt.ToArray();
            cashBefore=money;
            profitBefore=profit;
            payout=entries.Length==0 ? 0 : animate ? Duration : 45;
        }
        return ok;
    }

    int DisplayBalance(bool progress)
    {
        if(!ShowReceipt || Visible==entries.Length) return progress ? run.Profit : run.Money;
        int result=progress ? profitBefore : cashBefore;
        for(int i=0;i<Visible;i++) result+=progress ? entries[i].Progress : entries[i].Cash;
        return result;
    }

    static string Signed(int amount) => amount<0 ? $"-${-(long)amount}" : $"+${amount}";
    string EntryName(Stonko.Run.Entry e)
    {
        if(e.Source=="Miete") return run.StreetAt(e.Tile)?.Name ?? $"Feld {e.Tile}";
        if(e.Source.Length is 3 or 4 && e.Source[0] is 'C' or 'L')
            return ShopCatalog.Items.FirstOrDefault(i=>i.Code==e.Source)?.Name ?? e.Source;
        return e.Source;
    }

    void DrawReceipt()
    {
        int active=ActiveIndex,first=receiptPage>=0 ? receiptPage*Rows : Math.Max(0,active-Rows+1);
        int count=active-first+1;
        int bottom=100+count*25;
        Frame(650,54,368,bottom-12,ink,gold);
        Label(666,69,"Ertrag dieses Zugs",parchment);
        Label(931,73,$"[I] {active+1}/{entries.Length}",gray,1);
        Box(662,92,342,2,petrol);
        int sum=0;
        for(int i=0;i<=active;i++)
        {
            var e=entries[i];
            sum+=e.Cash;
            if(i<first) continue;
            int y=101+(i-first)*25;
            string name=EntryName(e),value=e.Detail ?? Signed(e.Cash);
            Label(666,y,name,i==active ? gold : white,name.Length>17 ? 1 : 2);
            int size=value.Length>10 ? 1 : 2;
            Label(1000-value.Length*6*size,y,value,e.Detail!=null ? gold : e.Cash<0 ? ruby : mint,size);
        }
        Box(662,bottom,342,2,petrol);
        Label(666,bottom+11,active==entries.Length-1 ? "Gesamt" : "Zwischensumme",parchment);
        string total=Signed(sum);
        Label(1000-total.Length*12,bottom+11,total,sum<0 ? ruby : gold);
        if(!animate || receiptPage>=0 || payout<=20) return;
        var row=entries[active];
        string tag=row.Detail ?? Signed(row.Cash);
        int slot=ActiveSlot(),cx=slot<0 ? 570 : 503+slot*114;
        int w=tag.Length*12+26,y0=(slot<0 ? 158 : 498)+payout%6;
        Frame(cx-w/2,y0,w,34,ink,gold);
        Center(cx,y0+9,tag,row.Cash<0 ? ruby : row.Detail!=null ? gold : mint);
    }

    int ActiveSlot()
    {
        if(!ShowReceipt || !animate || payout<=20) return -1;
        for(int i=0;i<run.Licenses.Count;i++)
            if(run.Licenses[i].Code==entries[ActiveIndex].Source) return i;
        return -1;
    }
}
