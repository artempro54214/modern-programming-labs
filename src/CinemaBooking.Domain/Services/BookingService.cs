using CinemaBooking.Domain.Entities;
using CinemaBooking.Domain.Events;
using CinemaBooking.Domain.ValueObjects;

namespace CinemaBooking.Domain.Services;

public class BookingService
{
    private readonly Action<string> _logger;

    public event EventHandler<TicketPurchasedEventArgs>? TicketPurchased;

    public BookingService(Action<string> logger)
    {
        ArgumentNullException.ThrowIfNull(logger);
        _logger = logger;
    }

    public void OpenSales(Screening screening)
    {
        ArgumentNullException.ThrowIfNull(screening);

        screening.OpenSales();
        _logger($"Sales opened: {screening}");
    }

    public Ticket BuyTicket(Screening screening, Seat seat, Func<decimal, decimal> priceModifier)
    {
        ArgumentNullException.ThrowIfNull(screening);

        Ticket ticket;
        try
        {
            ticket = screening.ReserveSeat(seat, priceModifier);
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            _logger($"Ticket purchase failed: {ex.Message}");
            throw;
        }

        _logger($"Ticket purchased: {ticket} for '{screening.Movie.Title}'");

        OnTicketPurchased(new TicketPurchasedEventArgs(screening, ticket));
        return ticket;
    }

    public void ReturnTicket(Screening screening, Seat seat)
    {
        ArgumentNullException.ThrowIfNull(screening);

        screening.CancelReservation(seat);
        _logger($"Ticket returned: {seat} for '{screening.Movie.Title}'");
    }

    public void StartScreening(Screening screening)
    {
        ArgumentNullException.ThrowIfNull(screening);

        screening.Start();
        _logger($"Screening started: {screening}");
    }

    public void FinishScreening(Screening screening)
    {
        ArgumentNullException.ThrowIfNull(screening);

        screening.Finish();
        _logger($"Screening finished: {screening}");
    }

    protected virtual void OnTicketPurchased(TicketPurchasedEventArgs e) =>
        TicketPurchased?.Invoke(this, e);
}
