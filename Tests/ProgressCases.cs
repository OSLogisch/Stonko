using Stonko;

internal static class ProgressCases
{
    public static void Verify(Rules rules)
    {
        var config = LoadoutCatalog.Standard.Apply(BoardCatalog.Standard.Apply(rules, 0), 0, 0) with
        {
            Faces = [1], Targets = [1, 1, 1, 1, 1, 1, 1], Capital = 5000
        };
        var profile = new CityProgress();
        var run = new Run(config, 1);
        for (int i = 1; i <= 15; i++)
        {
            run.Roll();
            if (i <= 4) Require(run.Build(), "district completion");
            if (i == 1) Require(run.Build() && run.Build(), "hotel construction");
            if (i % 5 == 0) Require(run.Build(i / 5 - 1), "all three infrastructure types");
        }
        while (run.State == Phase.Play) run.Roll();
        Require(run.UpgradeSite(5), "install upgrade");
        Complete(run);
        Require(profile.RecordAchievements(run) && profile.RecordVictory(0, run), "regular city and achievements");
        Require(run.StartEndless(), "Endless transition");
        while (run.Ante < 10)
        {
            if (run.State == Phase.Shop) run.Leave();
            else run.Roll();
        }
        Require(profile.RecordAchievements(run), "Endless milestone");
        Require(profile.Unlocked(RewardCategory.Board, 4), "achievement board");
        foreach (int index in new[] { 9, 10, 11 }) Require(profile.Unlocked(RewardCategory.Figure, index), "achievement figures");
        foreach (int index in new[] { 6, 7 }) Require(profile.Unlocked(RewardCategory.Die, index), "achievement dice");

        RewardCategory[] categories = [RewardCategory.Board, RewardCategory.Figure, RewardCategory.Figure,
            RewardCategory.Figure, RewardCategory.Die, RewardCategory.Die];
        for (int i = 0; i < categories.Length; i++)
        {
            if (i > 0)
            {
                var winner = new Run(config, i + 1);
                Complete(winner);
                Require(profile.RecordVictory(Math.Min(2, i), winner), "next regular victory");
            }
            Require(profile.Pending == 1 && profile.Claim(categories[i]) >= 1, "one award in chosen category");
        }

        Require(profile.Cleared == 3 && profile.Pending == 0, "all regular rewards claimed");
        for (int i = 0; i < 5; i++) Require(profile.Unlocked(RewardCategory.Board, i), "all boards");
        for (int i = 0; i < 12; i++) Require(profile.Unlocked(RewardCategory.Figure, i), "all figures");
        for (int i = 0; i < 8; i++) Require(profile.Unlocked(RewardCategory.Die, i), "all dice");
        Console.WriteLine("Alle 25 Ausstattungen über Sieg, Stadt und Erfolgsprämie freigeschaltet.");
    }

    static void Complete(Run run)
    {
        while (run.State is Phase.Play or Phase.Shop)
        {
            if (run.CanChooseDieUpgrade) run.UpgradeDie(2);
            if (run.State == Phase.Shop) run.Leave();
            else run.Roll();
        }
        Require(run.State == Phase.Won, "regular win");
    }

    static void Require(bool condition, string rule)
    {
        if (!condition) throw new Exception(rule);
    }
}
