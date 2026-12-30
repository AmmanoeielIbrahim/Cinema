using Cinema.Shared.Dtos.Dashboard;

namespace Cinema.ServicesAbstraction.Abstractions
{
    public interface IDashboardServices
    {
        Task<ApiResponse<DashboardOverviewResponse>> GetDashboardOverviewAsync(CancellationToken cancellationToken = default);

        Task<ApiResponse<decimal>> GetRevenueByDateAsync(DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken = default);

        Task<ApiResponse<int>> GetTicketsSoldByDateAsync(DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken = default);

        Task<ApiResponse<decimal>> GetRevenueByMovieAsync(Guid movieId, DateOnly? startDate, DateOnly? endDate, CancellationToken cancellationToken = default);

        Task<ApiResponse<int>> GetTicketsSoldByMovieAsync(Guid movieId, DateOnly? startDate, DateOnly? endDate, CancellationToken cancellationToken = default);

        Task<ApiResponse<IReadOnlyList<TopMovieResponse>>> GetTopMoviesAsync(DateOnly startDate, DateOnly endDate, int count = 5, CancellationToken cancellationToken = default);

        Task<ApiResponse<IReadOnlyList<HallOccupancyResponse>>> GetOccupancyRateAsync(DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken = default);

        Task<ApiResponse<CancellationsSummaryResponse>> GetCancellationsAndRefundsAsync(DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken = default);

        Task<ApiResponse<IReadOnlyList<RevenueChartPointResponse>>> GetRevenueChartAsync(DateOnly startDate, DateOnly endDate, string groupBy = "day", CancellationToken cancellationToken = default);

        Task<ApiResponse<IReadOnlyList<PaymentMethodBreakdownResponse>>> GetPaymentMethodsBreakdownAsync(DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken = default);

        Task<ApiResponse<IReadOnlyList<PeakShowtimeResponse>>> GetPeakShowtimesAsync(DateOnly startDate, DateOnly endDate, int count = 5, CancellationToken cancellationToken = default);
    }
}