using CinemaBooking.App.Input;
using CinemaBooking.Domain.Entities;
using CinemaBooking.Domain.Exceptions;
using CinemaBooking.Domain.Pricing;
using CinemaBooking.Domain.Services;
using CinemaBooking.Domain.ValueObjects;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== Lab 6: Validation and Exceptions (Cinema Booking) ===\n");

Action<string> logger = message => Console.WriteLine($"   [{DateTime.Now:HH:mm:ss}] {message}");

var booking = new BookingService(logger);
var eventsRaised = 0;
booking.TicketPurchased += (_, _) => eventsRaised++;

var movie = new Movie { Title = "Interstellar", Duration = TimeSpan.FromMinutes(169) };
var hall = new Hall("Demo Hall", rows: 3, seatsPerRow: 4);
var screening = new Screening(movie, hall, new DateTime(2026, 12, 12, 20, 0, 0), basePrice: 200m);
booking.OpenSales(screening);
Console.WriteLine();

Console.WriteLine("--- Scripted operations: one valid, several invalid ---\n");

Execute(screening, "BuyTicket(row = 1, seat = 1)  [valid]",
    () => booking.BuyTicket(screening, new Seat(1, 1), PricingModifiers.Regular));

Execute(screening, "BuyTicket(row = 1, seat = 1)  [seat is already booked]",
    () => booking.BuyTicket(screening, new Seat(1, 1), PricingModifiers.Student));

Execute(screening, "BuyTicket(row = -1, seat = 2)  [negative row]",
    () => booking.BuyTicket(screening, new Seat(-1, 2), PricingModifiers.Regular));

Execute(screening, "BuyTicket(row = 9, seat = 1)  [seat does not exist in the hall]",
    () => booking.BuyTicket(screening, new Seat(9, 1), PricingModifiers.Regular));

Execute(screening, "BuyTicket(row = 2, seat = 2) with a price modifier that returns 0  [invalid price]",
    () => booking.BuyTicket(screening, new Seat(2, 2), price => 0m));

Execute(screening, "Create Movie with an empty title  [empty value]",
    () => _ = new Movie { Title = "   ", Duration = TimeSpan.FromMinutes(90) });

Execute(screening, "StartScreening()  [valid]",
    () => booking.StartScreening(screening));

Execute(screening, "BuyTicket(row = 2, seat = 3)  [sale after the screening has started]",
    () => booking.BuyTicket(screening, new Seat(2, 3), PricingModifiers.Regular));

Execute(screening, "ReturnTicket(row = 1, seat = 1)  [return after the screening has started]",
    () => booking.ReturnTicket(screening, new Seat(1, 1)));

Console.WriteLine("--- TryParse: parsing text input without exceptions ---\n");
(string? Row, string? Seat)[] inputs = [("2", "3"), ("abc", "3"), ("2", ""), ("-1", "2"), ("2.5", "1")];
foreach (var (rowText, seatText) in inputs)
{
    var parsed = InputParser.TryParseSeat(rowText, seatText, out var parsedSeat, out var error);
    Console.WriteLine($"Input row='{rowText}', seat='{seatText}' -> {(parsed ? $"OK: {parsedSeat}" : $"Error: {error}")}");
}

Console.WriteLine("\n--- Interactive booking (hall 2x3, press Enter on an empty row to exit) ---\n");
var live = new Screening(movie, new Hall("Live Hall", rows: 2, seatsPerRow: 3), new DateTime(2026, 12, 13, 18, 0, 0), basePrice: 150m);
booking.OpenSales(live);
Console.WriteLine();

while (true)
{
    Console.Write("Row: ");
    var rowInput = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(rowInput))
        break;

    Console.Write("Seat: ");
    var seatInput = Console.ReadLine();

    if (!InputParser.TryParseSeat(rowInput, seatInput, out var seat, out var parseError))
    {
        Console.WriteLine($"Input error: {parseError}\n");
        continue;
    }

    Execute(live, $"BuyTicket(row = {seat.Row}, seat = {seat.Number})",
        () => booking.BuyTicket(live, seat, PricingModifiers.Regular));
}

Console.WriteLine("Goodbye.");

void Execute(Screening target, string operation, Action action)
{
    Console.WriteLine($"Operation: {operation}");
    var freeSeatsBefore = target.AvailableSeatsCount;
    var eventsBefore = eventsRaised;

    try
    {
        action();
        Console.WriteLine("Result: success");
    }
    catch (DomainRuleViolationException ex)
    {
        Console.WriteLine($"Error ({ex.GetType().Name}, rule {ex.RuleName}): {ex.Message}");
    }
    catch (ArgumentOutOfRangeException ex)
    {
        Console.WriteLine($"Error ({ex.GetType().Name}): {ex.Message}");
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"Error ({ex.GetType().Name}): {ex.Message}");
    }
    catch (InvalidOperationException ex)
    {
        Console.WriteLine($"Error ({ex.GetType().Name}): {ex.Message}");
    }
    finally
    {
        Console.WriteLine($"Screening status: {target.Status}");
        Console.WriteLine($"Free seats: {freeSeatsBefore} -> {target.AvailableSeatsCount}");
        Console.WriteLine($"TicketPurchased raised: {eventsRaised - eventsBefore} time(s)\n");
    }
}
