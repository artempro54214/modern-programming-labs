using CinemaBooking.Domain.Pricing;
using CinemaBooking.Domain.ValueObjects;

namespace CinemaBooking.Domain.Entities;

/// <summary>
/// Сеанс: фільм + зал + час початку. Саме тут живуть правила бронювання.
/// Колекція квитків інкапсульована: зовні її можна лише читати,
/// а змінювати — тільки через ReserveSeat() і CancelReservation().
/// </summary>
public class Screening
{
    private readonly List<Ticket> _tickets = [];

    public Guid Id { get; } = Guid.NewGuid();
    public Movie Movie { get; }
    public Hall Hall { get; }
    public DateTime StartTime { get; }
    public decimal BasePrice { get; }
    public ScreeningStatus Status { get; private set; } = ScreeningStatus.Scheduled;

    /// <summary>Лише для читання: IReadOnlyCollection не має Add/Remove.</summary>
    public IReadOnlyCollection<Ticket> Tickets => _tickets;

    public int AvailableSeatsCount => Hall.Capacity - _tickets.Count;

    public Screening(Movie movie, Hall hall, DateTime startTime, decimal basePrice)
    {
        ArgumentNullException.ThrowIfNull(movie);
        ArgumentNullException.ThrowIfNull(hall);
        if (basePrice <= 0)
            throw new ArgumentOutOfRangeException(nameof(basePrice), "Base price must be greater than zero.");

        Movie = movie;
        Hall = hall;
        StartTime = startTime;
        BasePrice = basePrice;
    }

    public bool IsSeatBooked(Seat seat) => _tickets.Any(t => t.Seat == seat);

    /// <summary>
    /// Бронює місце й повертає квиток. Ціну рахує переданий pricing
    /// (поліморфізм: підійде будь-яка реалізація ITicketPricingStrategy).
    /// </summary>
    public Ticket ReserveSeat(Seat seat, ITicketPricingStrategy pricing)
    {
        ArgumentNullException.ThrowIfNull(seat);
        ArgumentNullException.ThrowIfNull(pricing);

        if (Status != ScreeningStatus.Scheduled)
            throw new InvalidOperationException("Seats can be reserved only before the screening starts.");
        if (!Hall.HasSeat(seat))
            throw new ArgumentException($"Seat ({seat}) does not exist in hall '{Hall.Name}'.", nameof(seat));
        if (IsSeatBooked(seat))
            throw new InvalidOperationException($"Seat ({seat}) is already booked.");

        var ticket = new Ticket(seat, pricing.CalculatePrice(BasePrice));
        _tickets.Add(ticket);
        return ticket;
    }

    /// <summary>Скасовує бронювання. Після початку сеансу квитки не повертаються.</summary>
    public void CancelReservation(Seat seat)
    {
        ArgumentNullException.ThrowIfNull(seat);

        if (Status != ScreeningStatus.Scheduled)
            throw new InvalidOperationException("Tickets cannot be returned after the screening has started.");

        var ticket = _tickets.FirstOrDefault(t => t.Seat == seat)
            ?? throw new InvalidOperationException($"Seat ({seat}) is not booked.");

        _tickets.Remove(ticket);
    }

    public void Start()
    {
        if (Status != ScreeningStatus.Scheduled)
            throw new InvalidOperationException($"Cannot start a screening in status {Status}.");

        Status = ScreeningStatus.InProgress;
    }

    public void Finish()
    {
        if (Status != ScreeningStatus.InProgress)
            throw new InvalidOperationException($"Cannot finish a screening in status {Status}.");

        Status = ScreeningStatus.Finished;
    }

    public override string ToString() =>
        $"{Movie.Title} | {Hall.Name} | {StartTime:yyyy-MM-dd HH:mm} | {Status}";
}
