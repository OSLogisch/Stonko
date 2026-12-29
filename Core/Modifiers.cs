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

    public int RentPayment(EffectContext context, long basis, long percent, int share,
        ReadOnlySpan<int> factors = default, int basisHundredths = 0)
    {
        if ((basis <= 0 && basisHundredths == 0) || percent <= 0 || share <= 0) return 0;

        Int128 scaledBasis = basisHundredths == 0 ? basis : (Int128)basis * 100 + basisHundredths;
        if (scaledBasis <= 0) return 0;
        Int128 scaled = scaledBasis * percent * share;
        Int128 divisor = basisHundredths == 0 ? 10_000 : 1_000_000;
        BigInteger numerator = default;
        BigInteger denominator = default;
        foreach (int factor in factors)
        {
            if (denominator.IsZero && factor > 0 && scaled <= Int128.MaxValue / factor && divisor <= Int128.MaxValue / 100)
            {
                scaled *= factor;
                divisor *= 100;
            }
            else
            {
                if (denominator.IsZero)
                {
                    numerator = (BigInteger)scaled;
                    denominator = (BigInteger)divisor;
                }
                numerator *= factor;
                denominator *= 100;
            }
        }
        foreach (var modifier in active)
        {
            if (modifier.Effect != Effect.RentMultiplier || !Matches(modifier, context)) continue;
            if (denominator.IsZero)
            {
                numerator = (BigInteger)scaled;
                denominator = (BigInteger)divisor;
            }
            numerator *= modifier.Value;
            denominator *= 100;
        }
        if (denominator.IsZero)
            return (int)Int128.Min(int.MaxValue, scaled / divisor);

        return (int)BigInteger.Min(int.MaxValue, BigInteger.Max(BigInteger.Zero, numerator / denominator));
    }

    static bool Matches(Modifier modifier, EffectContext context) =>
        (modifier.District is null || modifier.District == context.District) &&
        (modifier.MinimumLevel is null || modifier.MinimumLevel <= context.Level) &&
        (modifier.Round is null || modifier.Round == context.Round) &&
        (modifier.Endless is null || modifier.Endless == context.Endless);
}
