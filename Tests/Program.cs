using Stonko;

var rules = Rules.Load();
if (args.Contains("--balance")) { BalanceExamples.Print(rules); CatalogBalance.Run(rules); return; }
ContentParity.Verify(rules);
BoardCases.Verify(rules);
ShopCases.Verify(rules);
ReceiptCases.Verify(rules);
LoadoutCases.Verify(rules);
DiceVariantCases.Verify(rules);
ProgressCases.Verify(rules);
ArticleCases.Verify(rules);
CatalogRentCases.Verify(rules);
SpecialCases.Verify(rules);
Console.WriteLine($"Prueffaelle fuer Kombinationen im Startshop: {EffectCombinations.Verify(rules)}");
void Check(bool ok, string label)
{
    if (!ok) throw new Exception(label);
}
var fixedRules = rules with { Faces = [1], Capital = 5000 };
var r = new Run(fixedRules, 1);
r.Roll();
Check(r.Build() && r.Rent(1) == 16 && r.Money == 4973, "purchase");
Check(r.Build() && r.Build() && !r.Build() && r.Rent(1) == 64, "hotel");
r.Roll();
Check(r.Build() && r.Rent(1) == 70, "district");
while (r.State == Phase.Play) r.Roll();
Check(r.Build() == false && r.Profit == 100, "shop");
for (int i = 0; i < 5; i++) Check(r.Buy(i) && !r.Buy(i), "license");
Check(!r.Buy(5) && r.Drop(4) && r.Buy(5), "swap");
Check(r.Buy(6) && r.Buy(7) && r.Buy(8), "inventory");
r.Leave();
Check(r.Use(0) && !r.Use(0), "pending");
r.Roll();
Check(r.Position == 2 && r.LastRoll == 1 && r.Profit == 12 + r.Rent(1) / 4 + r.Rent(2), "pass");
Check(r.Use(0) && r.Use(0) && !r.Use(0), "consume");
while (r.State == Phase.Play) r.Roll();
Check(r.Buy(6) && r.Buy(7) && r.Buy(8), "restock");
r.Leave();
Check(r.Profit == 0, "boss reset");
var poor = new Run(rules with { Capital = 0, Faces = [1] }, 1);
poor.Roll();
Check(!poor.Build() && poor.Money == 5, "no debt");

(int shops, int laps, Phase result, int money) Sim(Rules scenario, int seed, bool invest)
{
    var run = new Run(scenario, seed);
    int shops = 0, laps = 0;
    for (int i = 0; i < 500; i++)
    {
        if (run.State == Phase.Shop)
        {
            shops++;
            if (invest)
            {
                foreach (int index in new[] { 1, 0, 4, 3, 2, 8 }) run.Buy(index);
            }
            run.Leave();
        }
        else if (run.State == Phase.Play)
        {
            if (invest)
            {
                if (run.Round == 3) while (run.Use(0)) { }
                run.Build(2);
            }
            run.Roll();
            if (run.Position == 0) laps++;
        }
        else return (shops, laps, run.State, run.Money);
    }
    throw new Exception("stalled");
}
Check(Sim(rules, 42, false) == (2, 3, Phase.Lost, 480), "capital cannot win");
Console.WriteLine();
Console.WriteLine("| Stadt | Siege | Niederlagen nach Ante 1–7 |");
Console.WriteLine("| --- | ---: | --- |");
int? previousWins = null;
foreach (var difficulty in CityProgress.Cities)
{
    var scenario = difficulty.Apply(rules);
    int wins = 0;
    var lostByAnte = new int[scenario.Targets.Length];
    for (int i = 0; i < 1000; i++)
    {
        var outcome = Sim(scenario, i, true);
        Check(outcome == Sim(scenario, i, true), $"determinism in {difficulty.Name}");
        if (outcome.result == Phase.Won)
        {
            Check(outcome.shops == 14 && outcome.laps == 21, "cadence");
            wins++;
        }
        else
        {
            Check(outcome.result == Phase.Lost && outcome.laps % 3 == 0,
                "simulation ends at a boss boundary");
            lostByAnte[outcome.laps / 3 - 1]++;
        }
    }
    Console.WriteLine($"| {difficulty.Name} | {wins}/1000 | {string.Join(", ", lostByAnte)} |");
    if (previousWins is null) Check(wins > 0, "starting city is reachable");
    else Check(wins <= previousWins, "raising targets cannot increase wins for a fixed strategy");
    previousWins = wins;
}
var infra = new Run(fixedRules, 10);
for (int i = 0; i < 5; i++) infra.Roll();
Check(infra.Build(2) && !infra.Build(1), "permanent infrastructure");
infra.Roll();
Check(infra.LastIncome == 7, "airport");
var full = new Run(fixedRules, 5);
while (full.State == Phase.Play) full.Roll();
foreach (int i in new[] { 6, 7, 8 }) Check(full.Buy(i), "fill bag");
full.Leave();
while (full.State == Phase.Play) full.Roll();
Check(!full.Buy(6) && full.Bag.Count == 3, "bag limit");

var endless = new Run(fixedRules with { Targets = [100] }, 1);
void PlayLap(Run run)
{
    for (int i = 0; i < fixedRules.Map.Length; i++) run.Roll();
    Check(run.Position == 0, "lap boundary");
}

Check(!endless.StartEndless(), "endless locked until victory");
PlayLap(endless);
endless.Leave();
PlayLap(endless);
endless.Leave();
PlayLap(endless);
Check(endless.State == Phase.Won && endless.Ante == 1 && endless.Profit == 100, "regular win");
int carried = endless.Money;
Check(endless.StartEndless() && !endless.StartEndless(), "one-time endless transition");
Check(endless.State == Phase.Play && endless.Endless && endless.Ante == 2 && endless.Round == 1
    && endless.Money == carried && endless.Profit == 0 && endless.Target == 125, "endless carryover");
PlayLap(endless);
endless.Leave();
PlayLap(endless);
endless.Leave();
PlayLap(endless);
Check(endless.State == Phase.Lost && !endless.StartEndless(), "endless checks boss profit");

var original = new Run(rules with { Capital = 1000 }, 42);
while (original.State == Phase.Play)
{
    original.Build();
    original.Roll();
}
Check(original.Buy(1) && original.Buy(6), "save inventory setup");
using var stream = new MemoryStream();
original.Save(stream);
stream.Position = 0;
var restored = Run.Load(rules with { Capital = 1000 }, stream, out int restoredSeed);
Check(restoredSeed == 42 && restored.State == Phase.Shop && !restored.Available(6)
    && restored.Money == original.Money, "restore shop and seed");
original.Leave();
restored.Leave();
Check(original.Use(0) && restored.Use(0), "restore inventory");
for (int i = 0; i < rules.Map.Length && original.State == Phase.Play; i++)
{
    original.Roll();
    restored.Roll();
    Check(restored.State == original.State && restored.Position == original.Position
        && restored.LastRoll == original.LastRoll && restored.Profit == original.Profit
        && restored.Money == original.Money, "deterministic save continuation");
}

var scoped = new Item("Test", 0, Effect.Flat, 0)
{
    Modifiers =
    [
        new(Effect.Flat, 8, District: 1, MinimumLevel: 2, Round: 2),
        new(Effect.RentMultiplier, 150, District: 1, Round: 2),
        new(Effect.RentMultiplier, 125, District: 1, Round: 2)
    ]
};
var scopedRules = fixedRules with { Stock = [scoped] };
var combined = new Run(scopedRules, 5);
combined.Roll();
Check(combined.Build() && combined.Build() && combined.Rent(1) == 32, "effect purchase baseline");
PlayLapFromCurrentPosition();
Check(combined.Buy(0) && combined.Rent(1) == 32, "conditional effect inactive outside round");
combined.Leave();
Check(combined.Rent(1) == 75, "conditional flat bonus combines with both multipliers");
using var combinedSave = new MemoryStream();
combined.Save(combinedSave);
combinedSave.Position = 0;
var combinedRestore = Run.Load(scopedRules, combinedSave, out _);
Check(combinedRestore.Rent(1) == 75, "restore conditional effects");
PlayLapFromCurrentPosition();
Check(combined.Drop(0) && combined.Rent(1) == 32, "remove all effects when dropping source");

// (16 + 3) × 1.10 × 1.50 × 1.25 = 39.1875 before the payment share.
var fractional = scoped with
{
    Modifiers =
    [
        new(Effect.Flat, 3), new(Effect.Boost, 10),
        new(Effect.RentMultiplier, 150), new(Effect.RentMultiplier, 125),
        new(Effect.Transit, 120)
    ]
};
var settlementRules = fixedRules with
{
    Stock = [fractional, new("Testfahrt", 0, Effect.Fixed, 2)]
};
var settlement = new Run(settlementRules, 5);
settlement.Roll();
Check(settlement.Build(), "settlement setup");
while (settlement.State == Phase.Play) settlement.Roll();
Check(settlement.Buy(0) && settlement.Buy(1), "settlement shop");
settlement.Leave();
Check(settlement.Rent(1) == 39, "rent rounds only after all factors");
Check(settlement.Use(0), "transit setup");
settlement.Roll();
Check(settlement.Profit == 57, "120% transit rounds once after all factors");

var lease = new Run(fixedRules with { Stock = [rules.Stock.Single(item => item.Name == "Pacht")] }, 5);
lease.Roll();
Check(lease.Build() && lease.Build() && lease.Build(), "lease hotel setup");
lease.Roll();
Check(lease.Build(), "lease second property setup");
while (lease.State == Phase.Play) lease.Roll();
Check(lease.Buy(0), "buy lease");
lease.Leave();
while (lease.State == Phase.Play) lease.Roll();
Check(lease.Profit == 100 + 70 + 17 + 4 + 1, "lease settles 6% of each property's rent");

void PlayLapFromCurrentPosition()
{
    for (int i = 0; i < scopedRules.Map.Length && combined.State == Phase.Play; i++)
        combined.Roll();
    Check(combined.State == Phase.Shop, "bounded equip round");
}

var progress = new CityProgress();
Check(progress.Available(0) && !progress.Available(1), "start city only");
var cityRules = fixedRules with { Targets = [80] };
var cityRun = new Run(CityProgress.Cities[0].Apply(cityRules), 1);
Check(!progress.RecordVictory(0, cityRun), "equip is not a city victory");
PlayLap(cityRun);
cityRun.Leave();
PlayLap(cityRun);
cityRun.Leave();
PlayLap(cityRun);
Check(!progress.RecordVictory(1, cityRun) && progress.RecordVictory(0, cityRun)
    && !progress.RecordVictory(0, cityRun) && progress.Available(1) && !progress.Available(2),
    "sequential city progression");
using var profile = new MemoryStream();
progress.Save(profile);
profile.Position = 0;
Check(CityProgress.Load(profile).Available(1), "restore city progression");
Check(CityProgress.Cities[1].Apply(cityRules).Targets[0] == 92 && cityRules.Targets[0] == 80,
    "city scales boss target without mutating defaults");
