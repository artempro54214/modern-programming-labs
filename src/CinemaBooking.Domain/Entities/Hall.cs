using CinemaBooking.Domain.ValueObjects;

namespace CinemaBooking.Domain.Entities;

/// <summary>Кінозал із прямокутною схемою місць (ряди × місця в ряду).</summary>
public class Hall
{
    public string Name { get; }
    public int Rows { get; }
    public int SeatsPerRow { get; }
    public int Capacity => Rows * SeatsPerRow;

    public Hall(string name, int rows, int seatsPerRow)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Hall name cannot be empty.", nameof(name));
        if (rows <= 0)
            throw new ArgumentOutOfRangeException(nameof(rows), "Rows must be greater than zero.");
        if (seatsPerRow <= 0)
            throw new ArgumentOutOfRangeException(nameof(seatsPerRow), "Seats per row must be greater than zero.");

        Name = name.Trim();
        Rows = rows;
        SeatsPerRow = seatsPerRow;
    }

    /// <summary>Чи існує таке місце в цьому залі.</summary>
    public bool HasSeat(Seat seat)
    {
        ArgumentNullException.ThrowIfNull(seat);
        return seat.Row >= 1 && seat.Row <= Rows &&
        seat.Number >= 1 && seat.Number <= SeatsPerRow;
    }

    public override string ToString() => $"{Name} ({Rows}x{SeatsPerRow}, {Capacity} seats)";
}
