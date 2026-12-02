using CinemaBooking.Domain.ValueObjects;

namespace CinemaBooking.Domain.Entities;

/// <summary>Квиток на конкретне місце. Після створення не змінюється.</summary>
public class Ticket
{
    public Guid Id { get; } = Guid.NewGuid();
    public Seat Seat { get; }
    public decimal Price { get; }

    public Ticket(Seat seat, decimal price)
    {
        ArgumentNullException.ThrowIfNull(seat);
        if (price <= 0)
            throw new ArgumentOutOfRangeException(nameof(price), "Ticket price must be greater than zero.");

        Seat = seat;
        Price = price;
    }

    public override string ToString() => $"Ticket [{Seat}] - {Price:0.00} UAH";
}
