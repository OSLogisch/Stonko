using System.Text.Json;

namespace Stonko;

public sealed record Figure(string Name, string Appearance, string Description, string Starter);
public sealed record Die(string Name, int[] Faces, string Description, string UpgradeA, string UpgradeB);
public sealed record LoadoutCatalog(Figure[] Figures, Die[] Dice)
{
    public static LoadoutCatalog Standard { get; } = JsonSerializer.Deserialize<LoadoutCatalog>(
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "loadouts.json")))!;

    public Rules Apply(Rules rules, int figure, int die) =>
        rules with { Figure = figure + 1, Die = die + 1, Faces = Dice[die].Faces };
}
