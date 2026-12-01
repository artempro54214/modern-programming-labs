using CinemaBooking.Domain.Entities;
using CinemaBooking.Domain.Pricing;
using CinemaBooking.Domain.ValueObjects;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== Lab 3: Modern C# (Cinema Booking) ===\n");

var movie = new Movie
{
    Title = "Interstellar",
    Duration = TimeSpan.FromMinutes(169),
    Description = "A team of explorers travels through a wormhole in search of a new home for humanity."
};
var shortMovie = new Movie { Title = "Short Film", Duration = TimeSpan.FromMinutes(45) };

Console.WriteLine("--- Movies: required, init, nullable Description, relational patterns ---");
foreach (var m in new[] { movie, shortMovie })
{
    Console.WriteLine($"{m} -> category: {m.GetCategory()}");
    Console.WriteLine($"  Description: {m.Description ?? "(no description)"}");
}

Console.WriteLine("\n--- Seat is a record: value equality ---");
var seatA = new Seat(1, 1);
var seatB = new Seat(1, 1);
Console.WriteLine($"{seatA} == {seatB}: {seatA == seatB}");
Console.WriteLine($"ReferenceEquals: {ReferenceEquals(seatA, seatB)}");

var hall = new Hall("Hall 1", rows: 5, seatsPerRow: 8);
var screening = new Screening(movie, hall, new DateTime(2026, 12, 10, 19, 30, 0), basePrice: 200m);

Console.WriteLine("\n--- Screening status: switch expression ---");
PrintStatus(screening);
screening.OpenSales();
PrintStatus(screening);

screening.ReserveSeat(new Seat(1, 1), new RegularPricingStrategy());
screening.ReserveSeat(new Seat(1, 2), new StudentPricingStrategy());
Console.WriteLine($"Availability: {screening.GetAvailabilityDescription()}");

screening.Start();
PrintStatus(screening);
screening.Finish();
PrintStatus(screening);

Console.WriteLine("\n--- Sold out: property pattern ---");
var smallHall = new Hall("Hall 2", rows: 1, seatsPerRow: 2);
var smallScreening = new Screening(shortMovie, smallHall, new DateTime(2026, 12, 11, 12, 0, 0), basePrice: 100m);
smallScreening.OpenSales();
var pricing = new RegularPricingStrategy();
smallScreening.ReserveSeat(new Seat(1, 1), pricing);
Console.WriteLine($"Availability: {smallScreening.GetAvailabilityDescription()} (IsSoldOut: {smallScreening.IsSoldOut})");
smallScreening.ReserveSeat(new Seat(1, 2), pricing);
Console.WriteLine($"Availability: {smallScreening.GetAvailabilityDescription()} (IsSoldOut: {smallScreening.IsSoldOut})");

Console.WriteLine("\n--- Cancelled screening ---");
var cancelled = new Screening(movie, hall, new DateTime(2026, 12, 12, 20, 0, 0), basePrice: 180m);
cancelled.OpenSales();
cancelled.Cancel();
PrintStatus(cancelled);
Console.WriteLine($"Availability: {cancelled.GetAvailabilityDescription()}");
Try(() => cancelled.ReserveSeat(new Seat(1, 1), pricing));

static void PrintStatus(Screening screening) =>
    Console.WriteLine($"{screening.Status,-10} -> {screening.GetScreeningStatusDescription()}");

static void Try(Action action)
{
    try
    {
        action();
        Console.WriteLine("Unexpected: operation was allowed.");
    }
    catch (Exception ex) when (ex is InvalidOperationException or ArgumentException)
    {
        Console.WriteLine($"Rejected: {ex.Message}");
    }
}
