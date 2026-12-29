using Stonko;

sealed record CatalogEntry(string Name, string Description, RewardCategory? Category = null, int Index = -1);

sealed record CatalogSection(string Name, CatalogEntry[] Entries)
{
    public static CatalogSection[] FromRules(Rules rules) =>
    [
        new("Run-Ausstattung",
        [
            new("Brett", $"{rules.Map.Length} Felder, {rules.Districts.Length} Bezirke, " +
                $"{rules.Map.Count(tile => tile < 0)} Infrastrukturplaetze"),
            new("Spielfigur", "Startfigur"),
            new("Wuerfel", $"Augen: {string.Join(", ", rules.Faces)}")
        ]),
        new("Lizenzen", ShopCatalog.Items.Where(item => !item.Single).Select(Describe).ToArray()),
        new("Consumables", ShopCatalog.Items.Where(item => item.Single).Select(Describe).ToArray()),
        new("Infrastruktur", rules.Sites.Select((item, index) =>
            new CatalogEntry(item.Name, $"${item.Cost} {item.Hint}. {SiteUpgrade(index + 1)}")).ToArray()),
        new("Bezirke", BoardCatalog.Standard.Districts.Select(district => new CatalogEntry(district.Name,
            $"Kauf ${district.Cost}   Grundmiete ${district.Rent}. {district.Description}")).ToArray()),
        new("Strassen", BoardCatalog.Standard.Streets.Select((street, index) =>
            new CatalogEntry($"S{index + 1:00} {street.Name}", $"{street.Description} Partner: {street.Partner}")).ToArray()),
        new("Bretter", BoardCatalog.Standard.Boards.Select((board, index) =>
            new CatalogEntry($"B{index + 1:00} {board.Name}", board.Description, RewardCategory.Board, index)).ToArray()),
        new("Figuren", LoadoutCatalog.Standard.Figures.Select((figure, index) =>
            new CatalogEntry($"F{index + 1:00} {figure.Name}", $"{figure.Appearance}. {figure.Description}", RewardCategory.Figure, index)).ToArray()),
        new("Wuerfel", LoadoutCatalog.Standard.Dice.SelectMany((die, index) => new[]
        {
            new CatalogEntry($"W{index + 1:00} {die.Name}", $"Seiten {string.Join(" ", die.Faces)}  {die.Description}", RewardCategory.Die, index),
            new CatalogEntry($"W{index + 1:00} A", die.UpgradeA, RewardCategory.Die, index),
            new CatalogEntry($"W{index + 1:00} B", die.UpgradeB, RewardCategory.Die, index)
        }).ToArray())
    ];

    static string SiteUpgrade(int type) => type switch
    {
        1 => "Regionalhalt: Nachbarstrassen +30% Ueberfahrt",
        2 => "Freihafen: Erste Gewerbeueberfahrt +50%",
        _ => "Direktflug: Bei 5/6 naechste Landemiete +25%, zwei Ladungen"
    };

    static CatalogEntry Describe(Item item) => new($"{item.Code} {item.Name}",
        $"${item.Cost} {item.Rarity}   {item.Hint} Partner: {item.Partner}");
}
