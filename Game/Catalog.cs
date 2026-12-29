using Stonko;

sealed record CatalogEntry(string Name, string Description);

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
        new("Lizenzen", rules.Stock.Where(item => !item.Single).Select(Describe).ToArray()),
        new("Consumables", rules.Stock.Where(item => item.Single).Select(Describe).ToArray()),
        new("Infrastruktur", rules.Sites.Select(Describe).ToArray()),
        new("Bezirke", rules.Districts.Select(district => new CatalogEntry(district.Name,
            $"Kauf ${district.Cost}   Grundmiete ${district.Rent}")).ToArray())
    ];

    static CatalogEntry Describe(Item item) => new(item.Name, $"${item.Cost}   {item.Hint}");
}
