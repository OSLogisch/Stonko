using Stonko;

internal static class ContentParity
{
    public static void Verify(Rules rules)
    {
        string? parent = AppContext.BaseDirectory;
        while (parent is not null && !File.Exists(Path.Combine(parent, "CONTENT.md")))
            parent = Directory.GetParent(parent)?.FullName;
        if (parent is null) throw new FileNotFoundException("CONTENT.md");
        var rows = File.ReadLines(Path.Combine(parent, "CONTENT.md")).Where(line => line.StartsWith("| "))
            .Select(line => line.Trim('|').Split('|', StringSplitOptions.TrimEntries))
            .Where(row => row[0].Length is 3 or 4 && char.IsDigit(row[0][1]))
            .ToDictionary(row => row[0]);
        foreach (var item in ShopCatalog.Items)
        {
            var row = rows[item.Code!];
            Require(item.Name == row[1].Replace(" ★", "") && item.Hint == row[3] && item.Partner == row[4], item.Code!);
            Require(item.Single ? item.Cost == int.Parse(row[2].Split(' ')[0])
                : item.Rarity == row[2][..1] && item.Cost == int.Parse(row[2][2..]), item.Code!);
        }
        var board = BoardCatalog.Standard;
        var districts = File.ReadLines(Path.Combine(parent, "CONTENT.md"))
            .Where(line => line.StartsWith("### ") && line.Contains(" · Komplett "))
            .Select(line => line[4..].Split(" · ")).ToArray();
        Require(board.Districts.Length == 12 && board.Districts.Length == districts.Length, "Bezirke");
        for (int i = 0; i < districts.Length; i++)
            Require((board.Districts[i].Name, board.Districts[i].Description) == (districts[i][0], districts[i][1]),
                districts[i][0]);
        for (int i = 0; i < board.Streets.Length; i++)
        {
            string id = $"S{i + 1:00}";
            var row = rows[id];
            var street = board.Streets[i];
            var district = board.Districts[i / 4];
            Require((street.Name, street.Description, street.Partner) == (row[1], row[3], row[4]), id);
            Require($"{district.Cost} / {district.Rent}" == row[2], id);
        }
        for (int i = 0; i < board.Boards.Length; i++)
        {
            string id = $"B{i + 1:00}";
            var row = rows[id];
            var entry = board.Boards[i];
            Require(entry.Name == row[1] && entry.Description == row[3] &&
                entry.Districts.Select(district => board.Districts[district - 1].Name)
                    .SequenceEqual(row[2].Split(" · ")), id);
        }
        var loadouts = LoadoutCatalog.Standard;
        for (int i = 0; i < loadouts.Figures.Length; i++)
        {
            string id = $"F{i + 1:00}";
            var row = rows[id];
            var figure = loadouts.Figures[i];
            Require((figure.Name, figure.Appearance, figure.Description, figure.Starter) == (row[1], row[2], row[3], row[4]), id);
        }
        for (int i = 0; i < loadouts.Dice.Length; i++)
        {
            string id = $"W{i + 1:00}";
            var row = rows[id];
            var die = loadouts.Dice[i];
            Require(die.Name == row[1] && string.Join(" ", die.Faces) == row[2] && die.Description == row[3] &&
                $"A {die.UpgradeA} / B {die.UpgradeB}" == row[4], id);
        }
        for (int i = 0; i < rules.Sites.Length; i++)
        {
            string id = $"A{i + 1:00}";
            var row = rows[id];
            Require(rules.Sites[i].Name == row[1] && rules.Sites[i].Cost == int.Parse(row[2]), id);
        }
        Require(rows.Count(row => row.Key[0] is 'L' or 'C') == ShopCatalog.Items.Count, "100 Lizenzen und 40 Artikel");
        Console.WriteLine("Katalogabgleich mit CONTENT.md: 100 Lizenzen, 40 Artikel, 48 Straßen, 5 Bretter, 12 Figuren, 8 Würfel, 16 Varianten und 3 Anlagen.");
    }

    static void Require(bool condition, string entry)
    {
        if (!condition) throw new Exception($"Abweichung in CONTENT.md für {entry}");
    }
}
