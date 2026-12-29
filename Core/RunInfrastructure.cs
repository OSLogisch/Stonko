namespace Stonko;

public sealed partial class Run
{
    public const int SiteUpgradePrice = 80;
    public int SiteType(int tile) => OwnsSite(tile) ? levels[tile] : 0;
    public bool SiteUpgraded(int tile) => boardState is { } board && (board.UpgradedSites & (1 << tile)) != 0;

    public bool UpgradeSite(int tile)
    {
        if (State != Phase.Shop || AwaitingTrade || boardState is not { } board || !OwnsSite(tile)
            || SiteUpgraded(tile) || !Pay(SiteUpgradePrice)) return false;
        board.UpgradedSites |= 1 << tile;
        return true;
    }

    void LoadDirectFlight(int face)
    {
        if (face is not (5 or 6) || boardState is not { } board) return;
        for (int tile = 5; tile < levels.Length; tile += 5)
            if (SiteUpgraded(tile) && SiteType(tile) == 3)
                board.FlightCharges = Math.Min(2, board.FlightCharges + (board.ExpressSite == tile ? 2 : 1));
    }

    int InfrastructureTransit(int tile)
    {
        var board = boardState!;
        int share = 0;
        if (SiteType(tile - 1) == 1 && SiteUpgraded(tile - 1)) share += board.ExpressSite == tile - 1 ? 60 : 30;
        if (SiteType(tile + 1) == 1 && SiteUpgraded(tile + 1)) share += board.ExpressSite == tile + 1 ? 60 : 30;
        if (Complete(6) || rules.Districts[DistrictAt(tile) - 1].Commercial)
        {
            for (int site = 5; site < levels.Length; site += 5)
            {
                int bit = 1 << site;
                if (!SiteUpgraded(site) || SiteType(site) != 2 || (board.UsedHarbors & bit) != 0) continue;
                board.UsedHarbors |= bit;
                share += board.ExpressSite == site ? 100 : 50;
            }
        }
        board.SiteTransitShare = share;
        return share;
    }
}
