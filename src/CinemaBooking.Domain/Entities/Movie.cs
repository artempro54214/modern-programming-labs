namespace CinemaBooking.Domain.Entities;

public class Movie
{
    private string _title = string.Empty;
    private TimeSpan _duration;

    public Guid Id { get; } = Guid.NewGuid();

    public required string Title
    {
        get => _title;
        init
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Movie title cannot be empty.", nameof(value));

            _title = value.Trim();
        }
    }

    public required TimeSpan Duration
    {
        get => _duration;
        init
        {
            if (value <= TimeSpan.Zero)
                throw new ArgumentOutOfRangeException(nameof(value), "Movie duration must be positive.");

            _duration = value;
        }
    }

    public string? Description { get; init; }

    public MovieCategory GetCategory() => Duration.TotalMinutes switch
    {
        < 90 => MovieCategory.Short,
        <= 150 => MovieCategory.Standard,
        _ => MovieCategory.Long
    };

    public override string ToString() => $"{Title} ({Duration.TotalMinutes:0} min)";
}
