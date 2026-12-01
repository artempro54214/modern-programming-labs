namespace CinemaBooking.Domain.Pricing;

/// <summary>Студентський квиток: знижка 30% від базової ціни.</summary>
public class StudentPricingStrategy : ITicketPricingStrategy
{
    private const decimal DiscountRate = 0.30m;

    public string Name => "Student";

    public decimal CalculatePrice(decimal basePrice) =>
        Math.Round(basePrice * (1 - DiscountRate), 2);
}
