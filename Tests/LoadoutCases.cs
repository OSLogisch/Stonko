using Stonko;

internal static class LoadoutCases
{
    public static void Verify(Rules rules)
    {
        var catalog = LoadoutCatalog.Standard;
        Require(catalog.Figures.Length == 12 && catalog.Dice.Length == 8 && catalog.Dice.All(die => die.Faces.Length == 6),
            "loadout catalog");
        var board = BoardCatalog.Standard.Apply(rules, 0) with { Capital = 5000, Targets = [1, 1, 1] };
        Run Start(int figure, int die, int[] faces) =>
            new(catalog.Apply(board, figure - 1, die - 1) with { Faces = faces }, 4);

        var founder = Start(1, 1, [1, 1, 1, 1, 1, 1]);
        founder.Roll();
        Require(founder.Price(1) == 0 && founder.Build() && founder.Money == 5017, "founder first purchase");
        founder.Roll();
        Require(founder.Price(2) == 32, "founder perk expires");

        var architect = Start(2, 1, [1, 1, 1, 1, 1, 1]);
        architect.Roll();
        Require(architect.Build() && architect.Price(1) == 32 && architect.Build() && architect.Price(1) == 96,
            "first building discount");

        var freight = Start(7, 3, [5, 5, 5, 5, 5, 5]);
        freight.Roll();
        Require(freight.SitePrice(1) == 45 && freight.Build(1) && freight.SitePrice(1) == 85, "first harbor discount");

        var pilot = Start(8, 3, [5, 5, 5, 5, 5, 5]);
        pilot.Roll();
        Require(pilot.LastIncome == 40 && pilot.Build(2), "pilot with high face");
        pilot.Roll();
        Require(pilot.LastIncome == 65, "pilot with airport");

        var bookkeeper = Start(10, 1, [1, 1, 1, 1, 1, 1]);
        bookkeeper.Roll();
        Require(bookkeeper.Build() && bookkeeper.Rent(1) == 52, "starting balance rent");

        var skater = Start(11, 5, [2, 2, 2, 2, 2, 2]);
        Require(skater.PreviewDie() && skater.ShiftByFigure(-1) && !skater.ShiftByFigure(1), "once per round path shift");
        skater.Roll();
        Require(skater.Position == 1 && skater.LastRoll == 2, "figure does not alter face");

        var renovator = Start(12, 2, [1, 1, 1, 1, 1, 1]);
        renovator.Roll();
        Require(renovator.Build() && renovator.Rent(1) == 30 && renovator.Build() && renovator.Profit == 30,
            "renovator raises undeveloped rent and pays after building");

        var mold = Start(1, 7, [1, 2, 3, 4, 5, 6]);
        Require(mold.NeedsDieSetup && mold.SetMold(5, 1) && mold.CurrentFaces[5] == 1
            && !mold.SetMold(3, 1), "Formwandler refits a single side");
        var contract = Start(1, 8, [2, 2, 2, 2, 2, 2]);
        Require(contract.AnnounceFace(2), "set Auftrag");
        contract.Roll();
        Require(contract.Profit == 45, "first Auftrag hit");
        contract.Roll();
        Require(contract.Profit == 55, "ordinary Auftrag pays once");

        var standard = Start(1, 1, [1, 1, 1, 1, 1, 1]);
        while (standard.Ante < 3)
        {
            if (standard.State == Phase.Shop) standard.Leave();
            else standard.Roll();
        }
        Require(standard.CanChooseDieUpgrade && standard.UpgradeDie(1) && standard.UseDiePerk(),
            "upgrade A selected after second boss");
        standard.Roll();
        Require(standard.Position == 3 && standard.LastRoll == 3 && !standard.UseDiePerk(), "Tempomat once per round");

        while (standard.State is Phase.Play or Phase.Shop)
        {
            if (standard.State == Phase.Shop) standard.Leave();
            else standard.Roll();
        }
        var profile = new CityProgress();
        Require(profile.RecordVictory(0, standard) && !profile.RecordVictory(0, standard)
            && profile.Pending == 1 && profile.Unlocked(RewardCategory.Board, 2), "single victory ticket and city unlocks");
        Require(profile.Claim(RewardCategory.Figure) is >= 1 and <= 3 && profile.Pending == 0, "category reward pool");
        using var data = new MemoryStream();
        profile.Save(data);
        data.Position = 0;
        var loadedProfile = CityProgress.Load(data);
        Require(!loadedProfile.RecordVictory(0, standard) && loadedProfile.Unlocked(RewardCategory.Board, 2),
            "profile remembers already granted victory reward");
        using var save = new MemoryStream();
        standard.Save(save);
        save.Position = 0;
        var restored = Run.Load(catalog.Apply(board, 0, 0) with { Faces = [1, 1, 1, 1, 1, 1] }, save, out _);
        Require(restored.DieUpgrade == 1 && restored.State == Phase.Won && !loadedProfile.RecordVictory(0, restored),
            "run preserves dice upgrades and victory ticket");
        Console.WriteLine("Figuren, Wuerfel, Freischaltungen und Profilmigration geprueft.");
    }

    static void Require(bool condition, string rule)
    {
        if (!condition) throw new Exception(rule);
    }
}
