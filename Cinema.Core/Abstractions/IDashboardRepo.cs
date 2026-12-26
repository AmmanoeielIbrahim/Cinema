namespace Cinema.Core.Abstractions
{
    public interface IDashboardRepo
    {
        Task<int?> GetTicketsSoldByMovieAsync(Guid movieId, DateTime? startDate, DateTime? endDate, CancellationToken cancellationToken = default);

        Task<int> GetTicketsSoldByDateAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);

        Task<decimal?> GetRevenueByMovieAsync(Guid movieId, DateTime? startDate, DateTime? endDate, CancellationToken cancellationToken = default);

        Task<decimal> GetRevenueByDateAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);

        Task<int> GetTotalCustomers(CancellationToken cancellationToken = default);

        Task<int> GetUpcomingShowtimes(CancellationToken cancellationToken = default);
    }
}