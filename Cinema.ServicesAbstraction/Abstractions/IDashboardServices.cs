using Cinema.Shared.Dtos.Dashboard;

namespace Cinema.ServicesAbstraction.Abstractions
{
    public interface IDashboardServices
    {
        Task<ApiResponse<DashboardOverviewResponse>> GetDashboardOverviewAsync(CancellationToken cancellationToken = default);

        Task<ApiResponse<decimal>> GetRevenueByDateAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);

        Task<ApiResponse<int>> GetTicketsSoldByDateAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);

        Task<ApiResponse<decimal>> GetRevenueByMovieAsync(Guid movieId, DateTime? startDate, DateTime? endDate, CancellationToken cancellationToken = default);

        Task<ApiResponse<int>> GetTicketsSoldByMovieAsync(Guid movieId, DateTime? startDate, DateTime? endDate, CancellationToken cancellationToken = default);

        Task<ApiResponse<IReadOnlyList<TopMovieResponse>>> GetTopMoviesAsync(DateTime startDate, DateTime endDate, int count = 5, CancellationToken cancellationToken = default);

        Task<ApiResponse<IReadOnlyList<HallOccupancyResponse>>> GetOccupancyRateAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);

        Task<ApiResponse<CancellationsSummaryResponse>> GetCancellationsAndRefundsAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);

        Task<ApiResponse<IReadOnlyList<RevenueChartPointResponse>>> GetRevenueChartAsync(DateTime startDate, DateTime endDate, string groupBy = "day", CancellationToken cancellationToken = default);

        Task<ApiResponse<IReadOnlyList<PaymentMethodBreakdownResponse>>> GetPaymentMethodsBreakdownAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);

        Task<ApiResponse<IReadOnlyList<PeakShowtimeResponse>>> GetPeakShowtimesAsync(DateTime startDate, DateTime endDate, int count = 5, CancellationToken cancellationToken = default);
    }
}