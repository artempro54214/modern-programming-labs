namespace CinemaBooking.Domain.Pricing;

/// <summary>
/// Абстракція: як обчислити ціну квитка з базової ціни сеансу.
/// Код сеансу працює лише з цим контрактом і не знає конкретної стратегії.
/// </summary>
public interface ITicketPricingStrategy
{
    string Name { get; }
    decimal CalculatePrice(decimal basePrice);
}
