namespace CinemaBooking.Domain.Entities;

/// <summary>Фільм, який показують у кінотеатрі.</summary>
public class Movie
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Title { get; }
    public TimeSpan Duration { get; }

    public Movie(string title, TimeSpan duration)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Movie title cannot be empty.", nameof(title));
        if (duration <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(duration), "Movie duration must be positive.");

        Title = title.Trim();
        Duration = duration;
    }

    public override string ToString() => $"{Title} ({Duration.TotalMinutes:0} min)";
}
