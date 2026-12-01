namespace CinemaBooking.Domain.Pricing;

/// <summary>Звичайний квиток: повна базова ціна.</summary>
public class RegularPricingStrategy : ITicketPricingStrategy
{
    public string Name => "Regular";

    public decimal CalculatePrice(decimal basePrice) => basePrice;
}
