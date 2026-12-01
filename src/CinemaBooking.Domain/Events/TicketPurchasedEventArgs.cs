using CinemaBooking.Domain.Entities;

namespace CinemaBooking.Domain.Events;

public class TicketPurchasedEventArgs : EventArgs
{
    public Screening Screening { get; }
    public Ticket Ticket { get; }

    public TicketPurchasedEventArgs(Screening screening, Ticket ticket)
    {
        ArgumentNullException.ThrowIfNull(screening);
        ArgumentNullException.ThrowIfNull(ticket);

        Screening = screening;
        Ticket = ticket;
    }
}
