using Stonko;

static class EffectCombinations
{
    public static int Verify(Rules rules)
    {
        var scenario = rules with { Capital = 5000, Faces = [1], Targets = [1] };
        int[] licenses = Indices(false);
        int[] consumables = Indices(true);
        var orders = UseOrders(consumables, 3).ToArray();
        int cases = 0;
        foreach (var selection in LicenseSets(licenses, 0, []))
        foreach (var order in orders)
        {
            var run = new Run(scenario, 42);
            VerifyLap(run, build: true);
            foreach (int index in selection) Require(run.Buy(index), "buy license");
            foreach (int index in order) Require(run.Buy(index), "buy consumable");
            run.Leave();

            // A second movement effect can be rejected while the first is pending.
            // Verify failed use leaves the item available for a subsequent roll.
            int consumed = 0;
            for (int i = 0; i < scenario.Map.Length && run.State == Phase.Play; i++)
            {
                while (run.Bag.Count > 0 && run.Use(0)) consumed++;
                RollForward(run);
            }
            Require(run.State == Phase.Shop && consumed == order.Length, "equip and consumable termination");
            run.Leave();
            VerifyLap(run);
            Require(run.State == Phase.Won && run.StartEndless(), "regular boss and endless entry");

            for (int ante = 2; ante <= 5; ante++)
            {
                Require(run.Ante == ante && run.Round == 1 && run.Endless, "endless ante cadence");
                VerifyLap(run);
                run.Leave();
                VerifyLap(run);
                run.Leave();
                VerifyLap(run);
                Require(run.State == Phase.Play && run.Ante == ante + 1, "endless boss advances");
            }
            cases++;
        }
        return cases;

        int[] Indices(bool single) =>
            Enumerable.Range(0, scenario.Stock.Length).Where(i => scenario.Stock[i].Single == single).ToArray();

        void VerifyLap(Run run, bool build = false)
        {
            for (int i = 0; i < scenario.Map.Length; i++)
            {
                if (build && scenario.Map[run.Position] != 0)
                    Require(run.Build((run.Position / 5 - 1 + scenario.Sites.Length) % scenario.Sites.Length), "build site");
                RollForward(run);
                if (run.Position == 0) return;
            }
            throw new Exception("lap did not finish within one move per tile");
        }
    }

    static void RollForward(Run run)
    {
        int before = run.Position;
        Require(run.State == Phase.Play, "roll starts in active play");
        run.Roll();
        Require(run.LastRoll > 0 && (run.Position == 0 || run.Position > before), "roll advances");
    }

    static IEnumerable<int[]> LicenseSets(int[] indices, int start, int[] selected)
    {
        yield return selected;
        if (selected.Length == 5) yield break;
        for (int i = start; i < indices.Length; i++)
            foreach (var set in LicenseSets(indices, i + 1, [.. selected, indices[i]])) yield return set;
    }

    static IEnumerable<int[]> UseOrders(int[] available, int remaining)
    {
        yield return [];
        if (remaining == 0) yield break;
        foreach (int index in available)
            foreach (var rest in UseOrders(available.Where(candidate => candidate != index).ToArray(), remaining - 1))
                yield return [index, .. rest];
    }

    static void Require(bool condition, string message)
    {
        if (!condition) throw new Exception($"Effect combinations: {message}");
    }
}
