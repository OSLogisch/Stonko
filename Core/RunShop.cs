using System.Text.Json;
using System.Text.Json.Serialization;

namespace Stonko;

public static class ShopCatalog
{
    public static IReadOnlyList<Item> Items { get; } = Array.AsReadOnly(JsonSerializer.Deserialize<Item[]>(
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "shop.json")),
        new JsonSerializerOptions { Converters = { new JsonStringEnumConverter() } })!);

    public static Rules Apply(Rules rules) => rules with { Stock = Items.ToArray(), CatalogShop = true };
}

public sealed partial class Run
{
    static int RarityIndex(string? rarity) => rarity switch { "G" => 0, "U" => 1, "S" => 2, _ => 3 };

    public int OfferCount => rules.CatalogShop ? boardState?.Offers.Length ?? 0 : rules.Stock.Length;
    public Item? Offer(int slot)
    {
        if ((uint)slot >= OfferCount) return null;
        int index = rules.CatalogShop ? boardState!.Offers[slot] : slot;
        return index < 0 ? null : rules.Stock[index];
    }

    public bool CanRefresh => State == Phase.Shop && rules.CatalogShop && !AwaitingTrade &&
        boardState is { Refreshed: false };

    public bool Refresh()
    {
        if (!CanRefresh || !Pay(20)) return false;
        boardState!.Refreshed = true;
        DrawOffers();
        return true;
    }

    void OpenShop()
    {
        if (!rules.CatalogShop) return;
        var board = boardState!;
        board.Refreshed = false;
        board.Lot = null;
        board.Offers = new int[Complete(5) ? 9 : 8];
        board.OfferKinds = new bool[board.Offers.Length];
        Array.Fill(board.OfferKinds, true, 4, board.Offers.Length - 4);
        Array.Fill(board.Offers, -1);
        DrawOffers();
        board.CreativeOptions = Round == 1 && Complete(4) ? RandomArticles(3) : [];
        PrepareAuction();
    }

    void DrawOffers()
    {
        var offers = boardState!.Offers;
        Span<int> previous = stackalloc int[offers.Length];
        offers.CopyTo(previous);
        for (int slot = 0; slot < offers.Length; slot++)
            if (!sold[slot]) offers[slot] = -1;
        for (int slot = 0; slot < offers.Length; slot++)
        {
            if (sold[slot]) continue;
            bool single = boardState.OfferKinds.Length == offers.Length ? boardState.OfferKinds[slot] : slot >= 4;
            bool starter = rules.Board == 1 && boardState.Shops == 1 && slot == 0;
            string? preferred = null;
            if (!single && slot == 0 && !starter)
            {
                var candidates = licenses.Concat(bag).Select(item => item.Partner)
                    .Where(partner => partner is not null && Array.Exists(rules.Stock, item => item.Name == partner
                        && !item.Single && item.Rarity != "L" && !licenses.Contains(item))).ToArray();
                if (candidates.Length > 0) preferred = candidates[DrawIndex(candidates.Length)];
                else if (rules.Die > 0)
                {
                    string die = LoadoutCatalog.Standard.Dice[rules.Die - 1].Name;
                    var partners = rules.Stock.Where(item => !item.Single && item.Partner == die
                        && (item.Rarity != "L" || Ante >= 3) && !licenses.Contains(item)).ToArray();
                    if (partners.Length > 0) preferred = partners[DrawIndex(partners.Length)].Name;
                }
            }
            int desired = -1;
            if (!single && preferred is null)
            {
                int roll = DrawIndex(100);
                desired = roll < 55 ? 0 : roll < 85 ? 1 : roll < 98 ? 2 : Ante >= 3 ? 3 : 1;
                if (starter) desired = 0;
                if (slot == 3 && Ante >= 2 && offers[0] >= 0 && RarityIndex(rules.Stock[offers[0]].Rarity) == desired)
                    desired = (desired + 1) % (Ante >= 3 ? 4 : 3);
            }

            int match = -1, matches = 0, best = int.MaxValue;
            for (int index = 0; index < rules.Stock.Length; index++)
            {
                var item = rules.Stock[index];
                if ((starter && item.Code is not ("L01" or "L02" or "L03" or "L11" or "L51" or "L54" or "L72"))
                    || item.Single != single || item.Rarity == "L" && Ante < 3 || !CanOffer(item) ||
                    (!single && licenses.Contains(item)) || Array.IndexOf(offers, index) >= 0) continue;
                int rating = preferred is not null ? (item.Name == preferred ? 0 : 1)
                    : desired < 0 ? 0 : Math.Abs(RarityIndex(item.Rarity) - desired);
                if (index == previous[slot]) rating += 5;
                if (rating > best) continue;
                if (rating < best)
                {
                    match = index;
                    best = rating;
                    matches = 1;
                }
                else if (DrawIndex(++matches) == 0) match = index;
            }
            offers[slot] = match;
        }
    }

    bool CanOffer(Item item) => item.Code switch
    {
        "L23" or "C39" when rules.Sites.Length == 0 => false,
        "L23" when !rules.Map.Any(tile => tile > 0 && rules.Districts[tile - 1].Commercial) => false,
        "L28" when rules.Map.Count(tile => tile < 0) < 3 => false,
        "C17" when rules.Sites.Length < 2 => false,
        _ => true
    };

    int[] RandomArticles(int count, int exclude = -1)
    {
        var indices = new List<int>(rules.Stock.Length);
        for (int i = 0; i < rules.Stock.Length; i++)
            if (i != exclude && rules.Stock[i].Single && CanOffer(rules.Stock[i])) indices.Add(i);
        if (indices.Count < count) return [];
        var result = new int[count];
        for (int i = 0; i < count; i++)
        {
            int chosen = DrawIndex(indices.Count);
            result[i] = indices[chosen];
            indices[chosen] = indices[^1];
            indices.RemoveAt(indices.Count - 1);
        }
        return result;
    }

    public bool AwaitingTrade => boardState is { TradeOptions.Length: > 0 };
    public int TradeCount => boardState?.TradeOptions.Length ?? 0;
    public int CreativeCount => boardState?.CreativeOptions.Length ?? 0;
    public Item TradeItem(int index) => rules.Stock[boardState!.TradeOptions[index]];
    public Item CreativeItem(int index) => rules.Stock[boardState!.CreativeOptions[index]];

    public bool TakeCreativeItem(int index)
    {
        if (State != Phase.Shop || AwaitingTrade || boardState is not { } board ||
            (uint)index >= CreativeCount || bag.Count >= 3) return false;
        board.PaidItems[bag.Count] = 0;
        bag.Add(CreativeItem(index));
        board.CreativeOptions = [];
        return true;
    }

    bool ExtraOffers(bool single)
    {
        if (!rules.CatalogShop) return false;
        var board = boardState!;
        int before = board.Offers.Length;
        var indices = new List<int>();
        for (int i = 0; i < rules.Stock.Length; i++)
        {
            var item = rules.Stock[i];
            if (item.Single != single || Array.IndexOf(board.Offers, i) >= 0 || licenses.Contains(item)
                || (item.Rarity == "L" && Ante < 3) || !CanOffer(item)) continue;
            indices.Add(i);
        }
        if (indices.Count < 2) return false;
        int first = SelectExtra(), second = SelectExtra();

        int SelectExtra()
        {
            int roll = single ? 0 : DrawIndex(100);
            int rarity = roll < 55 ? 0 : roll < 85 ? 1 : roll < 98 ? 2 : Ante >= 3 ? 3 : 1;
            int distance = single ? 0 : indices.Min(i => Math.Abs(RarityIndex(rules.Stock[i].Rarity) - rarity));
            int found = -1, count = 0;
            foreach (int index in indices)
                if (single || Math.Abs(RarityIndex(rules.Stock[index].Rarity) - rarity) == distance)
                    if (DrawIndex(++count) == 0) found = index;
            indices.Remove(found);
            return found;
        }
        if (board.OfferKinds.Length != before) board.OfferKinds = board.Offers.Select((_, index) => index >= 4).ToArray();
        board.Offers = [..board.Offers, first, second];
        board.OfferKinds = [..board.OfferKinds, single, single];
        return true;
    }

    bool BeginTrade(int source, int target)
    {
        if ((uint)target >= bag.Count || target == source || AwaitingTrade) return false;
        var board = boardState!;
        var options = RandomArticles(3, Array.IndexOf(rules.Stock, bag[target]));
        if (options.Length < 3) return false;
        board.TradeSource = source;
        board.TradeTarget = target;
        board.TradeOptions = options;
        return true;
    }

    public bool ResolveTrade(int index)
    {
        if (State != Phase.Shop || !AwaitingTrade || index < -1 || index >= TradeCount) return false;
        var board = boardState!;
        if (index >= 0)
        {
            bag[board.TradeTarget] = TradeItem(index);
            board.PaidItems[board.TradeTarget] = 0;
            bag.RemoveAt(board.TradeSource);
            RemovePrice(board.PaidItems, board.TradeSource);
            if (Has("L40")) Earn(18,"L40");
        }
        board.TradeOptions = [];
        return true;
    }

}
