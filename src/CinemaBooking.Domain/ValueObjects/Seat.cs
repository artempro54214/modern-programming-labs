namespace CinemaBooking.Domain.ValueObjects;

public record Seat(int Row, int Number)
{
    public int Row { get; } = Row > 0
        ? Row
        : throw new ArgumentOutOfRangeException(nameof(Row), "Row number must be greater than zero.");

    public int Number { get; } = Number > 0
        ? Number
        : throw new ArgumentOutOfRangeException(nameof(Number), "Seat number must be greater than zero.");

    public override string ToString() => $"Row {Row}, Seat {Number}";
}
