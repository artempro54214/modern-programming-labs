using System.Diagnostics.CodeAnalysis;
using CinemaBooking.Domain.ValueObjects;

namespace CinemaBooking.App.Input;

public static class InputParser
{
    public static bool TryParseSeat(string? rowText, string? numberText, [NotNullWhen(true)] out Seat? seat, out string error)
    {
        seat = null;

        if (!int.TryParse(rowText, out var row))
        {
            error = $"'{rowText}' is not a valid row number. Enter an integer.";
            return false;
        }

        if (!int.TryParse(numberText, out var number))
        {
            error = $"'{numberText}' is not a valid seat number. Enter an integer.";
            return false;
        }

        if (row <= 0 || number <= 0)
        {
            error = "Row and seat numbers must be greater than zero.";
            return false;
        }

        seat = new Seat(row, number);
        error = string.Empty;
        return true;
    }
}
