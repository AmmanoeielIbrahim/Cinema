namespace Cinema.Shared.Dtos.Mails
{
    public sealed record TicketsMail(
        string FullName,
        string MovieTitle,
        string HallName,
        string Showtime,
        IReadOnlyCollection<string> Seats,
        string BookingReference);
}