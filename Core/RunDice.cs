namespace Stonko;

public sealed partial class Run
{
    public int DieUpgrade => boardState?.DieUpgrade ?? 0;
    public bool CanChooseDieUpgrade => State == Phase.Play && Ante >= 3 && rules.Die > 0 && DieUpgrade == 0;
    public bool NeedsDieSetup => rules.Die switch
    {
        7 => boardState!.MoldChanges == 0,
        8 => boardState!.ContractFace == 0,
        _ => false
    };

    public bool UpgradeDie(int upgrade)
    {
        if (!CanChooseDieUpgrade || upgrade is not (1 or 2)) return false;
        boardState!.DieUpgrade = upgrade;
        return true;
    }

    public IReadOnlyList<int> CurrentFaces => boardState?.FacesOverride ?? rules.Faces;

    public bool SetMold(int side, int face)
    {
        if (State != Phase.Play || rules.Die != 7 || CanChooseDieUpgrade
            || boardState is not { Throws: 0, PendingFace: 0 } board
            || board.MoldChanges >= (DieUpgrade == 1 ? 2 : 1)
            || (uint)side >= CurrentFaces.Count || CurrentFaces[side] == face
            || !CurrentFaces.Contains(face) || (board.MoldSides & (1 << side)) != 0) return false;
        board.FacesOverride ??= (int[])rules.Faces.Clone();
        board.FacesOverride[side] = face;
        board.MoldSides |= 1 << side;
        board.MoldChanges++;
        return true;
    }

    public bool AnnounceFace(int face)
    {
        if (State != Phase.Play || rules.Die != 8 || face is < 1 or > 6 || CanChooseDieUpgrade
            || boardState is not { Throws: 0, PendingFace: 0, ContractFace: 0 } board) return false;
        board.ContractFace = face;
        return true;
    }

    public bool PreviewDie()
    {
        if (State != Phase.Play || (CanChooseDieUpgrade || NeedsDieSetup || AwaitingDecision) || fixedRoll != 0
            || boardState is not { PendingFace: 0 } board) return false;
        board.PendingFace = DrawFace();
        board.ExtraLanding = false;
        return true;
    }

    public bool UseDiePerk()
    {
        if (State != Phase.Play || CanChooseDieUpgrade || NeedsDieSetup || AwaitingDecision || boardState is not { DieActionUsed: false } board)
            return false;
        if (rules.Die == 2 && DieUpgrade == 2 && board.ExtraLanding && Position + Direction > 0
            && Position + Direction < levels.Length)
        {
            board.ExtraLanding = false;
            board.DieActionUsed = true;
            Move(1, false);
            return true;
        }
        if (fixedRoll != 0 || board.WheelArticle) return false;
        switch (rules.Die, DieUpgrade)
        {
            case (1, 1): fixedRoll = 3; break;
            case (3, 1): fixedRoll = 6; break;
            case (4, 1) when board.PendingFace > 0: board.PendingFace = 7 - board.PendingFace; break;
            case (5, 1) when board.PendingFace + extra > 1: board.DieDistance = -1; break;
            case (7, 2) when board.PendingFace > 0 && CurrentFaces.Count(face => face == board.PendingFace) > 1:
                board.PendingFace = DrawFace();
                board.Rerolled = true;
                break;
            default: return false;
        }
        board.DieActionUsed = true;
        return true;
    }

    public bool BuyViaSideDoor(int target)
    {
        if (State != Phase.Play || rules.Die != 6 || DieUpgrade != 2 || Math.Abs(Position - target) != 1
            || DistrictAt(Position) <= 0 || levels[Position] != 0 || target <= 0 || target >= levels.Length
            || DistrictAt(target) <= 0 || levels[target] != 0 || boardState is not { DieActionUsed: false } board)
            return false;
        int price = Price(target);
        if (!Pay(price)) return false;
        board.DieActionUsed = true;
        AcquireStreet(target, price);
        return true;
    }

    void DieRolled()
    {
        if (boardState is not { } board || rules.Die == 0) return;
        int previous = board.PreviousFace;
        if (rules.Die == 1 && DieUpgrade == 2 && (board.Faces & (1 << LastRoll)) == 0) Earn(8,"Würfel");
        if (rules.Die == 4 && previous > 0)
        {
            if ((previous <= 3) != (LastRoll <= 3)) Earn(10,"Würfel");
            if (DieUpgrade == 2 && (previous == 1 && LastRoll == 6 || previous == 6 && LastRoll == 1)) Earn(40,"Würfel");
        }
        if (rules.Die == 8 && LastRoll == board.ContractFace)
        {
            if (DieUpgrade == 2) Earn(25,"Würfel");
            else if (!board.ContractHit)
            {
                if (DieUpgrade == 1) board.ContractRent = true;
                else Earn(35,"Würfel");
            }
            board.ContractHit = true;
        }
        board.PreviousFace = LastRoll;
    }

    int DieRent(int tile, ref long rent, Span<int> factors)
    {
        if (boardState is not { } board) return 0;
        int count = 0;
        if (rules.Die == 2 && (DieUpgrade != 1 || levels[tile] != 2)) factors[count++] = 75;
        if (rules.Die == 5 && tile % 2 == 0 && !board.EvenLanding) rent += 20L * levels[tile];
        if (rules.Die == 7 && board.MoldChanges == 2) factors[count++] = 75;
        if (rules.Die == 6 && DieUpgrade == 1 && board.OwnLandings % 2 != 0) factors[count++] = 150;
        if (board.ContractRent) factors[count++] = 250;
        return count;
    }

    void DieLanded(int tile, int rent)
    {
        if (boardState is not { } board) return;
        board.OwnLandings++;
        if (tile % 2 == 0) board.EvenLanding = true;
        if (rent > 0) board.ContractRent = false;
    }

    int DieTransit(int tile, int share)
    {
        if (!OwnsStreet(tile) || boardState is not { } board) return share;
        if (rules.Die == 3)
        {
            if (DieUpgrade == 2 && !board.PanoramaUsed)
            {
                board.PanoramaUsed = true;
                share += 50;
            }
            if (share > 0) share += 10;
        }
        else if (rules.Die == 5) share += tile % 2 == 0 ? 12 * levels[tile] : DieUpgrade == 2 ? 35 : 0;
        return share;
    }

    void ResetDieRound()
    {
        var board = boardState!;
        board.FacesOverride = null;
        board.MoldChanges = board.MoldSides = board.ContractFace = board.PreviousFace = board.OwnLandings = 0;
        board.ContractHit = board.ContractRent = board.DieActionUsed = board.PanoramaUsed =
            board.EvenLanding = board.ExtraLanding = false;
    }
}
