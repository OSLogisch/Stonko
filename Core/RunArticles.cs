namespace Stonko;

public sealed partial class Run
{
    public bool ArticleNeedsTarget(int slot) => (uint)slot < bag.Count && bag[slot].Code is
        "C06" or "C10" or "C11" or "C12" or "C13" or "C14" or "C15" or "C16" or "C17" or "C18" or "C20" or "C21" or "C36"
        or "C27" or "C31" or "C34" or "C37" or "C38";
    public string? ArticleTargetKind(int slot) => (uint)slot < bag.Count ? bag[slot].Code switch
    {
        "C06" or "C34" => "Wuerfelzahl",
        "C17" => "Anlagentyp",
        "C20" => "Kategorie: 1 Lizenz / 2 Artikel",
        "C21" => "Lizenz",
        "C36" => "Artikel zum Tauschen",
        "C18" => "Neues Zielfeld",
        "C37" => "Neues Zielfeld",
        _ => null
    } : null;

    bool DiceArticleReady(BoardState board) => fixedRoll == 0 && extra == 0 && !board.WheelArticle;

    bool ReserveReverse(BoardState board)
    {
        if (!DiceArticleReady(board) || Position == 0) return false;
        int preview = board.PendingFace;
        if (preview == 0) return false;
        int end = Position - Direction * preview;
        if (end <= 0 || end >= levels.Length) return false;
        board.MoveArticle = 4;
        board.WheelArticle = true;
        return true;
    }

    bool SiteExchange(int tile, int type)
    {
        int old = SiteType(tile);
        if (old == 0 || (uint)(type - 1) >= rules.Sites.Length || type == old || !AtInvestment
            || !Pay(Math.Max(0, rules.Sites[type - 1].Cost - rules.Sites[old - 1].Cost))) return false;
        modifiers.Remove(rules.Sites[old - 1]);
        levels[tile] = type;
        modifiers.Add(rules.Sites[type - 1]);
        boardState!.UpgradedSites &= ~(1 << tile);
        if (type == 2) boardState.FirstHarbor = true;
        return true;
    }

    bool InvestAt(int tile, bool adjacent)
    {
        if (!AtInvestment || tile <= 0 || tile >= levels.Length || DistrictAt(tile) <= 0 || levels[tile] > 0
            || (adjacent && Math.Abs(tile - Position) != 1)) return false;
        int price = rules.Districts[DistrictAt(tile) - 1].Cost;
        if (!Pay(price)) return false;
        AcquireStreet(tile, price);
        return true;
    }

    bool UpgradeAt(int tile)
    {
        if (!AtInvestment || !OwnsStreet(tile) || levels[tile] >= rules.Levels.Length) return false;
        int price = Price(tile);
        if (!Pay(price)) return false;
        AcquireStreet(tile, price);
        return true;
    }

    bool DowngradeStreet(int tile)
    {
        if (!AtInvestment || !OwnsStreet(tile) || levels[tile] <= 1) return false;
        var board = boardState!;
        int paid = board.PaidStages[tile * 3 + --levels[tile]];
        Refund(paid * 60 / 100);
        return true;
    }

    bool RemoveFace(int face)
    {
        if (boardState is not { PendingFace: 0 } board || fixedRoll != 0 || !CurrentFaces.Contains(face)
            || CurrentFaces.All(value => value == face)) return false;
        board.FacesOverride = CurrentFaces.Where(value => value != face).ToArray();
        return true;
    }

    bool AtInvestment => !AwaitingDecision && State == Phase.Play && Position > 0 && boardState?.PendingFace == 0;
    bool AtRoundStart => !AwaitingDecision && State == Phase.Play && boardState is { Throws: 0, PendingFace: 0 };

    void Refund(long amount) => Money = (int)Math.Min(int.MaxValue, Money + amount);

    int ExtraSiteBonus(Effect effect)
    {
        if (boardState is not { ExpressSite: > 0 } board) return 0;
        int site = SiteType(board.ExpressSite);
        if (site == 0 || rules.Sites[site - 1].Effect != effect) return 0;
        return rules.Sites[site - 1].Value;
    }

    bool PayFee(int fee)
    {
        var board = boardState!;
        int savings = !board.PaidFee && Has("L31") ? fee / 2 : 0;
        int payable = fee - savings;
        if (board.Insured) payable = Math.Max(0, payable - 60);
        if (board.DeferFee)
        {
            if (Money - board.FeeDebt < payable) return false;
            board.FeeDebt += payable;
            board.DeferFee = false;
        }
        else if (!Pay(payable)) return false;
        board.Insured = false;
        board.PaidFee = true;
        Earn(savings);
        return true;
    }

    bool UseAdvancedArticle(string code, int target, int parameter)
    {
        var board = boardState!;
        switch (code)
        {
            case "C04": return ReserveReverse(board);
            case "C05" when DiceArticleReady(board):
                if (board.PendingFace == 0) return false;
                int start = Position == 0 && Direction < 0 ? levels.Length : Position;
                int end = Math.Clamp(start + Direction * board.PendingFace, 0, levels.Length);
                bool found = false;
                for (int tile = start + Direction; tile != end + Direction; tile += Direction)
                    if (OwnsStreet(tile)) { found = true; break; }
                if (!found) return false;
                board.MoveArticle = 5;
                board.WheelArticle = true;
                return true;
            case "C06" when DiceArticleReady(board) && CurrentFaces.Contains(parameter):
                fixedRoll = parameter;
                board.WheelArticle = true;
                return true;
            case "C07" when AtInvestment:
                Move(2, false);
                return true;
            case "C08" when DiceArticleReady(board) && board.PendingFace > 0
                && (Position == 0 && Direction < 0 ? levels.Length : Position) + Direction * (board.PendingFace + 1) is > 0 and < 20:
                board.MoveArticle = 8;
                board.WheelArticle = true;
                return true;
            case "C09" when AtInvestment:
                board.BuildVoucher += 55;
                return true;
            case "C10": return UpgradeAt(target);
            case "C13" when AtRoundStart && target > 0 && target < levels.Length && DistrictAt(target) > 0:
                board.FestivalDistricts[DistrictAt(target) - 1]++;
                return true;
            case "C16" when OwnsSite(target) && board.ExpressSite == 0:
                board.ExpressSite = target;
                return true;
            case "C17": return SiteExchange(target, parameter);
            case "C22" when Money < 50:
                Earn(40);
                return true;
            case "C23" when !board.Insured:
                board.Insured = true;
                return true;
            case "C24" when !board.DeferFee:
                board.DeferFee = true;
                return true;
            case "C26" when Round < 3 && !board.CacheActive:
                board.CacheActive = true;
                return true;
            case "C27": return InvestAt(target, adjacent: true);
            case "C28" when AtRoundStart && board.ContractDistricts == 0:
                board.ContractDistricts = 1;
                return true;
            case "C31": return InvestAt(target, adjacent: false);
            case "C32" when AtInvestment && OwnsStreet(Position) && board.FastBuildTile == 0:
                board.FastBuildTile = Position;
                return true;
            case "C34": return RemoveFace(parameter);
            case "C38": return DowngradeStreet(target);
            case "C39" when !board.NightBus:
                board.NightBus = true;
                return true;
            case "C40" when !board.DoubleBottom:
                board.DoubleBottom = true;
                return true;
            default:
                return false;
        }
    }

    void ArticleArrived(int tile)
    {
        if (boardState is not { ContractDistricts: > 0 } board || DistrictAt(tile) <= 0) return;
        board.ContractDistricts |= 1 << DistrictAt(tile);
        if (System.Numerics.BitOperations.PopCount((uint)board.ContractDistricts) != 4) return;
        board.ContractDistricts = 0;
        Earn(75);
    }

    void BeginArticleRound()
    {
        var board = boardState!;
        board.ContractDistricts = board.ExpressSite = board.FeeDebt = board.MoveArticle = 0;
        board.Insured = board.DeferFee = board.PaidFee = board.Overdraft = board.NightBus = board.DoubleBottom = false;
        Array.Clear(board.FestivalDistricts);
        if (Round != 3) return;
        Earn(board.CacheRent);
        board.CacheRent = 0;
        board.CacheActive = false;
    }
}
