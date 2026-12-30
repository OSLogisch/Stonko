namespace Stonko;

public sealed partial class Run
{
    public string BossRestriction => rules.BossRule switch
    {
        BossRule.FirstTransitRent => "Streik: Erste Ueberfahrtsmiete entfaellt",
        BossRule.FirstEcho => "Kassenpruefung: Erstes Echo entfaellt",
        _ => ""
    };

    bool BlockBossEffect(BossRule effect)
    {
        if (Round != 3 || rules.BossRule != effect || boardState is not { BossBlocked: false } board) return false;
        board.BossBlocked = true;
        if (Has("L46")) Earn(75,"L46");
        return true;
    }

    public bool AwaitingVerdict => boardState?.PendingVerdict == true;
    public bool AwaitingJunction => boardState?.JunctionDistance > 0;
    public int JunctionTarget => boardState is { JunctionDistance: > 0 } board
        ? (Position == 0 && board.JunctionDirection < 0 ? levels.Length : Position)
            + board.JunctionDirection * board.JunctionDistance : 0;
    bool AwaitingDecision => AwaitingJunction || AwaitingVerdict;

    public bool ResolveVerdict(int sacrifice = -1)
    {
        if (!AwaitingVerdict) return false;
        if (sacrifice != -1)
        {
            if ((uint)sacrifice >= licenses.Count || licenses[sacrifice].Code == "L100") return false;
            var item = licenses[sacrifice];
            modifiers.Remove(item);
            licenses.RemoveAt(sacrifice);
            var board = boardState!;
            LicenseDropped(item, 0);
            RemovePrice(board.PaidLicenses, sacrifice);
            if (Refined(item)) board.RefinedCodes = board.RefinedCodes.Where(code => code != item.Code).ToArray();
            Echo(board.HighestRent, 100);
        }
        boardState!.PendingVerdict = false;
        ScoreBoss();
        return true;
    }

    public bool ResolveJunction(bool retreat)
    {
        if (!AwaitingJunction) return false;
        var board = boardState!;
        int distance = board.JunctionDistance;
        int before = board.JunctionIncomeStart;
        board.JunctionDistance = 0;
        if (retreat) board.JunctionUsed = true;
        Move(distance, true, board.JunctionDirection, board.JunctionSkip, retreat);
        FinishRoll(before);
        return true;
    }

    bool PauseAtJunction(int distance, int direction, int skip, int moneyBefore)
    {
        if (boardState is not { JunctionUsed: false } board || !Has("L92")) return false;
        int origin = Position == 0 && direction < 0 ? levels.Length : Position;
        int end = origin + direction * distance;
        int retreat = end - direction * 2;
        if (end <= 0 || end >= levels.Length || retreat <= 0 || retreat >= levels.Length) return false;
        board.JunctionDistance = distance;
        board.JunctionDirection = direction;
        board.JunctionSkip = skip;
        board.JunctionIncomeStart = moneyBefore;
        return true;
    }

    public bool SwapForRound(int first, int second)
    {
        if (!AtRoundStart || !Has("L96") || boardState is not { SwapFirst: 0 } board
            || !SwapStreets(first, second)) return false;
        board.SwapFirst = first;
        board.SwapSecond = second;
        return true;
    }

    bool SwapStreets(int first, int second)
    {
        if (first == second || !OwnsStreet(first) || !OwnsStreet(second)) return false;
        var board = boardState!;
        board.TileOrder ??= Enumerable.Range(0, levels.Length).ToArray();
        Swap(board.TileOrder, first, second);
        Swap(levels, first, second);
        Swap(board.Flat, first, second);
        Swap(board.ProgressiveRent, first, second);
        Swap(board.ArticlePercent, first, second);
        Swap(board.ArticleTransit, first, second);
        Swap(board.MirrorFlats, first, second);
        for (int stage = 0; stage < 3; stage++) Swap(board.PaidStages, first * 3 + stage, second * 3 + stage);
        board.PrecisionTile = NewTile(board.PrecisionTile);
        board.RiskTile = NewTile(board.RiskTile);
        board.ExitTile = NewTile(board.ExitTile);
        board.Landed = SwapBits(board.Landed);
        board.Passed = SwapBits(board.Passed);
        board.RenovatedTiles = SwapBits(board.RenovatedTiles);
        board.EverBuiltTiles = SwapBits(board.EverBuiltTiles);
        board.CourierTiles = SwapBits(board.CourierTiles);
        board.RegisteredStreets = SwapBits(board.RegisteredStreets);
        return true;

        int NewTile(int tile) => tile == first ? second : tile == second ? first : tile;
        int SwapBits(int bits) => ((bits >> first ^ bits >> second) & 1) == 0 ? bits : bits ^ (1 << first) ^ (1 << second);
    }

    static void Swap(int[] array, int a, int b) => (array[a], array[b]) = (array[b], array[a]);

    void RestoreTemporarySwap()
    {
        if (boardState is not { SwapFirst: > 0 } board) return;
        SwapStreets(board.SwapFirst, board.SwapSecond);
        board.SwapFirst = board.SwapSecond = 0;
    }
}
