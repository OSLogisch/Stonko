using System.Numerics;

namespace Stonko;

public sealed record Modifier(
    Effect Effect, int Value, int? District = null, int? MinimumLevel = null,
    int? Round = null, bool? Endless = null);

internal readonly record struct EffectContext(int District, int Level, int Round, bool Endless);

internal sealed class Modifiers
{
    readonly List<Modifier> active = [];
    readonly int[] flat = new int[Enum.GetValues<Effect>().Length];

    public void Add(Item item)
    {
        flat[(int)item.Effect] += item.Value;
        if (item.Modifiers is { } modifiers) active.AddRange(modifiers);
    }

    public void Remove(Item item)
    {
        flat[(int)item.Effect] -= item.Value;
        if (item.Modifiers is not { } modifiers) return;
        foreach (var modifier in modifiers) active.Remove(modifier);
    }

    public int Sum(Effect effect, EffectContext context)
    {
        int total = flat[(int)effect];
        foreach (var modifier in active)
            if (modifier.Effect == effect && Matches(modifier, context)) total += modifier.Value;
        return total;
    }

    public long Multiply(Effect effect, EffectContext context, long amount)
    {
        // Each percentage describes a separate multiplier. Round once after applying all of them.
        BigInteger numerator = amount;
        BigInteger denominator = BigInteger.One;
        foreach (var modifier in active)
        {
            if (modifier.Effect != effect || !Matches(modifier, context)) continue;
            numerator *= modifier.Value;
            denominator *= 100;
        }
        return (long)BigInteger.Min(int.MaxValue, BigInteger.Max(BigInteger.Zero, numerator / denominator));
    }

    static bool Matches(Modifier modifier, EffectContext context) =>
        (modifier.District is null || modifier.District == context.District) &&
        (modifier.MinimumLevel is null || modifier.MinimumLevel <= context.Level) &&
        (modifier.Round is null || modifier.Round == context.Round) &&
        (modifier.Endless is null || modifier.Endless == context.Endless);
}
