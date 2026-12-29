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

    public int RentPayment(EffectContext context, long basis, long percent, int share)
    {
        if (basis <= 0 || percent <= 0 || share <= 0) return 0;

        Int128 scaled = (Int128)basis * percent * share;
        BigInteger numerator = default;
        BigInteger denominator = default;
        foreach (var modifier in active)
        {
            if (modifier.Effect != Effect.RentMultiplier || !Matches(modifier, context)) continue;
            if (denominator.IsZero)
            {
                numerator = (BigInteger)scaled;
                denominator = 10_000;
            }
            numerator *= modifier.Value;
            denominator *= 100;
        }
        if (denominator.IsZero)
            return (int)Int128.Min(int.MaxValue, scaled / 10_000);

        return (int)BigInteger.Min(int.MaxValue, BigInteger.Max(BigInteger.Zero, numerator / denominator));
    }

    static bool Matches(Modifier modifier, EffectContext context) =>
        (modifier.District is null || modifier.District == context.District) &&
        (modifier.MinimumLevel is null || modifier.MinimumLevel <= context.Level) &&
        (modifier.Round is null || modifier.Round == context.Round) &&
        (modifier.Endless is null || modifier.Endless == context.Endless);
}
