using System.Security.Cryptography;
using System.Text.Json;

namespace Stonko;

public sealed partial class Run
{
    const int SaveVersion = 1;

    sealed record Snapshot(
        int Version, string RulesId, int Seed, int RandomDraws, Phase State,
        bool Endless, int Money, int Profit, int Position, int Ante, int Round,
        int LastRoll, int LastIncome, int FixedRoll, int Extra, int[] Levels,
        bool[] Sold, int[] Licenses, int[] Bag, BoardState? BoardState, int Board, int Figure, int Die);

    static string RulesId(Rules rules) =>
        Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(rules)));

    public static bool MatchesRules(Rules rules, string id) => RulesId(rules) == id;

    public static (string RulesId, int Board, int Figure, int Die) SavedConfiguration(Stream source)
    {
        using var document = JsonDocument.Parse(source);
        var root = document.RootElement;
        if (root.ValueKind != JsonValueKind.Object || !root.TryGetProperty("RulesId", out var id)
            || id.ValueKind != JsonValueKind.String)
            throw new InvalidDataException("Spielregeln fehlen.");
        return (id.GetString()!, Choice("Board"), Choice("Figure"), Choice("Die"));

        int Choice(string name) => root.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out int choice)
            ? choice : 0;
    }

    public void Save(Stream destination)
    {
        JsonSerializer.Serialize(destination, new Snapshot(
            SaveVersion, RulesId(rules), seed, randomDraws, State, Endless, Money,
            Profit, Position, Ante, Round, LastRoll, LastIncome, fixedRoll, extra,
            levels, sold, licenses.Select(item => Array.IndexOf(rules.Stock, item)).ToArray(),
            bag.Select(item => Array.IndexOf(rules.Stock, item)).ToArray(), boardState, rules.Board, rules.Figure, rules.Die));
    }

    public static Run Load(Rules rules, Stream source, out int seed)
    {
        var save = JsonSerializer.Deserialize<Snapshot>(source);
        if (save is null || save.Version != SaveVersion || save.RulesId != RulesId(rules))
            throw new InvalidDataException("Spielstand passt nicht zur Spielversion.");
        if (!Enum.IsDefined(save.State) || save.Position < 0 || save.Position >= rules.Map.Length
            || save.Ante < 1 || save.Round is < 1 or > 3
            || save.Endless != (save.Ante > rules.Targets.Length)
            || save.Money < 0 || save.Profit < 0 || save.RandomDraws < 0
            || (save.BoardState is null) != (rules.Streets is null)
            || (save.BoardState is { } board && (board.Flat?.Length != rules.Map.Length
                || board.ArticlePercent?.Length != rules.Map.Length || board.ArticleTransit?.Length != rules.Map.Length
                || board.FacesOverride is { } faces && (faces.Length < 1 || faces.Length > rules.Faces.Length || faces.Any(face => face < 1 || face > 6))
                || board.DieUpgrade is < 0 or > 2 || board.RefinedCodes is null
                || board.Amplifiers is < 0 or > 4 || board.PaidStages?.Length != 60
                || board.FestivalDistricts?.Length != 12 || board.PaidLicenses?.Length != 5
                || board.PaidItems?.Length != 3 || board.ProgressiveRent?.Length != 20
                || board.MirrorFlats?.Length != 20
                || board.TileOrder is { } order && (order.Length != rules.Map.Length
                    || order.Distinct().Count() != order.Length
                    || order.Where((tile, index) => (uint)tile >= order.Length
                        || (rules.Map[tile] <= 0 || rules.Map[index] <= 0) && tile != index).Any())
                || board.Offers is null || board.OfferKinds is null
                || (board.OfferKinds.Length != 0 && board.OfferKinds.Length != board.Offers.Length)
                || !ValidShopChoices(board.CreativeOptions) || !ValidShopChoices(board.TradeOptions)
                || (board.TradeOptions.Length > 0 && (save.State != Phase.Shop || board.TradeSource < 0
                    || board.TradeSource >= save.Bag.Length || board.TradeTarget < 0 || board.TradeTarget >= save.Bag.Length
                    || board.TradeTarget == board.TradeSource))
                || (rules.CatalogShop && (board.Offers.Length > 15
                    || (save.State == Phase.Shop && board.Offers.Length < 8)
                    || board.Offers.Any(i => i < -1 || i >= rules.Stock.Length)))))
            || save.Levels?.Length != rules.Map.Length || save.Sold?.Length != rules.Stock.Length
            || !ValidSlots(save.Licenses, false, 5) || !ValidSlots(save.Bag, true, 3))
            throw new InvalidDataException("Ungueltiger Spielstand.");

        var run = new Run(rules, save.Seed) { boardState = save.BoardState };
        for (int i = 0; i < save.Levels.Length; i++)
        {
            int level = save.Levels[i];
            int tile = run.DistrictAt(i);
            int maxLevel = tile < 0 ? rules.Sites.Length : tile > 0 ? rules.Levels.Length : 0;
            if (level < 0 || level > maxLevel)
                throw new InvalidDataException("Ungueltige Baustufe.");
            run.levels[i] = level;
            if (level == 0) continue;
            if (tile < 0) run.modifiers.Add(rules.Sites[level - 1]);
            else
            {
                run.holdings[tile - 1]++;
            }
        }
        foreach (int index in save.Licenses)
        {
            var item = rules.Stock[index];
            run.licenses.Add(item);
            run.modifiers.Add(item);
        }
        foreach (int index in save.Bag) run.bag.Add(rules.Stock[index]);

        save.Sold.CopyTo(run.sold, 0);
        for (int i = 0; i < save.RandomDraws; i++) run.DrawFace();
        run.State = save.State;
        run.Endless = save.Endless;
        run.Money = save.Money;
        run.Profit = save.Profit;
        run.Position = save.Position;
        run.Ante = save.Ante;
        run.Round = save.Round;
        run.LastRoll = save.LastRoll;
        run.LastIncome = save.LastIncome;
        run.fixedRoll = save.FixedRoll;
        run.extra = save.Extra;
        seed = save.Seed;
        return run;

        bool ValidShopChoices(int[]? choices) => choices is not null && choices.Length is 0 or 3
            && choices.All(index => (uint)index < rules.Stock.Length && rules.Stock[index].Single);

        bool ValidSlots(int[]? slots, bool single, int limit) =>
            slots is not null && slots.Length <= limit &&
            slots.All(index => (uint)index < rules.Stock.Length && rules.Stock[index].Single == single)
            && (single || slots.Distinct().Count() == slots.Length);
    }
}
