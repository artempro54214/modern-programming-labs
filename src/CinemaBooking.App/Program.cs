using CinemaBooking.App.Data;
using CinemaBooking.Domain.Entities;
using CinemaBooking.Domain.Extensions;
using CinemaBooking.Domain.Pricing;
using CinemaBooking.Domain.Rules;
using CinemaBooking.Domain.Services;
using CinemaBooking.Domain.ValueObjects;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== Lab 5: Delegates, Lambda, Events and Extensions (Cinema Booking) ===\n");

Action<string> logger = message => Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {message}");

Console.WriteLine("--- Func<decimal, decimal>: pricing modifiers for base price 200 ---");
var modifiers = new Dictionary<string, Func<decimal, decimal>>
{
    ["Regular"] = PricingModifiers.Regular,
    ["Student"] = PricingModifiers.Student,
    ["Weekend"] = PricingModifiers.Weekend,
    ["Student + Weekend"] = PricingModifiers.Combine(PricingModifiers.Student, PricingModifiers.Weekend)
};
foreach (var (name, modifier) in modifiers)
    Console.WriteLine($"{name,-18} {modifier(200m),7:0.00} UAH");

var booking = new BookingService(logger);
var receipts = new ReceiptService(receipt => Console.WriteLine($"   {receipt}"));
var statistics = new StatisticsService();

booking.TicketPurchased += receipts.Handle;
booking.TicketPurchased += statistics.Handle;

var movie = new Movie { Title = "Interstellar", Duration = TimeSpan.FromMinutes(169) };
var hall = new Hall("Demo Hall", rows: 2, seatsPerRow: 4);
var screening = new Screening(movie, hall, new DateTime(2026, 12, 12, 20, 0, 0), basePrice: 200m);

Console.WriteLine("\n--- Action<string> logger inside domain operations ---");
booking.OpenSales(screening);

Console.WriteLine("\n--- A lambda that returns an invalid price is rejected, no event is raised ---");
Try(() => booking.BuyTicket(screening, new Seat(1, 1), price => 0m));
Console.WriteLine($"Receipts so far: {receipts.Receipts.Count}");

Console.WriteLine("\n--- Event TicketPurchased: two subscribers (ReceiptService, StatisticsService) ---");
(Seat Seat, Func<decimal, decimal> Modifier)[] purchases =
[
    (new Seat(1, 1), PricingModifiers.Regular),
    (new Seat(1, 2), PricingModifiers.Student),
    (new Seat(1, 3), PricingModifiers.Weekend),
    (new Seat(1, 4), modifiers["Student + Weekend"]),
    (new Seat(2, 1), price => price - 20m),
    (new Seat(2, 2), PricingModifiers.Student),
    (new Seat(2, 3), PricingModifiers.Regular)
];

foreach (var (seat, modifier) in purchases)
{
    booking.BuyTicket(screening, seat, modifier);
    Console.WriteLine($"   almost full: {screening.IsAlmostFull(),-5} ({screening.OccupancyRate:P1})");
}

Console.WriteLine("\n--- StatisticsService after 7 tickets ---");
Console.WriteLine($"Tickets sold: {statistics.TicketsSold}, revenue: {statistics.Revenue:0.00} UAH");
foreach (var (title, count) in statistics.TicketsByMovie)
    Console.WriteLine($"   {title}: {count}");

Console.WriteLine("\n--- Unsubscribe with -= ---");
booking.TicketPurchased -= statistics.Handle;
booking.BuyTicket(screening, new Seat(2, 4), PricingModifiers.Regular);
Console.WriteLine($"Receipts: {receipts.Receipts.Count}, statistics tickets: {statistics.TicketsSold} (statistics no longer notified)");

Console.WriteLine("\n--- Extension methods and extension block ---");
Console.WriteLine(screening.GetSummary());
Console.WriteLine($"Average ticket price (C# 14 extension property): {screening.AverageTicketPrice:0.00} UAH");

Console.WriteLine("\n--- Lifecycle operations with logger ---");
booking.ReturnTicket(screening, new Seat(2, 4));
booking.StartScreening(screening);
Try(() => booking.ReturnTicket(screening, new Seat(2, 3)));
booking.FinishScreening(screening);

Console.WriteLine("\n--- Predicate<Screening>: List.FindAll with the lab 4 test data ---");
var allScreenings = CinemaTestData.CreateScreenings(CinemaTestData.CreateMovies(), CinemaTestData.CreateHalls()).ToList();
var almostFull = allScreenings.FindAll(ScreeningRules.AlmostFull);
Console.WriteLine($"Almost full: {almostFull.Count} of {allScreenings.Count}");
foreach (var item in almostFull)
    Console.WriteLine($"   {item.GetSummary()}");
Console.WriteLine($"Same count via LINQ and extension method: {allScreenings.Count(s => s.IsAlmostFull())}");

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
