using System.Numerics;

namespace Stonko;

public sealed partial class Run
{
    sealed class BoardState
    {
        public BoardState() { }
        public Auction? Lot { get; set; }
        public List<int> Events { get; set; } = [];
        public int Traffic { get; set; }
        public int NextCoupon { get; set; }

        public int[]? TileOrder { get; set; }
        public int SwapFirst { get; set; }
        public int SwapSecond { get; set; }
        public int JunctionDistance { get; set; }
        public int JunctionDirection { get; set; }
        public int JunctionSkip { get; set; }
        public int JunctionIncomeStart { get; set; }
        public bool JunctionUsed { get; set; }
        public bool PendingVerdict { get; set; }
        public int[] PaidLicenses { get; set; } = new int[5];
        public int[] PaidItems { get; set; } = new int[3];
        public int[] ProgressiveRent { get; set; } = new int[20];
        public int SpecialistDistrict { get; set; }
        public int PrecisionTile { get; set; }
        public int RiskTile { get; set; }
        public int TwinDistrict { get; set; }
        public int ExitTile { get; set; }
        public int ReinvestThis { get; set; }
        public int ReinvestLast { get; set; }
        public int InvestRemainder { get; set; }
        public int DirectSites { get; set; }
        public long DirectSiteHundredths { get; set; }
        public int HighestRent { get; set; }
        public int ArchiveRent { get; set; }
        public int NightShopPercent { get; set; }
        public int NightShopNext { get; set; }
        public int LiquidatorFlat { get; set; }
        public int LeasePercent { get; set; }
        public int OldRoll { get; set; }
        public int Alternations { get; set; }
        public int LowStreak { get; set; }
        public int OwnDistricts { get; set; }
        public int TransitBonus { get; set; }
        public int TripPercent { get; set; }
        public int BeforeLandProfit { get; set; }
        public int PaidArticles { get; set; }
        public int FullContractAntes { get; set; }
        public int ContractFrom { get; set; }
        public int RegisteredStreets { get; set; }
        public int Shortcut { get; set; }
        public int ShopSaleCash { get; set; }
        public bool TransitPaid { get; set; }
        public bool SameCharge { get; set; }
        public bool PrecisionUsed { get; set; }
        public bool AirFreightUsed { get; set; }
        public bool RewardUsed { get; set; }
        public bool Domino { get; set; }
        public bool RedWave { get; set; }
        public bool FirstTransit { get; set; }
        public bool ArchiveUsed { get; set; }
        public bool TwinUsed { get; set; }
        public bool BookingError { get; set; }
        public bool ShortcutUsed { get; set; }
        public bool TransferReady { get; set; }
        public bool PfandUsed { get; set; }
        public bool LiquidatorUsed { get; set; }
        public bool LiquidatorNext { get; set; }
        public int[] PaidStages { get; set; } = new int[60];
        public int[] FestivalDistricts { get; set; } = new int[12];
        public int BuildVoucher { get; set; }
        public int FastBuildTile { get; set; }
        public int LicenseCoupon { get; set; }
        public int MoveArticle { get; set; }
        public int ContractDistricts { get; set; }
        public int ExpressSite { get; set; }
        public int LastDirection { get; set; }
        public int CacheRent { get; set; }
        public int FeeDebt { get; set; }
        public bool CacheActive { get; set; }
        public bool NightBus { get; set; }
        public bool DoubleBottom { get; set; }
        public bool PaidFee { get; set; }
        public bool Overdraft { get; set; }
        public bool OverdraftPaid { get; set; }
        public bool QualityUsed { get; set; }
        public bool Insured { get; set; }
        public bool DeferFee { get; set; }
        public int LastBossProfit { get; set; }
        public int LastBossTarget { get; set; }
        public bool BossBlocked { get; set; }
        public bool TripleTarget { get; set; }
        public Guid? VictoryTicket { get; set; }
        public string[] RefinedCodes { get; set; } = [];
        public int CourierTiles { get; set; }
        public int FigureDistance { get; set; }
        public int FigureStop { get; set; }
        public int FigureDistricts { get; set; }
        public int BankFlat { get; set; }
        public int PrototypeAnte { get; set; }
        public int PrototypeSide { get; set; }
        public int PrototypeDelta { get; set; }
        public int EverBuiltTiles { get; set; }
        public int DieDistance { get; set; }
        public int RenovatedTiles { get; set; }
        public bool RolledMove { get; set; }
        public int FigureArrival { get; set; }
        public bool FigureActionUsed { get; set; }
        public bool FigureOfferUsed { get; set; }
        public bool RefinedThisShop { get; set; }
        public bool FreeRefinementUsed { get; set; }
        public bool FounderUsed { get; set; }
        public bool FirstAnteBuild { get; set; }
        public bool FirstHarbor { get; set; }
        public int DieUpgrade { get; set; }
        public int[]? FacesOverride { get; set; }
        public int MoldChanges { get; set; }
        public int MoldSides { get; set; }
        public int ContractFace { get; set; }
        public int PreviousFace { get; set; }
        public int OwnLandings { get; set; }
        public bool DieActionUsed { get; set; }
        public bool ContractHit { get; set; }
        public bool ContractRent { get; set; }
        public bool PanoramaUsed { get; set; }
        public bool EvenLanding { get; set; }
        public bool ExtraLanding { get; set; }
        public int[] Offers { get; set; } = [];
        public bool[] OfferKinds { get; set; } = [];
        public int[] CreativeOptions { get; set; } = [];
        public int[] TradeOptions { get; set; } = [];
        public int TradeSource { get; set; }
        public int TradeTarget { get; set; }
        public int[] ArticlePercent { get; set; } = new int[20];
        public int[] ArticleTransit { get; set; } = new int[20];
        public int Amplifiers { get; set; }
        public int[] MirrorFlats { get; set; } = new int[20];
        public int LastLandingTile { get; set; }
        public int LastLandingRent { get; set; }
        public int WonWithGrowth { get; set; }
        public int Throws { get; set; }
        public int Ones { get; set; }
        public int Steps { get; set; }
        public int PassedCount { get; set; }
        public int VisitedDistricts { get; set; }
        public int StartCoin { get; set; }
        public bool WheelArticle { get; set; }
        public bool BuiltHouse { get; set; }
        public bool BoughtStreet { get; set; }
        public bool BoughtArticle { get; set; }
        public bool Refreshed { get; set; }
        public int UpgradedSites { get; set; }
        public int FlightCharges { get; set; }
        public int SiteTransitShare { get; set; }
        public int UsedHarbors { get; set; }
        public int[] Flat { get; set; } = new int[20];
        public int Landed { get; set; }
        public int Passed { get; set; }
        public int AwardedDistricts { get; set; }
        public int LastRent { get; set; }
        public int LastStreet { get; set; }
        public int Articles { get; set; }
        public int Echoes { get; set; }
        public int Shops { get; set; }
        public int Faces { get; set; }
        public int PassedStreets { get; set; }
        public int PassedSites { get; set; }
        public int PendingFace { get; set; }
        public bool CampusUsed { get; set; }
        public bool Rerolled { get; set; }
        public bool Built { get; set; }
        public bool ShopPurchased { get; set; }
        public bool HarborDiscount { get; set; }
        public bool ArticleDiscount { get; set; }
        public bool BasarActive { get; set; }
    }

    BoardState? boardState = rules.Streets is null ? null : new()
    {
        VictoryTicket = rules.Figure > 0 ? Guid.NewGuid() : null,
        BankFlat = rules.Figure == 10 ? Math.Min(36, rules.Capital / 50 * 6) : 0
    };

    public (int Profit, int Target) LastBossResult => (boardState?.LastBossProfit ?? 0, boardState?.LastBossTarget ?? 0);
    internal Guid? VictoryTicket => boardState?.VictoryTicket;
    internal bool TripleTarget => boardState?.TripleTarget == true || Round == 3 && Profit >= 3L * Target;
    internal bool HasFullNetwork => SiteTypes() == 3;
    internal bool AnySiteUpgrade => boardState?.UpgradedSites > 0;
    internal bool HasHotelInCompleteDistrict
    {
        get
        {
            for (int tile = 1; tile < levels.Length; tile++)
                if (OwnsStreet(tile) && levels[tile] == 3 && Complete(DistrictAt(tile))) return true;
            return false;
        }
    }

    public int Direction => rules.Board == 5 && (((Ante - 1) ^ Round) & 1) == 0 ? -1 : 1;
    public Street? StreetAt(int tile) =>
        StreetId(tile) is int id and > 0 ? BoardCatalog.Standard.Streets[id - 1] : null;
    public int OfferPrice(int index)
    {
        if (Offer(index) is not { } item) return 0;
        int price = item.Cost;
        if (item.Single && boardState is { } board)
        {
            if (board.ArticleDiscount) price -= 15;
            if (!board.BoughtArticle && Has("L39")) price -= 20;
            if (!board.BoughtArticle && rules.Figure == 4) price -= 10;
        }
        if (!item.Single && boardState is { } coupon) price -= coupon.LicenseCoupon;
        return Math.Max(0, price);
    }

    public int PendingFace => boardState?.PendingFace ?? 0;
    public bool CanUseCampus => State == Phase.Play && fixedRoll == 0
        && boardState is { CampusUsed: false } && Complete(10);

    public bool PreviewCampusRoll()
    {
        return CanUseCampus && PreviewDie();
    }

    public bool RerollCampus()
    {
        if (!CanUseCampus || boardState!.PendingFace == 0) return false;
        boardState.PendingFace = DrawFace();
        boardState.CampusUsed = boardState.Rerolled = true;
        return true;
    }

    public int DistrictAt(int tile) => rules.Map[boardState?.TileOrder?[tile] ?? tile];
    int StreetId(int tile) => rules.Streets?[boardState?.TileOrder?[tile] ?? tile] ?? 0;
    bool Complete(int district) => holdings[district - 1] == 4;
    bool OwnsStreet(int tile) => tile > 0 && tile < levels.Length && DistrictAt(tile) > 0 && levels[tile] > 0;
    bool OwnsSite(int tile) => tile > 0 && tile < levels.Length && DistrictAt(tile) < 0 && levels[tile] > 0;

    int CountSites(int type = 0)
    {
        int count = 0;
        for (int tile = 5; tile < levels.Length; tile += 5)
            if (OwnsSite(tile) && (type == 0 || levels[tile] == type)) count++;
        return count;
    }

    int SiteTypes()
    {
        uint types = 0;
        for (int tile = 5; tile < levels.Length; tile += 5)
            if (OwnsSite(tile)) types |= 1u << levels[tile];
        return BitOperations.PopCount(types);
    }

    int CountStreets(int level)
    {
        int count = 0;
        for (int tile = 1; tile < levels.Length; tile++)
            if (OwnsStreet(tile) && levels[tile] == level) count++;
        return count;
    }

    int NeighborLevel(int tile) => OwnsStreet(tile) ? levels[tile] - 1 : 0;

    int StreetRent(int tile, bool landing, ref long rent, ref long percent, Span<int> factors)
    {
        var board = boardState!;
        int id = StreetId(tile), level = levels[tile], district = DistrictAt(tile), count = 0;
        rent += board.Flat[tile] + board.BankFlat;
        if (rules.Figure == 12 && level == 1) rent += 14;
        if (landing) percent += 25 * board.FlightCharges;
        if (level == 1 && Complete(1)) rent += 10;
        if (level == 3 && Complete(8)) factors[count++] = 140;
        if (district == 11 && Complete(11)) percent += 30;
        if (level == 1 && rules.Board == 4 && Ante >= 3) factors[count++] = 80;

        for (int festival = 0; festival < board.FestivalDistricts[district - 1]; festival++)
            factors[count++] = 160;

        switch (id)
        {
            case 3 when level == 1: rent += 18; break;
            case 4 when landing && board.RolledMove && LastRoll == 3: factors[count++] = 250; break;
            case 5:
                rent += 12 * ((OwnsStreet(tile - 1) ? 1 : 0) + (OwnsStreet(tile + 1) ? 1 : 0));
                break;
            case 11 when level == 2 && CountStreets(3) > 0: factors[count++] = 200; break;
            case 13: rent += 15L * board.Articles; break;
            case 15 when bag.Count == 0: factors[count++] = 250; break;
            case 17: rent += 4L * board.Shops; break;
            case 19: rent += 12 * bag.Count; break;
            case 20 when board.BasarActive: factors[count++] = 300; break;
            case 21: rent += 18 * CountSites(1); break;
            case 24 when landing && board.PassedSites > 0: factors[count++] = 200; break;
            case 26 when (((Ante - 1) ^ Round) & 1) == 0: factors[count++] = 200; break;
            case 29: rent += 8 * (CountStreets(level) - 1); break;
            case 30: percent += Math.Min(90, Money / 100 * 15); break;
            case 32 when level == 3 && CountStreets(3) == 1: factors[count++] = 200; break;
            case 33 when landing && board.Landed == 0: factors[count++] = 200; break;
            case 34 when licenses.Count == 5: rent += 30; break;
            case 35 when landing: rent += 35L * board.Echoes; break;
            case 37 when Money < 80: rent += 30; break;
            case 38 when landing && board.Rerolled: factors[count++] = 300; break;
            case 42 when landing && board.RolledMove && LastRoll is 1 or 2: rent += 40; break;
            case 43: rent += 10 * (NeighborLevel(tile - 1) + NeighborLevel(tile + 1)); break;
            case 44 when Round == 3: factors[count++] = 200; break;
            case 45: rent += 25 * CountSites(3); break;
            case 46 when landing: rent += 20 * board.PassedStreets; break;
            case 47: percent += 25 * SiteTypes(); break;
        }
        return count;
    }

    int StreetTransit(int tile, int share)
    {
        var board = boardState!;
        if (OwnsSite(tile))
        {
            if (board.PassedSites++ == 0 && rules.Board == 2 && (board.Passed & 1) == 0)
            {
                Earn(20,"Anlage",tile);
                board.Passed |= 1;
            }
            return 0;
        }
        if (!OwnsStreet(tile)) return 0;
        board.PassedStreets++;
        share += InfrastructureTransit(tile);
        if (rules.Board == 5 && (board.Passed & ~1) == 0) share += 40;
        if (Complete(7)) share += 10;
        if (rules.Figure == 3 && (board.CourierTiles & (1 << tile)) != 0) share += 40;
        if (rules.Figure == 7) share += 5 * CountSites(2);

        int mark = 1 << tile;
        bool first = (board.Passed & mark) == 0;
        board.Passed |= mark;
        switch (StreetId(tile))
        {
            case 7 when first: Earn(15); break;
            case 22: Earn(8 * CountSites(),"Anlagen",tile); break;
            case 23: share += 15 * CountSites(2); break;
            case 27: share += 35; break;
            case 48 when first && Round == 3: share += 80; break;
        }
        return share;
    }

    void StreetLanded(int tile, int rent, int cashBefore)
    {
        var board = boardState!;
        if (rent > 0) board.FlightCharges = 0;
        board.LastLandingTile = tile;
        board.LastLandingRent = rent;
        int mark = 1 << tile;
        bool first = (board.Landed & mark) == 0;
        board.Landed |= mark;
        if (rent > 0)
        {
            board.LastRent = rent;
            board.LastStreet = StreetId(tile);
        }

        switch (StreetId(tile))
        {
            case 2 when first: Earn(30); break;
            case 8: ForwardRent(tile, 40, house: true); break;
            case 14 when first: Echo(rent, 60); break;
            case 16 when first: board.ArticleDiscount = true; break;
            case 18: Earn(cashBefore % 10 * 5); break;
            case 28: ForwardRent(tile, 50, house: false); break;
            case 31 when levels[tile] == 3: Echo(rent, 50); break;
            case 39: Earn(8 * BitOperations.PopCount((uint)board.Faces)); break;
        }
    }

    void ForwardRent(int start, int share, bool house)
    {
        for (int n = 1; n < levels.Length; n++)
        {
            int tile = (start + boardState!.LastDirection * n + levels.Length) % levels.Length;
            if (!OwnsStreet(tile) || (house ? levels[tile] != 2 : DistrictAt(tile) != 7)) continue;
            EarnRent(RentPayment(tile, share));
            break;
        }
    }

    void Echo(long rent, int share, int unit = 1)
    {
        long payout = rent * share / (100 * unit);
        if (payout <= 0 || BlockBossEffect(BossRule.FirstEcho)) return;
        var board = boardState!;
        if (board.Echoes++ == 0 && Has("L86"))
        {
            if(recording) receipt!.Add(new("L86",Position,0,0,"x2"));
            payout *= 2;
        }
        Earn(payout,"Echo");
    }

    int StreetPrice(int tile, int cost)
    {
        if (levels[tile] == 0) return cost;
        if (Complete(3)) cost -= 20;
        if (levels[tile] == 2 && rules.Board == 4) cost -= 40;
        if (levels[tile] == 1)
        {
            bool firstHouse = (boardState!.EverBuiltTiles & (1 << tile)) == 0;
            if (firstHouse && OwnsStreet(tile - 1) && StreetId(tile - 1) == 6) cost -= 25;
            if (firstHouse && OwnsStreet(tile + 1) && StreetId(tile + 1) == 6) cost -= 25;
            if (StreetId(tile) == 9) cost /= 2;
        }
        return Math.Max(0, cost);
    }

    void StreetBuilt(int tile)
    {
        var board = boardState!;
        int id = StreetId(tile);
        if (levels[tile] == 1)
        {
            if (id == 1) Post(12,"Grundstück");
            if (id == 25) board.HarborDiscount = true;
            int district = DistrictAt(tile), mark = 1 << district;
            if (rules.Board == 3 && Complete(district) && (board.AwardedDistricts & mark) == 0)
            {
                board.AwardedDistricts |= mark;
                Earn(60);
            }
            return;
        }

        board.EverBuiltTiles |= 1 << tile;
        if (id == 10) board.Flat[tile] += 10;
        if (id == 41) board.Flat[tile] = 0;
        FirstBoardBuild();
    }

    void FirstBoardBuild()
    {
        var board = boardState!;
        if (board.Built) return;
        board.Built = true;
        for (int other = 1; other < levels.Length; other++)
            if (OwnsStreet(other) && StreetId(other) == 12) board.Flat[other] += 3;
    }

    void CloseBoardRound()
    {
        if (boardState is not { } board) return;
        if (Complete(9)) Echo(board.LastRent, 25);
        if (board.FeeDebt > 0) Post(-board.FeeDebt,"Gebühr");
        if (board.LastStreet == 36) Earn(60);
        for (int tile = 1; tile < levels.Length; tile++)
            if (levels[tile] == 1 && StreetId(tile) == 41 && (board.EverBuiltTiles & (1 << tile)) == 0) board.Flat[tile] += 2;
    }

    void StartBoardRound()
    {
        if (boardState is not { } board) return;
        board.Landed = board.Passed = board.LastRent = board.LastStreet = board.Articles =
            board.Echoes = board.Faces = board.PassedStreets = board.PassedSites = 0;
        board.PendingFace = board.UsedHarbors = board.FlightCharges = board.DieDistance = 0;
        board.JunctionUsed = board.BossBlocked = false;
        board.Built = board.Rerolled = board.CampusUsed = board.BuiltHouse = board.BoughtStreet = false;
        board.Throws = board.Ones = board.Steps = board.PassedCount = board.VisitedDistricts =
            board.LastLandingTile = board.LastLandingRent = board.Amplifiers = 0;
        Array.Clear(board.MirrorFlats);
        Array.Clear(board.ArticlePercent);
        Array.Clear(board.ArticleTransit);
        ResetDieRound();
        ResetFigureRound();
        StartAdvancedLicenses();
        StartLicenses();
        Earn(board.ShopSaleCash);
        board.ShopSaleCash = 0;
        BeginArticleRound();
    }
}
