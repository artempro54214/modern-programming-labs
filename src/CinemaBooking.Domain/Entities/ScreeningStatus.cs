namespace CinemaBooking.Domain.Entities;

/// <summary>Життєвий цикл сеансу: Scheduled → InProgress → Finished.</summary>
public enum ScreeningStatus
{
    Scheduled,
    InProgress,
    Finished
}
