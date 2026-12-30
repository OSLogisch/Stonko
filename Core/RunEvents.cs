namespace Stonko;

public sealed partial class Run
{
    public record EventCard(string Title, string Effect);
    public static readonly EventCard[] Events = [
        new("Baufonds", "+$12 und $8 je eigener Anlage"),
        new("Rohrbruch", "Reparatur kostet bis zu $15"),
        new("Besucherwelle", "+25 Prozentpunkte Miete bis Rundenende"),
        new("Umleitung", "-15 Prozentpunkte Miete bis Rundenende"),
        new("Steuerrabatt", "+$6 je eigener Straße"),
        new("Markttag", "$15 Rabatt auf eine Lizenz")
    ];
    public bool EventField(int tile) => rules.CatalogShop && boardState != null && tile is 5 or 15;
    public int EventCount => boardState?.Events.Count ?? 0;
    public int LastEvent => EventCount == 0 ? -1 : boardState!.Events[^1];
    public int Traffic => boardState?.Traffic ?? 0;
    // Separate streams keep dice and market RNG stable.
    int EventDraw() => new Random(unchecked(seed * 397 + EventCount * 7919)).Next(Events.Length);
    void ResolveEvent(int id)
    {
        var board = boardState!;
        board.Events.Add(id);
        switch (id)
        {
            case 0: Earn(12 + 8 * Enumerable.Range(1,3).Count(i => SiteType(5*i)>0),Events[id].Title); break;
            case 1: PayFee(Math.Min(15, Money)); break;
            case 2: board.Traffic = 25; break;
            case 3: board.Traffic = -15; break;
            case 4: Earn(6 * holdings.Sum(),Events[id].Title); break;
            case 5: if (State==Phase.Shop) board.LicenseCoupon += 15; else board.NextCoupon += 15; break;
        }
    }

    public sealed class Auction
    {
        public string? Code { get; set; }
        public int Event { get; set; } = -1;
        public string Category { get; set; } = "";
        public string Rarity { get; set; } = "?";
        public int[] Limits { get; set; } = [];
        public int[] Bids { get; set; } = new int[3];
        public int Leader { get; set; } = -1;
        public int Price { get; set; }
        public bool Started { get; set; }
        public bool Closed { get; set; }
    }
    public Auction? Lot => State == Phase.Shop ? boardState?.Lot : null;
    public Item? Prize => Lot?.Code is string code ? Array.Find(rules.Stock,x=>x.Code==code) : null;
    public bool CanBid => Lot is { Closed:false } && !AwaitingTrade &&
        (Lot.Event >= 0 || Prize is {} item && (item.Single ? bag.Count<3 && !bag.Contains(item)
            : licenses.Count<5 && !licenses.Contains(item)));

    void PrepareAuction()
    {
        var board = boardState!;
        var rng = new Random(unchecked(seed * 271 + board.Shops * 733));
        if (rng.Next(100)>=42) return;
        var lot = new Auction();
        int kind = rng.Next(3);
        var pool = rules.Stock.Where(i=>i.Single==(kind==1) && CanOffer(i) &&
            (Ante>=3 || i.Rarity!="L") && !bag.Contains(i) && !licenses.Contains(i)
            && !board.Offers.Contains(Array.IndexOf(rules.Stock,i))).OrderBy(i=>i.Code,StringComparer.Ordinal).ToArray();
        int basis = 14;
        if (kind==2 || pool.Length==0 || (kind==1 ? bag.Count>=3 : licenses.Count>=5))
        {
            lot.Category="Ereignis";
            lot.Event=EventDraw();
        }
        else
        {
            var item=pool[rng.Next(pool.Length)];
            lot.Code=item.Code;
            lot.Category=item.Single ? "Artikel" : "Lizenz";
            if (rng.Next(2)==0) lot.Rarity=item.Rarity ?? "G";
            basis=item.Single ? 18 : lot.Rarity switch { "G"=>68,"U"=>92,"S"=>128,"L"=>188,_=>82 };
        }
        // Public catalog medians less a mystery discount. Unknown licenses use one common budget.
        int value=lot.Event>=0 ? 8 : basis+Math.Min(12,Ante*2);
        lot.Limits=[rng.Next(value/4,value*3/4),rng.Next(value/2,value+1),
            rng.Next(4)==0 ? 0 : rng.Next(value*2/3,value*5/4)];
        board.Lot=lot;
    }

    public bool Bid(int amount)
    {
        if (!CanBid || Lot is not {} lot || amount<=lot.Price || amount>Money) return false;
        lot.Started=true;
        lot.Price=amount;
        for(int k=1;k<=3;k++)
        {
            int i=(lot.Leader+k)%3;
            int step=i==2 ? 5 : 1;
            if (lot.Limits[i]<=amount) continue;
            lot.Leader=i;
            lot.Price=lot.Bids[i]=Math.Min(lot.Limits[i],amount+step);
            return true;
        }
        lot.Closed=true;
        lot.Leader=-1;
        Post(-amount,"Auktion");
        boardState!.ShopPurchased=true;
        if (lot.Event>=0) ResolveEvent(lot.Event);
        else Receive(Prize!,amount);
        return true;
    }

    public bool Fold()
    {
        if (Lot is not { Closed:false } lot) return false;
        lot.Closed=true;
        lot.Leader=Array.IndexOf(lot.Limits,lot.Limits.Max());
        lot.Price=lot.Bids[lot.Leader]=Math.Min(lot.Limits.Max(),Math.Max(lot.Price,lot.Limits.Order().ElementAt(1)+1));
        return true;
    }
}
