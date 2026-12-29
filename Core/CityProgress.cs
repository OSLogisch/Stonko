using System.Text.Json;

namespace Stonko;

public sealed record CityDifficulty(string Name, int TargetPercent)
{
    public Rules Apply(Rules rules) => TargetPercent == 100 ? rules : rules with
    {
        Targets = rules.Targets.Select(target =>
            (int)Math.Min(int.MaxValue, (target * (long)TargetPercent + 99) / 100)).ToArray()
    };
}

public sealed class CityProgress
{
    public static IReadOnlyList<CityDifficulty> Cities { get; } = Array.AsReadOnly<CityDifficulty>(
        [new("Leipzig", 100), new("Hamburg", 115), new("Sydney", 130)]);

    public int Cleared { get; private set; }
    public bool Available(int index) => (uint)index < Cities.Count && index <= Cleared;

    public bool RecordVictory(int index, Run run)
    {
        if (run.State != Phase.Won || !Available(index) || index != Cleared) return false;
        Cleared++;
        return true;
    }

    public void Save(Stream destination) => JsonSerializer.Serialize(destination, Cleared);

    public static CityProgress Load(Stream source)
    {
        int cleared = JsonSerializer.Deserialize<int>(source);
        if (cleared < 0 || cleared > Cities.Count) throw new InvalidDataException("Ungueltiges Profil.");
        return new CityProgress { Cleared = cleared };
    }
}
