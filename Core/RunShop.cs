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

    public bool CanRefresh => State == Phase.Shop && rules.CatalogShop && boardState is { Refreshed: false };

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
        board.Offers = new int[Complete(5) ? 9 : 8];
        Array.Fill(board.Offers, -1);
        DrawOffers();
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
            bool single = slot >= 4;
            bool starter = rules.Board == 1 && boardState.Shops == 1 && slot == 0;
            string? preferred = null;
            if (!single && slot == 0 && !starter)
            {
                var candidates = licenses.Concat(bag).Select(item => item.Partner)
                    .Where(partner => partner is not null && Array.Exists(rules.Stock, item => item.Name == partner
                        && !item.Single && item.Rarity != "L" && !licenses.Contains(item))).ToArray();
                if (candidates.Length > 0) preferred = candidates[DrawIndex(candidates.Length)];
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
                    || item.Single != single || item.Rarity == "L" && Ante < 3 ||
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
}
