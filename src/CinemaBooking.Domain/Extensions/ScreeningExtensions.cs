using CinemaBooking.Domain.Entities;
using CinemaBooking.Domain.Rules;

namespace CinemaBooking.Domain.Extensions;

public static class ScreeningExtensions
{
    public static bool IsAlmostFull(this Screening screening)
    {
        ArgumentNullException.ThrowIfNull(screening);
        return ScreeningRules.AlmostFull(screening);
    }

    public static string GetSummary(this Screening screening)
    {
        ArgumentNullException.ThrowIfNull(screening);

        return $"{screening.Movie.Title} | {screening.Hall.Name} | {screening.StartTime:yyyy-MM-dd HH:mm} | " +
               $"{screening.Status} | {screening.Tickets.Count}/{screening.Hall.Capacity} seats | " +
               $"{screening.Revenue:0.00} UAH";
    }

    extension(Screening screening)
    {
        public decimal AverageTicketPrice =>
            screening.Tickets.Count == 0 ? 0m : screening.Revenue / screening.Tickets.Count;
    }
}
