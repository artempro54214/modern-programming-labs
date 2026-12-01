namespace CinemaBooking.Domain.ValueObjects;

public record Seat(int Row, int Number)
{
    public override string ToString() => $"Row {Row}, Seat {Number}";
}
