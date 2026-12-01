using CinemaBooking.Domain.Entities;
using CinemaBooking.Domain.ValueObjects;

namespace CinemaBooking.Domain.Statistics;

public record MovieSales(string MovieTitle, int TicketsSold);

public record SeatSales(Seat Seat, int TimesSold);

public static class ScreeningStatistics
{
    public static IReadOnlyList<Screening> GetScreeningsWithOpenSales(IEnumerable<Screening> screenings) =>
        screenings
            .Where(s => s.Status == ScreeningStatus.SalesOpen)
            .ToList();

    public static IReadOnlyList<Screening> GetTopByRevenue(IEnumerable<Screening> screenings, int count = 5) =>
        screenings
            .OrderByDescending(s => s.Revenue)
            .Take(count)
            .ToList();

    public static decimal GetTotalRevenue(IEnumerable<Screening> screenings) =>
        screenings.Sum(s => s.Revenue);

    public static decimal GetAverageTicketPrice(IEnumerable<Screening> screenings)
    {
        var prices = screenings
            .SelectMany(s => s.Tickets)
            .Select(t => t.Price)
            .ToList();

        return prices.Count == 0 ? 0m : prices.Average();
    }

    public static IReadOnlyList<MovieSales> GetTicketsCountByMovie(IEnumerable<Screening> screenings) =>
        screenings
            .GroupBy(s => s.Movie)
            .Select(group => new MovieSales(group.Key.Title, group.Sum(s => s.Tickets.Count)))
            .OrderByDescending(sales => sales.TicketsSold)
            .ThenBy(sales => sales.MovieTitle)
            .ToList();

    public static IReadOnlyList<Seat> GetSoldSeats(IEnumerable<Screening> screenings) =>
        screenings
            .SelectMany(s => s.Tickets)
            .Select(t => t.Seat)
            .ToList();

    public static IReadOnlyList<MovieSales> GetTopMoviesByTickets(IEnumerable<Screening> screenings, int count = 3) =>
        GetTicketsCountByMovie(screenings)
            .Take(count)
            .ToList();

    public static IReadOnlyList<Screening> GetScreeningsWithOccupancyAbove(IEnumerable<Screening> screenings, double rate = 0.8) =>
        screenings
            .Where(s => s.OccupancyRate > rate)
            .OrderByDescending(s => s.OccupancyRate)
            .ToList();

    public static bool HasSoldOutScreening(IEnumerable<Screening> screenings) =>
        screenings.Any(s => s.IsSoldOut);

    public static bool AllCancelledScreeningsHaveNoTickets(IEnumerable<Screening> screenings) =>
        screenings
            .Where(s => s.Status == ScreeningStatus.Cancelled)
            .All(s => s.Tickets.Count == 0);

    public static Dictionary<string, int> GetTicketsSoldByMovieTitle(IEnumerable<Screening> screenings) =>
        GetTicketsCountByMovie(screenings)
            .ToDictionary(sales => sales.MovieTitle, sales => sales.TicketsSold);

    public static IReadOnlyList<SeatSales> GetMostPopularSeats(IEnumerable<Screening> screenings, int count = 3) =>
        GetSoldSeats(screenings)
            .GroupBy(seat => seat)
            .Select(group => new SeatSales(group.Key, group.Count()))
            .OrderByDescending(sales => sales.TimesSold)
            .ThenBy(sales => sales.Seat.Row)
            .ThenBy(sales => sales.Seat.Number)
            .Take(count)
            .ToList();
}
