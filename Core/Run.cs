using System.Text.Json;
using System.Text.Json.Serialization;

namespace Stonko;

public enum Phase { Play, Shop, Won, Lost }
public enum Effect { Step, Transit, Flat, Boost, Passive, Building, Move, Fixed, Cash, RentMultiplier, None }
public record Item(string Name, int Cost, Effect Effect, int Value)
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Modifier[]? Modifiers { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Code { get; init; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Rarity { get; init; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Partner { get; init; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? HintText { get; init; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool Consumable { get; init; }

    public bool Single => Consumable || Effect is Effect.Move or Effect.Fixed or Effect.Cash;
    public string Hint => HintText ?? Effect switch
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
public record District(string Name, int Cost, int Rent)
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Description { get; init; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool Commercial { get; init; }
}
public record Rules(int Capital, int Step, int[] Faces, int[] Targets, string[] Levels,
    int[] Map, District[] Districts, Item[] Sites, Item[] Stock)
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int[]? Streets { get; init; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public int Board { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool CatalogShop { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public int Figure { get; init; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public int Die { get; init; }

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
    int DrawIndex(int count)
    {
        randomDraws++;
        return random.Next(count);
    }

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
    public string Next => fixedRoll > 0 ? $"Fix {fixedRoll}" : extra != 0 ? $"{extra:+0;-0}" : "";
    public int Level(int i) => levels[i];
    EffectContext Context(int tile) => new(rules.Map[tile], levels[tile], Round, Endless);
    int Bonus(Effect effect, int tile) => modifiers.Sum(effect, Context(tile)) + ExtraSiteBonus(effect);

    public int Rent(int i) => RentPayment(i, 100);

    int RentPayment(int i, int share, bool landing = false)
    {
        int group = rules.Map[i] - 1, level = levels[i];
        if (group < 0 || level == 0) return 0;
        var context = Context(i);
        long rent = (long)rules.Districts[group].Rent * (1 << (level - 1))
            + Bonus(Effect.Flat, i) + (level - 1) * modifiers.Sum(Effect.Building, context);
        long percent = 100L + modifiers.Sum(Effect.Boost, context) + 10L * (holdings[group] - 1);
        if (boardState is null) return modifiers.RentPayment(context, rent, percent, share);
        Span<int> factors = stackalloc int[32];
        int count = StreetRent(i, landing, ref rent, ref percent, factors);
        count += LicenseRent(i, landing, ref rent, ref percent, factors[count..]);
        if (landing) count += DieRent(i, ref rent, factors[count..]);
        return modifiers.RentPayment(context, rent, percent, share, factors[..count]);
    }

    public int Price(int i)
    {
        int cost = rules.Districts[rules.Map[i] - 1].Cost * (levels[i] + 1);
        return boardState is null ? cost : LicensePrice(i, StreetPrice(i, cost));
    }

    public int SitePrice(int site) => Math.Max(0, rules.Sites[site].Cost
        - (rules.Board == 2 ? 15 : 0)
        - (site == 1 && rules.Figure == 7 && boardState?.FirstHarbor == false ? 40 : 0)
        - (site == 1 && boardState?.HarborDiscount == true ? 30 : 0));
    bool Pay(int price)
    {
        if (Money - (boardState?.FeeDebt ?? 0) < price) return false;
        Money -= price;
        return true;
    }

    public bool Build(int site = 0)
    {
        int id = rules.Map[Position];
        if (State != Phase.Play || id == 0) return false;
        if (id < 0)
        {
            if (levels[Position] != 0 || (uint)site >= rules.Sites.Length || !Pay(SitePrice(site))) return false;
            levels[Position] = site + 1;
            modifiers.Add(rules.Sites[site]);
            if (boardState is { } board)
            {
                if (site == 1)
                {
                    board.HarborDiscount = false;
                    board.FirstHarbor = true;
                }
                board.FirstAnteBuild = true;
            }
        }
        else
        {
            if (levels[Position] >= rules.Levels.Length) return false;
            int price = Price(Position);
            if (!Pay(price)) return false;
            AcquireStreet(Position, price);
        }
        return true;
    }

    void AcquireStreet(int tile, int price)
    {
        if (boardState is { } assets)
        {
            assets.PaidStages[tile * 3 + levels[tile]] = price;
            if (levels[tile] > 0) assets.BuildVoucher = 0;
        }
        if (levels[tile]++ == 0) holdings[rules.Map[tile] - 1]++;
        if (boardState is null) return;
        LicenseBuilt(tile);
        StreetBuilt(tile);
        if (levels[tile] == 1) boardState.FounderUsed = true;
        else boardState.FirstAnteBuild = true;
    }

    public bool Available(int i) => State == Phase.Shop && Offer(i) is { } item &&
        !sold[i] && !licenses.Contains(item);

    public bool Buy(int i)
    {
        if (!Available(i)) return false;
        var item = Offer(i)!;
        var slots = item.Single ? bag : licenses;
        if (slots.Count >= (item.Single ? 3 : 5) || !Pay(OfferPrice(i))) return false;
        slots.Add(item);
        sold[i] = true;
        if (boardState is { } board)
        {
            board.ShopPurchased = true;
            if (!item.Single) board.LicenseCoupon = 0;
            if (item.Single)
            {
                board.ArticleDiscount = false;
                board.BoughtArticle = true;
            }
        }
        if (!item.Single) modifiers.Add(item);
        return true;
    }

    public bool Drop(int i)
    {
        if (State != Phase.Shop || (uint)i >= licenses.Count) return false;
        var item = licenses[i];
        modifiers.Remove(item);
        licenses.RemoveAt(i);
        if (boardState is { } board)
        {
            if (item.Code == "L34") board.WonWithGrowth = 0;
            if (Refined(item)) board.RefinedCodes = board.RefinedCodes.Where(code => item.Code != code).ToArray();
        }
        return true;
    }

    public bool Use(int i, int target = -1, int parameter = 0)
    {
        if (State is not (Phase.Play or Phase.Shop) || (uint)i >= bag.Count || CanChooseDieUpgrade || NeedsDieSetup)
            return false;
        bool shop = State == Phase.Shop;
        var item = bag[i];
        if (item.Code is { } code && boardState is { } board)
        {
            if (shop)
            {
                if (code == "C19") board.LicenseCoupon += 45;
                else if (code == "C21")
                {
                    if (!Refine(parameter - 1, discount: 45)) return false;
                }
                else return false;
            }
            else if (!UseCatalogItem(code, target, parameter)) return false;
            if (!shop && State == Phase.Play) board.Articles++;
            if (Has("L40")) Earn(18);
            if (!shop && code != "C40" && board.DoubleBottom)
            {
                board.DoubleBottom = false;
                return true;
            }
        }
        else
        {
            if (State != Phase.Play) return false;
            if (item.Effect == Effect.Cash) Earn(item.Value);
            else if (fixedRoll + extra > 0) return false;
            else if (item.Effect == Effect.Move) extra = item.Value;
            else fixedRoll = item.Value;
            if (boardState is { } legacyBoard) legacyBoard.Articles++;
        }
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
        if (boardState is { } board) board.BasarActive = !board.ShopPurchased;
        Round++;
        Profit = 0;
        State = Phase.Play;
        StartBoardRound();
    }

    public void Roll()
    {
        if (State != Phase.Play || CanChooseDieUpgrade || NeedsDieSetup) return;
        int before = Money;
        LastRoll = fixedRoll > 0 ? fixedRoll : boardState?.PendingFace is int face and > 0 ? face : DrawFace();
        int distance = Math.Max(1, LastRoll + extra);
        int direction = Direction;
        int skip = -1;
        fixedRoll = extra = 0;
        if (boardState is { } board)
        {
            int origin = Position == 0 && direction < 0 ? levels.Length : Position;
            if (board.MoveArticle == 4 && Position > 0 && Position - direction * distance is > 0 and < 20)
                direction = -direction;
            if (board.MoveArticle == 5)
            {
                int end = Math.Clamp(origin + direction * distance, 0, levels.Length);
                for (int tile = origin + direction; tile != end + direction; tile += direction)
                {
                    if (!OwnsStreet(tile)) continue;
                    distance = Math.Abs(tile - origin);
                    break;
                }
            }
            if (board.MoveArticle == 8)
            {
                skip = origin + direction * distance;
                distance++;
            }
            board.MoveArticle = 0;
            if (board.FigureStop > 0)
            {
                int stop = (board.FigureStop - origin) * direction;
                if (stop >= 1 && stop <= distance)
                {
                    distance = stop;
                    board.FigureActionUsed = true;
                    board.FigureArrival = board.FigureStop;
                }
            }
            distance = Math.Max(1, distance + board.FigureDistance);
            board.FigureDistance = 0;
            board.FigureStop = 0;
            board.PendingFace = 0;
            board.WheelArticle = false;
            DieRolled();
            LicenseRolled();
            board.Faces |= 1 << LastRoll;
            if (LastRoll == 6 && Complete(12)) Earn(35);
        }
        LoadDirectFlight(LastRoll);
        Move(distance, true, direction, skip);
        LastIncome = Money - before;
        if (boardState is { } played)
            played.ExtraLanding = rules.Die == 2 && DieUpgrade == 2 && Position != 0 && LastRoll == 3;
    }

    void Move(int distance, bool rolled, int travel = 0, int skip = -1)
    {
        int direction = travel == 0 ? Direction : travel;
        int before = Money;
        if (boardState is { } board)
        {
            board.RolledMove = rolled;
            board.LastDirection = direction;
            board.BuildVoucher = board.FastBuildTile = 0;
            board.LastLandingTile = board.LastLandingRent = 0;
            board.PassedStreets = board.PassedSites = 0;
        }
        int start = Position == 0 && direction < 0 ? levels.Length : Position;
        int end = Math.Clamp(start + direction * distance, 0, levels.Length);
        for (int tile = start + direction; tile != end + direction; tile += direction)
            Earn(rules.Step + Bonus(Effect.Step, tile % levels.Length));
        int steps = Math.Abs(end - start);
        if (rolled && rules.Figure == 8 && LastRoll >= 5)
            Earn(steps * (CountSites(3) > 0 ? 6 : 3));
        LicenseStepped(steps);

        for (int tile = start + direction; tile != end; tile += direction)
        {
            if (tile == skip) continue;
            int share = Bonus(Effect.Transit, tile);
            if (boardState is not null)
            {
                share = StreetTransit(tile, share);
                share = LicenseTransit(tile, share, rolled);
                share = DieTransit(tile, share);
            }
            Earn(RentPayment(tile, share));
        }

        if (end == 0 || end == levels.Length)
        {
            Position = 0;
            for (int tile = 1; tile < levels.Length; tile++)
                if (rules.Map[tile] > 0 && levels[tile] > 0)
                    Earn(RentPayment(tile, Bonus(Effect.Passive, tile)));
            CloseLicenses();
            CloseBoardRound();
            Finish();
        }
        else
        {
            Position = end;
            if (rules.Figure == 6 && boardState?.FigureArrival == end && SiteType(end) == 1) Earn(30);
            if (boardState is { NightBus: true } && OwnsSite(end))
            {
                StreetTransit(end, 0);
                LicenseTransit(end, 0, rolled);
            }
            LicenseArrived(end);
            ArticleArrived(end);
            if (levels[end] > 0 && rules.Map[end] > 0)
            {
                var finance = boardState;
                if (finance is { Overdraft: true, Landed: 0 } && !Has("L97"))
                    finance.OverdraftPaid = PayFee(30);
                int cashBefore = Money;
                int rent = Has("L97") ? 0 : RentPayment(end, 100, landing: true);
                if (finance is not null) finance.OverdraftPaid = false;
                Earn(rent);
                if (boardState is not null)
                {
                    DieLanded(end, rent);
                    LicenseLanded(end, rent);
                    StreetLanded(end, rent, cashBefore);
                }
            }
        }
        LastIncome = Money - before;
        if (boardState is { } completed)
        {
            completed.Rerolled = false;
            completed.ExpressSite = 0;
            completed.NightBus = false;
            completed.FigureArrival = 0;
        }
    }

    int DrawFace()
    {
        var faces = CurrentFaces;
        return faces[DrawIndex(faces.Count)];
    }

    void Finish()
    {
        if (Round < 3)
        {
            State = Phase.Shop;
            Array.Clear(sold);
            if (boardState is { } board)
            {
                board.Shops++;
                board.ShopPurchased = false;
                board.BoughtArticle = false;
                board.RefinedThisShop = board.FigureOfferUsed = false;
                board.LicenseCoupon = 0;
                OpenShop();
            }
        }
        else if (Profit < Target) State = Phase.Lost;
        else
        {
            if (boardState is { } board)
            {
                if (Profit >= 3L * Target) board.TripleTarget = true;
                if (Has("L34")) board.WonWithGrowth++;
                for (int i = 1; i < levels.Length; i++)
                    if (levels[i] > 0 && StreetId(i) == 40) board.Flat[i] += 10;
            }
            if (!Endless && Ante == rules.Targets.Length) State = Phase.Won;
            else AdvanceAnte();
        }
    }

    void AdvanceAnte()
    {
        if (Ante < int.MaxValue) Ante++;
        Round = 1;
        Profit = 0;
        State = Phase.Play;
        if (boardState is { } board) board.BasarActive = board.FirstAnteBuild = board.QualityUsed = false;
        StartBoardRound();
    }
}
