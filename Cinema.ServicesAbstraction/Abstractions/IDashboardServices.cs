using Cinema.Shared.Dtos.Dashboard;

namespace Cinema.ServicesAbstraction.Abstractions
{
    public interface IDashboardServices
    {
        Task<ApiResponse<DashboardOverviewResponse>> GetDashboardOverviewAsync();

        Task<ApiResponse<decimal>> GetRevenueByDateAsync(DateTime startDate, DateTime endDate);

        Task<ApiResponse<int>> GetTicketsSoldByDateAsync(DateTime startDate, DateTime endDate);

        Task<ApiResponse<decimal>> GetRevenueByMovieAsync(Guid movieId, DateTime? startDate, DateTime? endDate);

        Task<ApiResponse<int>> GetTicketsSoldByMovieAsync(Guid movieId, DateTime? startDate, DateTime? endDate);
    }
}