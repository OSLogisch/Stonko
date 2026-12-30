namespace Stonko;

public sealed partial class Run
{
    public bool MarkLicense(int slot, int tile)
    {
        if (!AtRoundStart || (uint)slot >= licenses.Count || tile <= 0 || tile >= levels.Length
            || DistrictAt(tile) <= 0) return false;
        var board = boardState!;
        switch (licenses[slot].Code)
        {
            case "L12": board.SpecialistDistrict = DistrictAt(tile); break;
            case "L19" when OwnsStreet(tile): board.PrecisionTile = tile; break;
            case "L35" when OwnsStreet(tile): board.RiskTile = tile; break;
            case "L48": board.TwinDistrict = DistrictAt(tile); break;
            case "L67" when OwnsStreet(tile): board.ExitTile = tile; break;
            default: return false;
        }
        return true;
    }

    bool MoveMarks(int from, int to)
    {
        if (!OwnsStreet(from) || !OwnsStreet(to) || from == to) return false;
        var board = boardState!;
        if (board.PrecisionTile != from && board.RiskTile != from && board.ExitTile != from
            && (board.CourierTiles & (1 << from)) == 0) return false;
        if (board.PrecisionTile == from) board.PrecisionTile = to;
        if (board.RiskTile == from) board.RiskTile = to;
        if (board.ExitTile == from) board.ExitTile = to;
        if ((board.CourierTiles & (1 << from)) != 0)
            board.CourierTiles = board.CourierTiles & ~(1 << from) | 1 << to;
        return true;
    }

    public bool AdjustShortcut(int delta)
    {
        if (!Has("L14") || delta is not (-1 or 1) || State != Phase.Play
            || boardState is not { ShortcutUsed: false, PendingFace: 3 or 4 } board) return false;
        board.ShortcutUsed = true;
        board.Shortcut = delta;
        return true;
    }

    public bool UseTransfer()
    {
        if (!Has("L64") || fixedRoll != 0 || State != Phase.Play
            || boardState is not { TransferReady: true } board) return false;
        fixedRoll = 2;
        board.TransferReady = false;
        return true;
    }

    int LinkedStreets(int tile)
    {
        int left = Count(-1, false), right = Count(1, false);
        if (left + right >= 4 || !Has("L55")) return Math.Min(4, left + right);
        return Math.Min(4, Math.Max(left + Count(1, true), right + Count(-1, true)));

        int Count(int direction, bool bridge)
        {
            int count = 0;
            for (int i = tile + direction; i > 0 && i < levels.Length; i += direction)
            {
                if (OwnsStreet(i))
                {
                    if (++count == 4) break;
                }
                else if (bridge && DistrictAt(i) > 0 && OwnsStreet(i + direction)) bridge = false;
                else break;
            }
            return count;
        }
    }

    int AdvancedRent(int tile, bool landing, ref long rent, ref long percent, Span<int> factors,bool trace)
    {
        var board = boardState!;
        int count = 0;
        int level = levels[tile], district = DistrictAt(tile);
        long baseRent=rent,basePercent=percent;
        percent += board.NightShopPercent + board.ReinvestThis + board.ReinvestLast + board.TripPercent;
        if(trace) Changes("Effekte",rent-baseRent,percent-basePercent,factors[..count]);
        foreach (var license in licenses)
        {
            long initial=rent, rate=percent;
            int prior=count;
            switch (license.Code)
            {
                case "L04":
                    int links = LinkedStreets(tile);
                    for (int i = 0; i < links; i++) factors[count++] = 130;
                    break;
                case "L12" when board.SpecialistDistrict == district: percent += 100; break;
                case "L17" when landing && board.SameCharge: factors[count++] = 150; break;
                case "L18" when landing && board.Alternations > 0: factors[count++] = 100 + board.Alternations * 40; break;
                case "L19" when landing && board.PrecisionTile == tile && !board.PrecisionUsed: factors[count++] = 300; break;
                case "L24" when landing && board.RolledMove && LastRoll >= 5 && !board.AirFreightUsed && CountSites(3) > 0:
                    factors[count++] = 250;
                    break;
                case "L35" when board.RiskTile > 0: factors[count++] = board.RiskTile == tile ? 300 : 75; break;
                case "L38" when landing && Round == 3 && !board.RewardUsed && Profit * 2L >= Target:
                    factors[count++] = 250;
                    break;
                case "L45" when landing && board.Domino: factors[count++] = 200; break;
                case "L58" when level == 1: percent += board.LeasePercent; break;
                case "L69" when landing && board.RolledMove && board.RedWave: factors[count++] = 300; break;
                case "L99" when landing: factors[count++] = 100 + board.Steps * 12; break;
            }
            if(trace) Changes(license.Code ?? license.Name,rent-initial,percent-rate,factors[prior..count]);
        }
        return count;
    }

    void AdvancedBuilt(int price)
    {
        var board = boardState!;
        board.LeasePercent /= 2;
        if (!Has("L33")) return;
        int total = price + board.InvestRemainder;
        board.ReinvestThis += total / 50 * 20;
        board.InvestRemainder = total % 50;
    }

    void AdvancedRolled()
    {
        var board = boardState!;
        if (Has("L17") && board.OldRoll == LastRoll)
        {
            board.SameCharge = true;
            Earn(40,"L17");
        }
        board.Alternations = board.OldRoll > 0 && (board.OldRoll > 3) != (LastRoll > 3)
            ? board.Alternations + 1 : 0;
        if (LastRoll <= 3) board.LowStreak++;
        else board.LowStreak = 0;
        board.RedWave = board.LowStreak == 3;
        if (board.RedWave) board.LowStreak = 0;
        board.OldRoll = LastRoll;
        board.TransferReady = false;
        if (Has("L70") && (board.Faces & (1 << LastRoll)) == 0)
        {
            Earn(10,"L70");
            board.TripPercent = 20;
        }
    }

    void AdvancedLanded(int tile, int rent)
    {
        var board = boardState!;
        int district = DistrictAt(tile), mask = 1 << district;
        bool first = board.Landed == 0;
        bool firstDistrict = (board.OwnDistricts & mask) == 0;
        board.OwnDistricts |= mask;
        if (rent > 0)
        {
            board.HighestRent = Math.Max(board.HighestRent, rent);
            board.SameCharge = false;
            board.TransitBonus = 0;
            if (board.PrecisionTile == tile) board.PrecisionUsed = true;
            if (board.RolledMove && LastRoll >= 5 && CountSites(3) > 0) board.AirFreightUsed = true;
            if (Round == 3 && board.BeforeLandProfit * 2L >= Target) board.RewardUsed = true;
            board.Domino = Has("L45") && board.TransitPaid;
        }
        foreach (var license in licenses)
        {
            switch (license.Code)
            {
                case "L48" when rent > 0 && board.TwinDistrict == district && !board.TwinUsed:
                    board.TwinUsed = true;
                    Echo(rent, 100);
                    break;
                case "L60": board.ProgressiveRent[tile] += 12; break;
                case "L82" when firstDistrict && holdings[district - 1] == 2:
                    for (int i = 1; i < levels.Length; i++)
                        if (i != tile && OwnsStreet(i) && DistrictAt(i) == district) EarnRent(RentPayment(i, 60));
                    break;
                case "L83" when Round == 3 && levels[tile] == 3 && !board.ArchiveUsed:
                    board.ArchiveUsed = true;
                    Echo(board.ArchiveRent, 40);
                    break;
                case "L87": board.RegisteredStreets |= 1 << tile; break;
                case "L89" when first && rent > 0 && licenses.Count <= 3: Echo(rent, 125); break;
                case "L98" when first:
                    for (int i = 1; i < levels.Length; i++)
                        if (i != tile && OwnsStreet(i) && DistrictAt(i) == district) EarnRent(RentPayment(i, 80));
                    break;
            }
        }
    }

    void EarnRent(int rent)
    {
        Earn(rent,"Miete",rentTile);
        if (rent is < 100 or > 999 || boardState is not { BookingError: false } board || !Has("L95")) return;
        board.BookingError = true;
        Span<int> digits = [rent / 100, rent / 10 % 10, rent % 10];
        digits.Sort();
        Earn(digits[2] * 100 + digits[1] * 10 + digits[0] - rent,"L95");
    }

    void RecordTransit(int tile, int share, int rent)
    {
        if (boardState is not { } board || rent <= 0) return;
        board.TransitPaid = true;
        if (!board.FirstTransit && Has("L85"))
        {
            board.FirstTransit = true;
            board.TransitBonus = rent;
        }
        CountDirectRent(tile, share, transit: true);
    }

    void CountDirectRent(int tile, int share, bool transit = false, bool landing = false)
    {
        if (share <= 0 || !OwnsStreet(tile) || !Has("L26")) return;
        int station = CountSites(1) * 8 + ExtraSiteBonus(Effect.Flat);
        var board = boardState!;
        int siteShare = transit ? Math.Min(share, CountSites(2) * 12 + ExtraSiteBonus(Effect.Transit) + board.SiteTransitShare) : 0;
        if (landing) siteShare += board.FlightCharges * 25;
        long basis = (long)rules.Districts[DistrictAt(tile) - 1].Rent * (1 << (levels[tile] - 1));
        board.DirectSiteHundredths += station * (long)share + basis * siteShare;
    }

    void CloseAdvancedLicenses()
    {
        if (boardState is not { } board) return;
        if (!board.Built && Has("L58")) board.LeasePercent += 20;
        if (Round < 3) board.ArchiveRent = board.HighestRent;
        if (Has("L90"))
        {
            Earn(bag.Count * 15,"L90");
            board.NightShopNext = 10 * bag.Count;
        }
    }

    void StartAdvancedLicenses()
    {
        var board = boardState!;
        board.HighestRent = board.OldRoll = board.Alternations = board.LowStreak = board.OwnDistricts =
            board.TransitBonus = board.TripPercent = 0;
        board.DirectSiteHundredths = 0;
        board.SameCharge = board.PrecisionUsed = board.AirFreightUsed = board.RewardUsed = board.Domino =
            board.RedWave = board.FirstTransit = board.ArchiveUsed = board.TwinUsed = board.BookingError =
            board.ShortcutUsed = board.TransferReady = board.PfandUsed = false;
        board.ReinvestLast = board.ReinvestThis;
        board.ReinvestThis = board.InvestRemainder = 0;
        board.NightShopPercent = board.NightShopNext;
        board.NightShopNext = 0;
        board.LiquidatorFlat = board.LiquidatorNext ? 25 : 0;
        board.LiquidatorNext = false;
    }

    void LicenseDropped(Item item, int price)
    {
        var board = boardState!;
        if (!board.LiquidatorUsed && price > 0 && item.Code != "L36" && Has("L36"))
        {
            board.LiquidatorUsed = board.LiquidatorNext = true;
            Post(price / 2,"Verkauf");
        }
        switch (item.Code)
        {
            case "L12": board.SpecialistDistrict = 0; break;
            case "L19": board.PrecisionTile = 0; break;
            case "L33": board.ReinvestThis = board.ReinvestLast = board.InvestRemainder = 0; break;
            case "L34": board.WonWithGrowth = 0; break;
            case "L35": board.RiskTile = 0; break;
            case "L58": board.LeasePercent = 0; break;
            case "L60": Array.Clear(board.ProgressiveRent); break;
            case "L67": board.ExitTile = 0; break;
            case "L77": board.PaidArticles = 0; break;
            case "L80": board.FullContractAntes = 0; board.ContractFrom = 0; break;
            case "L87": board.RegisteredStreets = 0; break;
            case "L48": board.TwinDistrict = 0; break;
        }
    }

    void LeaveAdvancedShop()
    {
        var board = boardState!;
        if (Has("L74") && Money < 40 && bag.Count < 3)
        {
            var shortTrip = Array.Find(rules.Stock, item => item.Code == "C29");
            if (shortTrip is not null) bag.Add(shortTrip);
        }
        int left = 0;
        for (int i = 0; i < OfferCount; i++)
            if (!sold[i] && Offer(i) is { Single: true }) left++;
        board.ShopSaleCash = Has("L79") ? Math.Min(32, left * 8) : 0;
    }
}
