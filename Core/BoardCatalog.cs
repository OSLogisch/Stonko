using System.Text.Json;

namespace Stonko;

public sealed record Street(string Name, string Description, string Partner);
public sealed record Board(string Name, int[] Districts, string Description);
public sealed record BoardCatalog(District[] Districts, Street[] Streets, Board[] Boards)
{
    public static BoardCatalog Standard { get; } = JsonSerializer.Deserialize<BoardCatalog>(
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "boards.json")))!;

    public Rules Apply(Rules rules, int board)
    {
        var map = new int[20];
        var streets = new int[map.Length];
        for (int block = 0; block < 4; block++)
        {
            int district = Boards[board].Districts[block];
            for (int offset = 0; offset < 4; offset++)
            {
                int tile = 1 + block * 5 + offset;
                map[tile] = district;
                streets[tile] = (district - 1) * 4 + offset + 1;
            }
            if (block < 3) map[5 + block * 5] = -1;
        }
        return rules with { Map = map, Districts = Districts, Streets = streets, Board = board + 1 };
    }
}
