namespace Cinema.Shared.Dtos.Dashboard
{
    public sealed record TopMovieResponse(
        Guid MovieId,
        string Title,
        int TicketsSold,
        decimal Revenue);
}