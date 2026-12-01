using CinemaBooking.Domain.Events;

namespace CinemaBooking.Domain.Services;

public class StatisticsService
{
    private readonly Dictionary<string, int> _ticketsByMovie = [];

    public int TicketsSold { get; private set; }
    public decimal Revenue { get; private set; }
    public IReadOnlyDictionary<string, int> TicketsByMovie => _ticketsByMovie;

    public void Handle(object? sender, TicketPurchasedEventArgs e)
    {
        TicketsSold++;
        Revenue += e.Ticket.Price;

        var title = e.Screening.Movie.Title;
        _ticketsByMovie[title] = _ticketsByMovie.GetValueOrDefault(title) + 1;
    }
}
