using CinemaBooking.Domain.Entities;
using CinemaBooking.Domain.Pricing;
using CinemaBooking.Domain.ValueObjects;

namespace CinemaBooking.App.Data;

public static class CinemaTestData
{
    private static readonly DateTime BaseDate = new(2026, 12, 10);

    public static IReadOnlyList<Movie> CreateMovies() =>
    [
        new Movie { Title = "Interstellar", Duration = TimeSpan.FromMinutes(169), Description = "A journey through a wormhole to save humanity." },
        new Movie { Title = "The Matrix", Duration = TimeSpan.FromMinutes(136), Description = "A hacker discovers the true nature of reality." },
        new Movie { Title = "Inside Out 2", Duration = TimeSpan.FromMinutes(96) },
        new Movie { Title = "Shorts Collection", Duration = TimeSpan.FromMinutes(78) },
        new Movie { Title = "Dune: Part Two", Duration = TimeSpan.FromMinutes(166), Description = "Paul Atreides unites with the Fremen." },
        new Movie { Title = "Oppenheimer", Duration = TimeSpan.FromMinutes(180) },
        new Movie { Title = "Paddington 2", Duration = TimeSpan.FromMinutes(103) },
        new Movie { Title = "La La Land", Duration = TimeSpan.FromMinutes(128) }
    ];

    public static IReadOnlyList<Hall> CreateHalls() =>
    [
        new Hall("Hall 1", rows: 5, seatsPerRow: 8),
        new Hall("Hall 2", rows: 4, seatsPerRow: 6),
        new Hall("IMAX", rows: 6, seatsPerRow: 10),
        new Hall("Mini", rows: 2, seatsPerRow: 5)
    ];

    public static IReadOnlyList<Screening> CreateScreenings(IReadOnlyList<Movie> movies, IReadOnlyList<Hall> halls)
    {
        (int Movie, int Hall, int Day, int Hour, decimal Price, double Fill, ScreeningStatus Status)[] seeds =
        [
            (0, 2, 0, 19, 250m, 0.90, ScreeningStatus.SalesOpen),
            (0, 0, 1, 18, 200m, 0.55, ScreeningStatus.SalesOpen),
            (1, 0, 0, 17, 180m, 0.85, ScreeningStatus.SalesOpen),
            (1, 1, 1, 20, 160m, 0.30, ScreeningStatus.SalesOpen),
            (2, 1, 0, 12, 140m, 1.00, ScreeningStatus.SalesOpen),
            (2, 3, 1, 11, 120m, 1.00, ScreeningStatus.SalesOpen),
            (3, 3, 2, 15, 100m, 0.40, ScreeningStatus.SalesOpen),
            (4, 2, 1, 19, 260m, 0.70, ScreeningStatus.SalesOpen),
            (4, 0, 2, 20, 210m, 0.95, ScreeningStatus.SalesOpen),
            (5, 2, 2, 18, 250m, 0.45, ScreeningStatus.SalesOpen),
            (5, 0, 3, 19, 200m, 0.20, ScreeningStatus.SalesOpen),
            (6, 1, 2, 13, 130m, 0.60, ScreeningStatus.SalesOpen),
            (7, 0, 3, 21, 170m, 0.00, ScreeningStatus.Scheduled),
            (7, 1, 4, 20, 150m, 0.00, ScreeningStatus.Scheduled),
            (0, 0, -3, 19, 190m, 0.75, ScreeningStatus.Finished),
            (1, 2, -2, 20, 240m, 0.80, ScreeningStatus.Finished),
            (6, 1, -1, 12, 125m, 0.90, ScreeningStatus.Finished),
            (4, 0, 0, 16, 200m, 0.60, ScreeningStatus.Started),
            (3, 3, 3, 10, 100m, 0.00, ScreeningStatus.Cancelled),
            (5, 1, 4, 19, 170m, 0.00, ScreeningStatus.Cancelled)
        ];

        return seeds
            .Select(seed => Build(
                movies[seed.Movie],
                halls[seed.Hall],
                BaseDate.AddDays(seed.Day).AddHours(seed.Hour),
                seed.Price,
                seed.Fill,
                seed.Status))
            .ToList();
    }

    private static Screening Build(Movie movie, Hall hall, DateTime startTime, decimal price, double fill, ScreeningStatus finalStatus)
    {
        var screening = new Screening(movie, hall, startTime, price);

        switch (finalStatus)
        {
            case ScreeningStatus.Scheduled:
                return screening;
            case ScreeningStatus.Cancelled:
                screening.Cancel();
                return screening;
        }

        screening.OpenSales();
        SellTickets(screening, fill);

        if (finalStatus is ScreeningStatus.Started or ScreeningStatus.Finished)
            screening.Start();
        if (finalStatus == ScreeningStatus.Finished)
            screening.Finish();

        return screening;
    }

    private static void SellTickets(Screening screening, double fill)
    {
        var regular = new RegularPricingStrategy();
        var student = new StudentPricingStrategy();
        var hall = screening.Hall;
        var ticketsToSell = (int)Math.Round(hall.Capacity * fill);
        var sold = 0;

        for (var row = 1; row <= hall.Rows && sold < ticketsToSell; row++)
        {
            for (var number = 1; number <= hall.SeatsPerRow && sold < ticketsToSell; number++)
            {
                ITicketPricingStrategy pricing = sold % 3 == 0 ? student : regular;
                screening.ReserveSeat(new Seat(row, number), pricing);
                sold++;
            }
        }
    }
}
