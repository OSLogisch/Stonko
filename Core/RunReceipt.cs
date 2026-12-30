namespace Stonko;

public sealed partial class Run
{
    // Opt-in observer. Calculation rows explain the next credit, never add money.
    public readonly record struct Entry(string Source, int Tile, int Cash, int Progress, string? Detail);
    List<Entry>? receipt;
    bool recording;
    int rentTile;
    public IReadOnlyList<Entry> Receipt => receipt ?? (IReadOnlyList<Entry>)Array.Empty<Entry>();
    public void BeginReceipt()
    {
        (receipt ??= new(16)).Clear();
        recording=true;
    }
    public void EndReceipt() => recording=false;

    void Post(long delta,string source,int tile=-1,bool income=false)
    {
        int cash=Money,progress=Profit;
        Money=(int)Math.Clamp(Money+delta,0,int.MaxValue);
        if(income) Profit=(int)Math.Min(int.MaxValue,Profit+delta);
        if(recording && (cash!=Money || progress!=Profit))
            receipt!.Add(new(source,tile<0 ? Position : tile,Money-cash,Profit-progress,null));
    }

    void Explain(string source,string detail) => receipt!.Add(new(source,rentTile,0,0,detail));

    void Changes(string source,long amount,long percent,ReadOnlySpan<int> factors)
    {
        if(amount!=0) Explain(source,$"{amount:+0;-0} Basis");
        if(percent!=0) Explain(source,$"{percent:+0;-0}%");
        foreach(int factor in factors)
            if(factor!=100) Explain(source,FormattableString.Invariant($"x{factor/100m:0.##}"));
    }
}
