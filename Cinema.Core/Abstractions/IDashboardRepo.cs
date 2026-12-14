namespace Cinema.Core.Abstractions
{
    public interface IDashboardRepo
    {
        Task<int?> GetTicketsSoldByMovieAsync(Guid movieId, DateTime? startDate, DateTime? endDate);

        Task<int> GetTicketsSoldByDateAsync(DateTime startDate, DateTime endDate);

        Task<decimal?> GetRevenueByMovieAsync(Guid movieId, DateTime? startDate, DateTime? endDate);

        Task<decimal> GetRevenueByDateAsync(DateTime startDate, DateTime endDate);

        Task<int> GetTotalCustomers();

        Task<int> GetUpcomingShowtimes();
    }
}