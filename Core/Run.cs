using System.Text.Json;
using System.Text.Json.Serialization;

namespace Stonko;

public enum Phase { Play, Shop, Won, Lost }
public enum Effect { Step, Transit, Flat, Boost, Passive, Building, Move, Fixed, Cash, RentMultiplier }
public record Item(string Name, int Cost, Effect Effect, int Value)
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Modifier[]? Modifiers { get; init; }

    public bool Single => Effect is Effect.Move or Effect.Fixed or Effect.Cash;
    public string Hint => Effect switch
    {
        Effect.Step => $"+{Value}/Schritt",
        Effect.Transit => $"{Value}% im Vorbeizug",
        Effect.Flat => $"+{Value} Miete",
        Effect.Boost => $"+{Value}% Miete",
        Effect.Passive => $"{Value}% je eigener Strasse am Rundenende",
        Effect.Building => $"+{Value}/Baustufe",
        Effect.Move => $"+{Value} Schritt beim naechsten Zug",
        Effect.Fixed => $"Wurf auf {Value}",
        _ => $"+{Value} sofort"
    };
}
public record District(string Name, int Cost, int Rent);
public record Rules(int Capital, int Step, int[] Faces, int[] Targets, string[] Levels,
    int[] Map, District[] Districts, Item[] Sites, Item[] Stock)
{
    public static Rules Load() => JsonSerializer.Deserialize<Rules>(
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "rules.json")),
        new JsonSerializerOptions { Converters = { new JsonStringEnumConverter() } })!;
}

public sealed partial class Run(Rules rules, int seed)
{
    readonly Random random = new(seed);
    readonly int[] levels = new int[rules.Map.Length];
    readonly int[] holdings = new int[rules.Districts.Length];
    readonly Modifiers modifiers = new();
    readonly List<Item> licenses = new(5), bag = new(3);
    readonly bool[] sold = new bool[rules.Stock.Length];
    int fixedRoll, extra, randomDraws;

    public IReadOnlyList<Item> Licenses => licenses;
    public IReadOnlyList<Item> Bag => bag;
    public Phase State { get; private set; }
    public int Money { get; private set; } = rules.Capital;
    public int Profit { get; private set; }
    public int Position { get; private set; }
    public int Ante { get; private set; } = 1;
    public int Round { get; private set; } = 1;
    public bool Endless { get; private set; }
    public int Target => Ante <= rules.Targets.Length
        ? rules.Targets[Ante - 1]
        : (int)Math.Min(int.MaxValue,
            rules.Targets[^1] + (long)(Ante - rules.Targets.Length) * Math.Max(1, rules.Targets[^1] / 4));

    public bool StartEndless()
    {
        if (State != Phase.Won || Endless) return false;
        Endless = true;
        AdvanceAnte();
        return true;
    }
    public int LastRoll { get; private set; }
    public int LastIncome { get; private set; }
    public string Next => fixedRoll > 0 ? $"Fix {fixedRoll}" : extra > 0 ? $"+{extra}" : "";
    public int Level(int i) => levels[i];
    EffectContext Context(int tile) => new(rules.Map[tile], levels[tile], Round, Endless);
    int Bonus(Effect effect, int tile) => modifiers.Sum(effect, Context(tile));

    public int Rent(int i) => RentPayment(i, 100);

    int RentPayment(int i, int share)
    {
        int group = rules.Map[i] - 1, level = levels[i];
        if (group < 0 || level == 0) return 0;
        var context = Context(i);
        long rent = (long)rules.Districts[group].Rent * (1 << (level - 1))
            + modifiers.Sum(Effect.Flat, context) + (level - 1) * modifiers.Sum(Effect.Building, context);
        long percent = 100L + modifiers.Sum(Effect.Boost, context) + 10L * (holdings[group] - 1);
        return modifiers.RentPayment(context, rent, percent, share);
    }

    public int Price(int i) => rules.Districts[rules.Map[i] - 1].Cost * (levels[i] + 1);
    bool Pay(int price)
    {
        if (Money < price) return false;
        Money -= price;
        return true;
    }

    public bool Build(int site = 0)
    {
        int id = rules.Map[Position];
        if (State != Phase.Play || id == 0) return false;
        if (id < 0)
        {
            if (levels[Position] != 0 || (uint)site >= rules.Sites.Length || !Pay(rules.Sites[site].Cost)) return false;
            levels[Position] = site + 1;
            modifiers.Add(rules.Sites[site]);
        }
        else
        {
            if (levels[Position] >= rules.Levels.Length || !Pay(Price(Position))) return false;
            if (levels[Position]++ == 0)
            {
                holdings[id - 1]++;
            }
        }
        return true;
    }

    public bool Available(int i) => State == Phase.Shop && (uint)i < sold.Length &&
        !sold[i] && !licenses.Contains(rules.Stock[i]);

    public bool Buy(int i)
    {
        if (!Available(i)) return false;
        var item = rules.Stock[i];
        var slots = item.Single ? bag : licenses;
        if (slots.Count >= (item.Single ? 3 : 5) || !Pay(item.Cost)) return false;
        slots.Add(item);
        sold[i] = true;
        if (!item.Single) modifiers.Add(item);
        return true;
    }

    public bool Drop(int i)
    {
        if (State != Phase.Shop || (uint)i >= licenses.Count) return false;
        var item = licenses[i];
        modifiers.Remove(item);
        licenses.RemoveAt(i);
        return true;
    }

    public bool Use(int i)
    {
        if (State != Phase.Play || (uint)i >= bag.Count) return false;
        var item = bag[i];
        if (item.Effect == Effect.Cash) Earn(item.Value);
        else if (fixedRoll + extra > 0) return false;
        else if (item.Effect == Effect.Move) extra = item.Value;
        else fixedRoll = item.Value;
        bag.RemoveAt(i);
        return true;
    }

    void Earn(long amount)
    {
        Money = (int)Math.Min(int.MaxValue, (long)Money + amount);
        Profit = (int)Math.Min(int.MaxValue, (long)Profit + amount);
    }

    public void Leave()
    {
        if (State != Phase.Shop) return;
        Round++;
        Profit = 0;
        State = Phase.Play;
    }

    public void Roll()
    {
        if (State != Phase.Play) return;
        int before = Money;
        LastRoll = fixedRoll > 0 ? fixedRoll : DrawFace();
        int start = Position;
        int end = Math.Min(start + LastRoll + extra, levels.Length);
        fixedRoll = extra = 0;
        for (int tile = start + 1; tile <= end; tile++)
            Earn(rules.Step + Bonus(Effect.Step, tile % levels.Length));

        for (int tile = start + 1; tile < end; tile++)
            Earn(RentPayment(tile, Bonus(Effect.Transit, tile)));

        if (end == levels.Length)
        {
            Position = 0;
            for (int tile = 1; tile < levels.Length; tile++)
                if (rules.Map[tile] > 0 && levels[tile] > 0)
                    Earn(RentPayment(tile, Bonus(Effect.Passive, tile)));
            Finish();
        }
        else
        {
            Position = end;
            Earn(Rent(Position));
        }
        LastIncome = Money - before;
    }

    int DrawFace()
    {
        randomDraws++;
        return rules.Faces[random.Next(rules.Faces.Length)];
    }

    void Finish()
    {
        if (Round < 3)
        {
            State = Phase.Shop;
            Array.Clear(sold);
        }
        else if (Profit < Target) State = Phase.Lost;
        else if (!Endless && Ante == rules.Targets.Length) State = Phase.Won;
        else AdvanceAnte();
    }

    void AdvanceAnte()
    {
        if (Ante < int.MaxValue) Ante++;
        Round = 1;
        Profit = 0;
        State = Phase.Play;
    }
}
