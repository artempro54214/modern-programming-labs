using CinemaBooking.Domain.Events;

namespace CinemaBooking.Domain.Services;

public class ReceiptService
{
    private readonly Action<string> _output;
    private readonly List<string> _receipts = [];

    public IReadOnlyList<string> Receipts => _receipts;

    public ReceiptService(Action<string> output)
    {
        ArgumentNullException.ThrowIfNull(output);
        _output = output;
    }

    public void Handle(object? sender, TicketPurchasedEventArgs e)
    {
        var receipt =
            $"RECEIPT #{_receipts.Count + 1:D4} | {e.Screening.Movie.Title} | " +
            $"{e.Screening.StartTime:yyyy-MM-dd HH:mm} | {e.Ticket.Seat} | {e.Ticket.Price:0.00} UAH";

        _receipts.Add(receipt);
        _output(receipt);
    }
}
