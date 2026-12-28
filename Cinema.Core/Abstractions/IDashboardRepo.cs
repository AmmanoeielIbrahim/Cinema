using Cinema.Shared.Dtos.Dashboard;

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

        Task<IReadOnlyList<TopMovieResponse>> GetTopMoviesAsync(DateTime startDate, DateTime endDate, int count, CancellationToken cancellationToken = default);

        Task<IReadOnlyList<HallOccupancyResponse>> GetOccupancyRateAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);

        Task<CancellationsSummaryResponse> GetCancellationsAndRefundsAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);

        Task<IReadOnlyList<RevenueChartPointResponse>> GetRevenueChartAsync(DateTime startDate, DateTime endDate, bool byMonth, CancellationToken cancellationToken = default);

        Task<IReadOnlyList<PaymentMethodBreakdownResponse>> GetPaymentMethodsBreakdownAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);

        Task<IReadOnlyList<PeakShowtimeResponse>> GetPeakShowtimesAsync(DateTime startDate, DateTime endDate, int count, CancellationToken cancellationToken = default);
    }
}