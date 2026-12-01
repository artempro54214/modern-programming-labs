namespace CinemaBooking.Domain.ValueObjects;

/// <summary>
/// Місце в залі: ряд і номер у ряду (нумерація з 1).
/// Це record struct, тому два місця з однаковими значеннями вважаються рівними.
/// </summary>
public readonly record struct Seat(int Row, int Number)
{
    public override string ToString() => $"Row {Row}, Seat {Number}";
}
