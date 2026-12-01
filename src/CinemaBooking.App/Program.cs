using CinemaBooking.Domain.Entities;
using CinemaBooking.Domain.Pricing;
using CinemaBooking.Domain.ValueObjects;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== Lab 2: Cinema Booking (OOP) ===\n");

// 1. Створюємо об'єкти предметної області (composition: Screening HAS Movie, Hall, Tickets)
var movie = new Movie
{
    Title = "Interstellar",
    Duration = TimeSpan.FromMinutes(169),
    Description = "A team of explorers travels through a wormhole in search of a new home for humanity."
};
var hall = new Hall("Hall 1", rows: 5, seatsPerRow: 8);
var screening = new Screening(movie, hall, new DateTime(2026, 12, 10, 19, 30, 0), basePrice: 200m);

screening.OpenSales();

Console.WriteLine($"Screening: {screening}");
Console.WriteLine($"Hall: {hall}\n");

// 2. Поліморфізм: змінна має тип інтерфейсу, а реалізація різна
Console.WriteLine("--- Polymorphism: different pricing strategies ---");
ITicketPricingStrategy[] strategies = [new RegularPricingStrategy(), new StudentPricingStrategy()];

var seatNumber = 1;
foreach (ITicketPricingStrategy pricing in strategies)
{
    var ticket = screening.ReserveSeat(new Seat(1, seatNumber++), pricing);
    Console.WriteLine($"{pricing.Name,-8} -> {ticket}");
}

// 3. Правило: одне місце не можна продати двічі
Console.WriteLine("\n--- Validation: double booking ---");
Try(() => screening.ReserveSeat(new Seat(1, 1), new RegularPricingStrategy()));

// 4. Правило: місця поза залом не існують
Console.WriteLine("\n--- Validation: seat outside the hall ---");
Try(() => screening.ReserveSeat(new Seat(10, 1), new RegularPricingStrategy()));

// 5. Скасування до початку сеансу дозволене
Console.WriteLine("\n--- Cancel reservation before start ---");
screening.CancelReservation(new Seat(1, 2));
Console.WriteLine($"Seat (1,2) released. Booked tickets: {screening.Tickets.Count}, free seats: {screening.AvailableSeatsCount}");

// 6. Після початку сеансу квитки не повертаються і нові не продаються
Console.WriteLine("\n--- Rules after the screening starts ---");
screening.Start();
Console.WriteLine($"Status: {screening.Status}");
Try(() => screening.CancelReservation(new Seat(1, 1)));
Try(() => screening.ReserveSeat(new Seat(2, 1), new StudentPricingStrategy()));

screening.Finish();
Console.WriteLine($"\nStatus: {screening.Status}");
Console.WriteLine($"Total revenue: {screening.Tickets.Sum(t => t.Price):0.00} UAH");

// Допоміжний метод: виконує дію й показує, що модель заборонила некоректну операцію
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
