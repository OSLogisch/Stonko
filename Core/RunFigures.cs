namespace Stonko;

public sealed partial class Run
{
    public bool ToggleCourier(int tile)
    {
        if (rules.Figure != 3 || !OwnsStreet(tile) || State != Phase.Play
            || boardState is not { Throws: 0, PendingFace: 0 } board) return false;
        int mask = 1 << tile;
        if ((board.CourierTiles & mask) == 0 && System.Numerics.BitOperations.PopCount((uint)board.CourierTiles) == 2)
            return false;
        board.CourierTiles ^= mask;
        return true;
    }

    public bool ShiftByFigure(int delta)
    {
        if (rules.Figure != 11 || delta is not (-1 or 1) || State != Phase.Play
            || boardState is not { FigureActionUsed: false } board || fixedRoll + board.PendingFace <= 0
            || (fixedRoll > 0 ? fixedRoll : board.PendingFace) + extra + delta < 1) return false;
        board.FigureActionUsed = true;
        board.FigureDistance = delta;
        return true;
    }

    public bool StopAtSite(int tile)
    {
        if (rules.Figure != 6 || State != Phase.Play || tile <= 0 || tile >= levels.Length || DistrictAt(tile) >= 0
            || boardState is not { FigureActionUsed: false, PendingFace: > 0 } board) return false;
        int start = Position == 0 && Direction < 0 ? levels.Length : Position;
        int distance = (tile - start) * Direction;
        if (distance < 1 || distance > (fixedRoll > 0 ? fixedRoll : board.PendingFace) + extra) return false;
        board.FigureStop = tile;
        return true;
    }

    public bool SchedulePrototype(int side, int delta)
    {
        if (rules.Figure != 9 || State is not (Phase.Play or Phase.Shop) || delta is not (-1 or 1)
            || (uint)side >= rules.Faces.Length || rules.Faces[side] + delta is < 1 or > 6
            || boardState is not { } board || board.PrototypeAnte == Ante) return false;
        board.PrototypeAnte = Ante;
        board.PrototypeSide = side;
        board.PrototypeDelta = delta;
        return true;
    }

    public bool SwapFigureOffer(int slot)
    {
        if (rules.Figure != 4 || !rules.CatalogShop || !Available(slot) || boardState is not { FigureOfferUsed: false } board) return false;
        var offer = Offer(slot)!;
        int next = -1, matches = 0;
        for (int i = 0; i < rules.Stock.Length; i++)
        {
            var item = rules.Stock[i];
            if (item.Single != offer.Single || item.Rarity == "L" && Ante < 3
                || licenses.Contains(item) || Array.IndexOf(board.Offers, i) >= 0) continue;
            if (DrawIndex(++matches) == 0) next = i;
        }
        if (next < 0) return false;
        board.Offers[slot] = next;
        board.FigureOfferUsed = true;
        return true;
    }

    static bool FlatLicense(string? code) => code is
        "L01" or "L02" or "L03" or "L22" or "L36" or "L42" or "L51" or "L54" or "L60" or "L72" or
        "L76" or "L77" or "L81" or "L85" or "L87";

    public int RefinementPrice(int slot)
    {
        if (State != Phase.Shop || AwaitingTrade || (uint)slot >= licenses.Count || boardState is not { RefinedThisShop: false } board)
            return -1;
        var item = licenses[slot];
        if (item.Rarity is not ("G" or "U") || !FlatLicense(item.Code) || Refined(item)
            || !Enumerable.Range(0, OfferCount).Any(i => Available(i) && Offer(i) is { Single: false })) return -1;
        if (rules.Figure == 9 && !board.FreeRefinementUsed) return 0;
        return Has("L43") && !board.QualityUsed ? 30 : 70;
    }

    public bool Refine(int slot, int discount = 0)
    {
        int price = RefinementPrice(slot);
        if (price < 0 || !Pay(Math.Max(0, price - discount))) return false;
        var board = boardState!;
        board.RefinedThisShop = true;
        if (price == 30 && Has("L43")) board.QualityUsed = true;
        if (rules.Figure == 9 && price == 0) board.FreeRefinementUsed = true;
        board.RefinedCodes = [..board.RefinedCodes, licenses[slot].Code!];
        sold[Enumerable.Range(0, OfferCount).First(i => Available(i) && Offer(i) is { Single: false })] = true;
        return true;
    }

    bool Refined(Item item) => boardState is { } board && Array.IndexOf(board.RefinedCodes, item.Code) >= 0;

    void ResetFigureRound()
    {
        var board = boardState!;
        board.FigureDistance = board.FigureStop = board.FigureDistricts = 0;
        board.FigureActionUsed = false;
        board.FigureArrival = 0;
        board.BankFlat = rules.Figure == 10 ? Math.Min(36, Money / 50 * 6) : 0;
        if (rules.Figure == 9 && board.PrototypeDelta != 0)
        {
            board.FacesOverride = (int[])rules.Faces.Clone();
            board.FacesOverride[board.PrototypeSide] += board.PrototypeDelta;
            board.PrototypeDelta = 0;
        }
    }
}
