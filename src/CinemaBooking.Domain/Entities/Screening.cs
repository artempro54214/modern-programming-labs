using CinemaBooking.Domain.Exceptions;
using CinemaBooking.Domain.Pricing;
using CinemaBooking.Domain.ValueObjects;

namespace CinemaBooking.Domain.Entities;

public class Screening
{
    private readonly List<Ticket> _tickets = [];

    public Guid Id { get; } = Guid.NewGuid();
    public Movie Movie { get; }
    public Hall Hall { get; }
    public DateTime StartTime { get; }
    public decimal BasePrice { get; }
    public ScreeningStatus Status { get; private set; } = ScreeningStatus.Scheduled;

    public IReadOnlyCollection<Ticket> Tickets => _tickets;

    public int AvailableSeatsCount => Hall.Capacity - _tickets.Count;

    public decimal Revenue => _tickets.Sum(t => t.Price);

    public double OccupancyRate => (double)_tickets.Count / Hall.Capacity;

    public bool IsSoldOut => this is { Status: ScreeningStatus.SalesOpen, AvailableSeatsCount: 0 };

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

    public void OpenSales()
    {
        if (Status != ScreeningStatus.Scheduled)
            throw new InvalidOperationException($"Cannot open sales for a screening in status {Status}.");

        Status = ScreeningStatus.SalesOpen;
    }

    public Ticket ReserveSeat(Seat seat, ITicketPricingStrategy pricing)
    {
        ArgumentNullException.ThrowIfNull(pricing);

        return ReserveSeat(seat, pricing.CalculatePrice);
    }

    public Ticket ReserveSeat(Seat seat, Func<decimal, decimal> priceModifier)
    {
        ArgumentNullException.ThrowIfNull(seat);
        ArgumentNullException.ThrowIfNull(priceModifier);

        if (Status != ScreeningStatus.SalesOpen)
            throw new InvalidOperationException("Seats can be reserved only while ticket sales are open.");
        if (!Hall.HasSeat(seat))
            throw new ArgumentOutOfRangeException(nameof(seat), $"Seat ({seat}) does not exist in hall '{Hall.Name}'.");
        if (IsSeatBooked(seat))
            throw new DomainRuleViolationException(DomainRules.SeatAlreadyBooked, $"Seat ({seat}) is already booked.");

        var ticket = new Ticket(seat, priceModifier(BasePrice));
        _tickets.Add(ticket);
        return ticket;
    }

    public void CancelReservation(Seat seat)
    {
        ArgumentNullException.ThrowIfNull(seat);

        if (Status is ScreeningStatus.Started or ScreeningStatus.Finished)
            throw new InvalidOperationException("Tickets cannot be returned after the screening has started.");
        if (Status != ScreeningStatus.SalesOpen)
            throw new InvalidOperationException("Ticket sales are not open.");

        var ticket = _tickets.FirstOrDefault(t => t.Seat == seat)
            ?? throw new InvalidOperationException($"Seat ({seat}) is not booked.");

        _tickets.Remove(ticket);
    }

    public void Start()
    {
        if (Status != ScreeningStatus.SalesOpen)
            throw new InvalidOperationException($"Cannot start a screening in status {Status}.");

        Status = ScreeningStatus.Started;
    }

    public void Finish()
    {
        if (Status != ScreeningStatus.Started)
            throw new InvalidOperationException($"Cannot finish a screening in status {Status}.");

        Status = ScreeningStatus.Finished;
    }

    public void Cancel()
    {
        if (Status is not (ScreeningStatus.Scheduled or ScreeningStatus.SalesOpen))
            throw new InvalidOperationException($"Cannot cancel a screening in status {Status}.");

        Status = ScreeningStatus.Cancelled;
    }

    public string GetScreeningStatusDescription() => Status switch
    {
        ScreeningStatus.Scheduled => "Screening is scheduled, ticket sales have not started yet",
        ScreeningStatus.SalesOpen => "Ticket sales are open",
        ScreeningStatus.Started => "Screening is in progress",
        ScreeningStatus.Finished => "Screening has finished",
        ScreeningStatus.Cancelled => "Screening was cancelled",
        _ => "Unknown status"
    };

    public string GetAvailabilityDescription() => this switch
    {
        { Status: ScreeningStatus.SalesOpen, AvailableSeatsCount: 0 } => "Sold out",
        { Status: ScreeningStatus.SalesOpen, AvailableSeatsCount: 1 } => "1 seat available",
        { Status: ScreeningStatus.SalesOpen, AvailableSeatsCount: var free } => $"{free} seats available",
        _ => "Ticket sales are closed"
    };

    public override string ToString() =>
        $"{Movie.Title} | {Hall.Name} | {StartTime:yyyy-MM-dd HH:mm} | {Status}";
}
