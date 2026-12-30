namespace Stonko;

public sealed partial class Run
{
    bool Has(string code)
    {
        foreach (var license in licenses)
            if (license.Code == code) return true;
        return false;
    }

    int DistrictCount()
    {
        int count = 0;
        foreach (int holding in holdings)
            if (holding > 0) count++;
        return count;
    }

    int OwnedCount()
    {
        int count = 0;
        foreach (int holding in holdings) count += holding;
        return count;
    }

    int Neighbors(int tile) => (OwnsStreet(tile - 1) ? 1 : 0) + (OwnsStreet(tile + 1) ? 1 : 0)
        + (DistrictAt(tile) == 2 && Complete(2) ? 1 : 0);

    int LicenseRent(int tile, bool landing, ref long rent, ref long percent, Span<int> factors,bool trace)
    {
        var board = boardState!;
        int level = levels[tile], district = DistrictAt(tile), count = 0;
        long baseRent=rent,basePercent=percent;
        percent += board.ArticlePercent[tile];
        if (landing)
        {
            if (board.OverdraftPaid) factors[count++] = 250;
            rent += board.MirrorFlats[tile];
            for (int i = 0; i < board.Amplifiers; i++) factors[count++] = 200;
        }
        if(trace) Changes("Artikel",rent-baseRent,percent-basePercent,factors[..count]);
        for (int slot = 0; slot < licenses.Count; slot++)
        {
            long initial=rent, rate=percent;
            int prior=count;
            var license = licenses[slot];
            if (license.Code == "L91" && slot + 1 < licenses.Count)
                rent += DirectFlat(licenses[slot + 1], tile, landing, includeBase: true);
            rent += DirectFlat(license, tile, landing, includeBase: false);
            switch (license.Code)
            {
                case "L05" when Complete(district): factors[count++] = 180; break;
                case "L08" when landing && (board.Landed & (1 << tile)) != 0: factors[count++] = 300; break;
                case "L09" when level == 1: factors[count++] = 240; break;
                case "L10" when level == 3: factors[count++] = 175; break;
                case "L11": percent += 12 * DistrictCount(); break;
                case "L15" when landing && board.RolledMove && LastRoll <= 3: percent += 60; break;
                case "L21": percent += 20 * SiteTypes(); break;
                case "L34": factors[count++] = 100 + 25 * board.WonWithGrowth; break;
                case "L37" when landing && Money < 60: factors[count++] = 200; break;
                case "L41": percent += 25 * (3 - bag.Count); break;
                case "L44":
                    int rarityMask = 0;
                    foreach (var item in licenses) rarityMask |= 1 << RarityIndex(item.Rarity);
                    percent += 20 * System.Numerics.BitOperations.PopCount((uint)rarityMask);
                    break;
                case "L57" when level == 2 && CountStreets(2) == 1: factors[count++] = 300; break;
                case "L62" when landing: percent += 25 * board.Ones; break;
                case "L65" when landing && tile % 2 == 0: factors[count++] = 170; break;
                case "L71": percent += 25 * board.Articles; break;
                case "L94" when level is 1 or 3: percent += 12 * CountStreets(level == 1 ? 3 : 1); break;
            }
            if(trace) Changes(license.Code ?? license.Name,rent-initial,percent-rate,factors[prior..count]);
        }
        return count;
    }

    int ShadowHundredths(int tile)
    {
        int sources = 0;
        for (int i = 0; i < licenses.Count; i++)
        {
            if (licenses[i].Code != "L56") continue;
            sources = i > 0 && licenses[i - 1].Code == "L91" ? 2 : 1;
            break;
        }
        if (sources == 0) return 0;
        int hundredths = 0;
        if (OwnsStreet(tile - 1) && levels[tile - 1] == 3)
            hundredths += 160 * rules.Districts[DistrictAt(tile - 1) - 1].Rent;
        if (OwnsStreet(tile + 1) && levels[tile + 1] == 3)
            hundredths += 160 * rules.Districts[DistrictAt(tile + 1) - 1].Rent;
        return hundredths * sources;
    }

    long DirectFlat(Item license, int tile, bool landing, bool includeBase)
    {
        var board = boardState!;
        int level = levels[tile];
        long flat;
        switch (license.Code)
        {
            case "L01": flat = 2 * OwnedCount(); break;
            case "L02": flat = 16 * (level - 1); break;
            case "L03": flat = 15 * Neighbors(tile); break;
            case "L22":
                flat = (SiteType(tile - 1) == 1 ? 35 : 0) + (SiteType(tile + 1) == 1 ? 35 : 0);
                break;
            case "L36": flat = board.LiquidatorFlat; break;
            case "L42": flat = 20 * (5 - licenses.Count); break;
            case "L51": return (includeBase ? 12 : 0) + (Refined(license) ? 8 : 0);
            case "L54": return level > 1 ? (includeBase ? 14 * (level - 1) : 0) + (Refined(license) ? 8 : 0) : 0;
            case "L60": flat = board.ProgressiveRent[tile]; break;
            case "L72": flat = 10 * bag.Count; break;
            case "L76": flat = board.StartCoin; break;
            case "L77": flat = 8L * (board.PaidArticles / 3); break;
            case "L80": flat = 12L * board.FullContractAntes; break;
            case "L81" when level == 2:
                int hotelDistricts = 0;
                for (int i = 1; i < levels.Length; i++)
                    if (OwnsStreet(i) && levels[i] == 3) hotelDistricts |= 1 << DistrictAt(i);
                flat = 18 * System.Numerics.BitOperations.PopCount((uint)hotelDistricts);
                break;
            case "L85" when landing: flat = board.TransitBonus; break;
            case "L87" when (board.RegisteredStreets & (1 << tile)) != 0: flat = 12; break;
            default: return 0;
        }
        return flat + (flat > 0 && Refined(license) ? 8 : 0);
    }

    int LicensePrice(int tile, int price)
    {
        var board = boardState!;
        if (levels[tile] == 0 && rules.Figure == 1 && !board.FounderUsed) return 0;
        if (levels[tile] == 0 && !board.BoughtStreet && Has("L32")) price -= 24;
        if (levels[tile] > 0 && !board.Built && Has("L06")) price -= 30;
        if (levels[tile] > 0) price -= board.BuildVoucher;
        if (levels[tile] > 0 && board.FastBuildTile == tile) price = price * 75 / 100;
        if (levels[tile] > 0 && rules.Figure == 2 && !board.FirstAnteBuild) price /= 2;
        return Math.Max(0, price);
    }

    void LicenseBuilt(int tile)
    {
        var board = boardState!;
        if (levels[tile] == 1)
        {
            board.BoughtStreet = true;
            return;
        }
        if (!board.Built && Has("L07")) Earn(45,"L07");
        if (levels[tile] != 2) return;
        int mask = 1 << tile;
        if (rules.Figure == 12 && (board.RenovatedTiles & mask) == 0)
        {
            board.RenovatedTiles |= mask;
            Earn(25,"Figur");
        }
        if (board.BuiltHouse) return;
        board.BuiltHouse = true;
        if (Has("L59")) EarnRent(RentPayment(tile, 50));
    }

    void LicenseRolled()
    {
        var board = boardState!;
        board.Throws++;
        if (LastRoll == 1) board.Ones++;
        if (LastRoll == 6 && Has("L61")) Earn(35,"L61");
        if (board.Throws % 2 == 0 && Has("L63")) Earn(18,"L63");
    }

    void LicenseStepped(int distance)
    {
        if (boardState is not { } board) return;
        int before = board.Steps;
        board.Steps += distance;
        if (Has("L68")) Earn(12 * (board.Steps / 5 - before / 5),"L68");
    }

    void LicenseArrived(int tile)
    {
        if (boardState is not { } board || DistrictAt(tile) <= 0) return;
        int district = 1 << DistrictAt(tile);
        if ((board.VisitedDistricts & district) == 0 && Has("L20")) Earn(15,"L20");
        board.VisitedDistricts |= district;
    }

    public bool ToggleOverdraft()
    {
        if (State != Phase.Play || boardState is not { Landed: 0 } board || !Has("L78")) return false;
        board.Overdraft = !board.Overdraft;
        return true;
    }

    void LicenseLanded(int tile, int rent)
    {
        var board = boardState!;
        int district = 1 << DistrictAt(tile);
        if (rules.Figure == 5 && (board.FigureDistricts & district) == 0)
        {
            board.FigureDistricts |= district;
            Earn(10 * DistrictCount(),"Figur");
        }
        if (rent <= 0) return;
        if (board.CacheActive && board.CacheRent == 0 && Round < 3)
            board.CacheRent = (int)(rent * 35L / 100);
        board.Amplifiers = 0;
        board.MirrorFlats[tile] = 0;
    }

    int LicenseTransit(int tile, int share, bool rolled)
    {
        var board = boardState!;
        if (OwnsSite(tile))
        {
            if (Has("L27")) Earn(25,"L27");
            if (rolled && LastRoll >= 4 && Has("L16")) Earn(30,"L16");
        }
        if (!OwnsStreet(tile)) return share;
        if (board.PassedCount++ % 3 == 2 && Has("L13")) Earn(30,"L13");
        if (Has("L23") && (Complete(6) || rules.Districts[DistrictAt(tile) - 1].Commercial))
            Earn(12 * CountSites(2),"Anlage");
        if (Has("L28") && SiteTypes() == 3) share += 50;
        if (rolled && Has("L66") && tile % 2 == 1 && LastRoll % 2 == 0) share += 55;
        if (Has("L88") && levels[tile] == 2) share += 25;
        if (Has("L97")) share += 100;
        return share + board.ArticleTransit[tile];
    }

    void CloseLicenses()
    {
        if (boardState is not { } board) return;
        foreach (var license in licenses)
        {
            switch (license.Code)
            {
                case "L26": Echo(board.DirectSiteHundredths, 50, 100); break;
                case "L29": Earn(Math.Min(60, Money / 10),"L29"); break;
                case "L47": Echo(board.LastRent, 80); break;
                case "L84" when board.Landed == 0: Earn(65,"L84"); break;
            }
        }
    }

    void StartLicenses()
    {
        if (boardState is not { } board) return;
        board.StartCoin = Has("L76") ? Money % 10 * 2 : 0;
        if (Has("L25")) Earn(18 * CountSites(),"L25");
        if (Has("L30")) Earn(28,"L30");
    }

    bool UseCatalogItem(string code, int target, int parameter)
    {
        var board = boardState!;
        switch (code)
        {
            case "C01" when fixedRoll == 0 && extra == 0 && !board.WheelArticle:
                if (board.PendingFace == 0) DrawFace();
                board.PendingFace = DrawFace();
                board.Rerolled = board.WheelArticle = true;
                return true;
            case "C02" when fixedRoll == 0 && extra == 0 && !board.WheelArticle:
                extra = 1;
                return true;
            case "C03" when fixedRoll == 0 && extra == 0 && !board.WheelArticle:
                extra = -1;
                return true;
            case "C11" when OwnsStreet(target):
                board.MirrorFlats[target] += 60;
                return true;
            case "C12" when OwnsStreet(target):
                board.ArticlePercent[target] += 80;
                return true;
            case "C14" when OwnsStreet(target):
                board.ArticleTransit[target] += 75;
                return true;
            case "C15" when OwnsStreet(target):
                EarnRent(RentPayment(target, 65));
                return true;
            case "C22" when Money < 50:
                Earn(40,"C22");
                return true;
            case "C25":
                board.Amplifiers++;
                return true;
            case "C29" when fixedRoll == 0 && extra == 0 && !board.WheelArticle:
                fixedRoll = 1;
                return true;
            case "C30":
                Earn(50,"C30");
                return true;
            case "C33" when board.Throws > 0 && fixedRoll == 0 && extra == 0 && !board.WheelArticle:
                fixedRoll = LastRoll;
                return true;
            case "C37":
                return MoveMarks(parameter, target);
            case "C35" when board.LastLandingTile == Position && board.LastLandingRent > 0:
                Echo(board.LastLandingRent, 75);
                return true;
            default:
                return UseAdvancedArticle(code, target, parameter);
        }
    }
}
