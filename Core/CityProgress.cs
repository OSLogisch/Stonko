using System.Text.Json;

namespace Stonko;

public sealed record CityDifficulty(string Name, int TargetPercent, BossRule Restriction = BossRule.None)
{
    public Rules Apply(Rules rules) => TargetPercent == 100 ? rules : rules with
    {
        Targets = rules.Targets.Select(target =>
            (int)Math.Min(int.MaxValue, (target * (long)TargetPercent + 99) / 100)).ToArray()
    };
}

public enum RewardCategory { Board, Figure, Die }

public sealed class CityProgress
{
    public static IReadOnlyList<CityDifficulty> Cities { get; } = Array.AsReadOnly<CityDifficulty>(
        [new("Leipzig", 100), new("Hamburg", 115, BossRule.FirstTransitRent), new("Sydney", 130, BossRule.FirstEcho)]);

    static readonly int[] Pools = [0b10, 0b1110, 0b110];
    readonly int[] unlocks = [1, 1, 1];
    readonly HashSet<Guid> victories = [];
    int claimed;

    sealed record Profile(int Cleared, int[] Unlocks, Guid[] Victories, int Claimed, int Pending);

    public int Cleared { get; private set; }
    public int Pending { get; private set; }
    public bool Available(int index) => (uint)index < Cities.Count && index <= Cleared;
    public bool Unlocked(RewardCategory category, int index) => (uint)index < 16
        && (unlocks[(int)category] & (1 << index)) != 0;
    public bool CanClaim(RewardCategory category) => Pending > 0
        && (Pools[(int)category] & ~unlocks[(int)category]) != 0;

    public int Claim(RewardCategory category)
    {
        if (!CanClaim(category)) return -1;
        int open = Pools[(int)category] & ~unlocks[(int)category];
        int choose = new Random(unchecked(claimed + victories.Min().GetHashCode())).Next(System.Numerics.BitOperations.PopCount((uint)open));
        for (int i = 0; i < choose; i++) open &= open - 1;
        int index = System.Numerics.BitOperations.TrailingZeroCount((uint)open);
        Grant(category, index);
        claimed++;
        Pending--;
        return index;
    }

    public bool RecordVictory(int index, Run run)
    {
        if (run.State != Phase.Won || !Available(index)) return false;
        bool changed = index == Cleared;
        if (changed)
        {
            Cleared++;
            GrantCities();
        }
        if (claimed + Pending < 6 && run.VictoryTicket is { } id && victories.Add(id))
        {
            Pending++;
            changed = true;
        }
        return changed;
    }

    public bool RecordAchievements(Run run)
    {
        if (run.VictoryTicket is null) return false;
        bool changed = false;
        if (run.HasFullNetwork && run.Ante >= 4) changed |= Grant(RewardCategory.Board, 4);
        if (run.Money >= 1000) changed |= Grant(RewardCategory.Figure, 9);
        if (run.TripleTarget) changed |= Grant(RewardCategory.Figure, 10);
        if (run.HasHotelInCompleteDistrict) changed |= Grant(RewardCategory.Figure, 11);
        if (run.AnySiteUpgrade) changed |= Grant(RewardCategory.Die, 6);
        if (run.Endless && run.Ante >= 10) changed |= Grant(RewardCategory.Die, 7);
        return changed;
    }

    bool Grant(RewardCategory category, int index)
    {
        if (Unlocked(category, index)) return false;
        unlocks[(int)category] |= 1 << index;
        return true;
    }

    void GrantCities()
    {
        if (Cleared >= 1)
        {
            Grant(RewardCategory.Board, 2);
            Grant(RewardCategory.Figure, 4);
            Grant(RewardCategory.Die, 3);
        }
        if (Cleared >= 2)
        {
            Grant(RewardCategory.Board, 3);
            Grant(RewardCategory.Figure, 5);
            Grant(RewardCategory.Figure, 6);
            Grant(RewardCategory.Die, 4);
        }
        if (Cleared >= 3)
        {
            Grant(RewardCategory.Figure, 7);
            Grant(RewardCategory.Figure, 8);
            Grant(RewardCategory.Die, 5);
        }
    }

    public void Save(Stream destination) => JsonSerializer.Serialize(destination,
        new Profile(Cleared, unlocks, victories.Order().ToArray(), claimed, Pending));

    public static CityProgress Load(Stream source)
    {
        using var document = JsonDocument.Parse(source);
        if (document.RootElement.ValueKind == JsonValueKind.Number)
        {
            if (!document.RootElement.TryGetInt32(out int cleared) || cleared < 0 || cleared > Cities.Count)
                throw new InvalidDataException("Ungueltiges Profil.");
            var legacy = new CityProgress { Cleared = cleared };
            legacy.GrantCities();
            return legacy;
        }

        var profile = document.RootElement.Deserialize<Profile>();
        if (profile is null || profile.Cleared < 0 || profile.Cleared > Cities.Count
            || profile.Unlocks?.Length != Pools.Length || profile.Victories is null
            || profile.Claimed is < 0 or > 6 || profile.Pending < 0 || profile.Pending > 6 - profile.Claimed
            || profile.Victories.Length < profile.Claimed + profile.Pending
            || profile.Unlocks[0] is < 1 or > 31 || profile.Unlocks[1] is < 1 or > 4095
            || profile.Unlocks[2] is < 1 or > 255 || profile.Unlocks.Any(mask => (mask & 1) == 0))
            throw new InvalidDataException("Ungueltiges Profil.");

        var progress = new CityProgress { Cleared = profile.Cleared, claimed = profile.Claimed, Pending = profile.Pending };
        profile.Unlocks.CopyTo(progress.unlocks, 0);
        progress.victories.UnionWith(profile.Victories);
        return progress;
    }
}
