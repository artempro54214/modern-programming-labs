namespace CinemaBooking.Domain.Pricing;

public static class PricingModifiers
{
    public static readonly Func<decimal, decimal> Regular = price => price;

    public static readonly Func<decimal, decimal> Student = price => Math.Round(price * 0.70m, 2);

    public static readonly Func<decimal, decimal> Weekend = price => Math.Round(price * 1.20m, 2);

    public static Func<decimal, decimal> Combine(Func<decimal, decimal> first, Func<decimal, decimal> second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);

        return price => second(first(price));
    }
}
