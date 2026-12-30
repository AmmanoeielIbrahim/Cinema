namespace Cinema.Shared.Dtos.Mails
{
    public sealed record RefundMail(
        string FullName,
        string MovieTitle,
        string HallName,
        string Showtime,
        IReadOnlyCollection<string> Seats,
        decimal OriginalAmount,
        int DeductionPercent,
        decimal RefundAmount,
        string RefundCode);
}