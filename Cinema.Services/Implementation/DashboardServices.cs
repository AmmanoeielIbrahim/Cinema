using Cinema.Shared.Dtos.Dashboard;

namespace Cinema.Services.Implementation
{
    internal class DashboardServices(IDashboardRepo _dashboardRepo) : IDashboardServices
    {
        public async Task<ApiResponse<DashboardOverviewResponse>> GetDashboardOverviewAsync()
        {
            var today = DateTime.Today;
            var result = new DashboardOverviewResponse
            {
                TodayRevenue = await _dashboardRepo.GetRevenueByDateAsync(today, today.AddDays(1)),
                ThisMonthRevenue = await _dashboardRepo.GetRevenueByDateAsync(new DateTime(today.Year, today.Month, 1), new DateTime(today.Year, today.Month, 1).AddMonths(1)),
                TodayTicketsSold = await _dashboardRepo.GetTicketsSoldByDateAsync(today, today.AddDays(1)),
                ThisMonthTicketsSold = await _dashboardRepo.GetTicketsSoldByDateAsync(new DateTime(today.Year, today.Month, 1), new DateTime(today.Year, today.Month, 1).AddMonths(1)),
                UpcomingShowtimes = await _dashboardRepo.GetUpcomingShowtimes(),
                TotalCustomers = await _dashboardRepo.GetTotalCustomers()
            };
            return ApiResponse<DashboardOverviewResponse>.Success(result);
        }

        public async Task<ApiResponse<decimal>> GetRevenueByDateAsync(DateTime startDate, DateTime endDate)
        {
            var revenue = await _dashboardRepo.GetRevenueByDateAsync(startDate, endDate);
            return ApiResponse<decimal>.Success(revenue);
        }

        public async Task<ApiResponse<decimal>> GetRevenueByMovieAsync(Guid movieId, DateTime? startDate, DateTime? endDate)
        {
            var revenue = await _dashboardRepo.GetRevenueByMovieAsync(movieId, startDate, endDate);
            if (revenue is null)
                throw new NotFoundException("Not Found movie with this Id");
            return ApiResponse<decimal>.Success(revenue.Value);
        }

        public async Task<ApiResponse<int>> GetTicketsSoldByDateAsync(DateTime startDate, DateTime endDate)
        {
            var tickets = await _dashboardRepo.GetTicketsSoldByDateAsync(startDate, endDate);
            return ApiResponse<int>.Success(tickets);
        }

        public async Task<ApiResponse<int>> GetTicketsSoldByMovieAsync(Guid movieId, DateTime? startDate, DateTime? endDate)
        {
            var tickets = await _dashboardRepo.GetTicketsSoldByMovieAsync(movieId, startDate, endDate);
            if (tickets is null)
                throw new NotFoundException("Not Found movie with this Id");
            return ApiResponse<int>.Success(tickets.Value);
        }
    }
}