using CinemaBooking.Domain.Entities;

namespace CinemaBooking.Domain.Rules;

public static class ScreeningRules
{
    public const double AlmostFullThreshold = 0.8;

    public static readonly Predicate<Screening> AlmostFull =
        screening => screening.OccupancyRate >= AlmostFullThreshold;
}
