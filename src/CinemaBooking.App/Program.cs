using CinemaBooking.App.Data;
using CinemaBooking.Domain.Entities;
using CinemaBooking.Domain.Repositories;
using CinemaBooking.Domain.Statistics;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== Lab 4: Collections, Generics and LINQ (Cinema Booking) ===\n");

var movies = new InMemoryRepository<Movie>();
foreach (var movie in CinemaTestData.CreateMovies())
    movies.Add(movie);

var screenings = new InMemoryRepository<Screening>();
foreach (var screening in CinemaTestData.CreateScreenings(movies.GetAll().ToList(), CinemaTestData.CreateHalls()))
    screenings.Add(screening);

Console.WriteLine($"Movies in repository: {movies.Count}");
Console.WriteLine($"Screenings in repository: {screenings.Count}");

var all = screenings.GetAll();

Console.WriteLine("\n1. Screenings with open ticket sales (Where):");
foreach (var screening in ScreeningStatistics.GetScreeningsWithOpenSales(all))
    Console.WriteLine($"   {Describe(screening)}");

Console.WriteLine("\n2. Top 5 screenings by revenue (OrderByDescending + Take):");
foreach (var screening in ScreeningStatistics.GetTopByRevenue(all, 5))
    Console.WriteLine($"   {Describe(screening)}");

Console.WriteLine($"\n3. Total revenue (Sum): {ScreeningStatistics.GetTotalRevenue(all):0.00} UAH");

Console.WriteLine($"\n4. Average ticket price (SelectMany + Average): {ScreeningStatistics.GetAverageTicketPrice(all):0.00} UAH");

Console.WriteLine("\n5. Tickets count per movie (GroupBy):");
foreach (var sales in ScreeningStatistics.GetTicketsCountByMovie(all))
    Console.WriteLine($"   {sales.MovieTitle,-18} {sales.TicketsSold,4}");

var soldSeats = ScreeningStatistics.GetSoldSeats(all);
Console.WriteLine($"\n6. All sold seats (SelectMany): {soldSeats.Count} seats, first five: {string.Join("; ", soldSeats.Take(5))}");
Console.WriteLine("   Most frequently sold seats (GroupBy on record Seat):");
foreach (var seatSales in ScreeningStatistics.GetMostPopularSeats(all))
    Console.WriteLine($"   {seatSales.Seat} sold {seatSales.TimesSold} times");

Console.WriteLine("\n7. Top 3 movies by tickets sold:");
foreach (var sales in ScreeningStatistics.GetTopMoviesByTickets(all, 3))
    Console.WriteLine($"   {sales.MovieTitle,-18} {sales.TicketsSold,4}");

Console.WriteLine("\n8. Screenings with occupancy above 80% (Where + OrderByDescending):");
foreach (var screening in ScreeningStatistics.GetScreeningsWithOccupancyAbove(all, 0.8))
    Console.WriteLine($"   {Describe(screening)} | {screening.OccupancyRate:P0}");

Console.WriteLine($"\n9. Is there a sold-out screening? (Any): {ScreeningStatistics.HasSoldOutScreening(all)}");
Console.WriteLine($"   Do all cancelled screenings have no tickets? (All): {ScreeningStatistics.AllCancelledScreeningsHaveNoTickets(all)}");

Console.WriteLine("\n10. Dictionary MovieTitle -> TicketsSold (ToDictionary):");
var ticketsByTitle = ScreeningStatistics.GetTicketsSoldByMovieTitle(all);
foreach (var (title, count) in ticketsByTitle)
    Console.WriteLine($"   [{title}] = {count}");
Console.WriteLine($"   Tickets for 'Dune: Part Two': {ticketsByTitle["Dune: Part Two"]}");

Console.WriteLine("\n--- Repository.Remove ---");
var cancelled = all.First(s => s.Status == ScreeningStatus.Cancelled);
Console.WriteLine($"Before: {screenings.Count} screenings");
Console.WriteLine($"Removed '{cancelled.Movie.Title}' (cancelled): {screenings.Remove(cancelled)}");
Console.WriteLine($"After: {screenings.Count} screenings");

Console.WriteLine("\n--- Deferred execution ---");
var openNow = screenings.GetAll().Where(s => s.Status == ScreeningStatus.SalesOpen);
Console.WriteLine($"Open screenings when the query was created: {openNow.Count()}");
var extra = new Screening(movies.GetAll().First(), new Hall("Pop-up", rows: 3, seatsPerRow: 4), new DateTime(2026, 12, 20, 18, 0, 0), basePrice: 150m);
extra.OpenSales();
screenings.Add(extra);
Console.WriteLine($"Open screenings after adding one more: {openNow.Count()}");

static string Describe(Screening screening) =>
    $"{screening.Movie.Title,-18} | {screening.Hall.Name,-6} | {screening.StartTime:MM-dd HH:mm} | {screening.Status,-9} | {screening.Tickets.Count,2}/{screening.Hall.Capacity,-2} | {screening.Revenue,8:0.00} UAH";
