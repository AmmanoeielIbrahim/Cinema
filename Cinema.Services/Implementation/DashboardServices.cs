using Cinema.Shared.Dtos.Dashboard;

namespace Cinema.Services.Implementation
{
    public class DashboardServices(IDashboardRepo _dashboardRepo) : IDashboardServices
    {
        public async Task<ApiResponse<DashboardOverviewResponse>> GetDashboardOverviewAsync(CancellationToken cancellationToken = default)
        {
            var today = DateTime.UtcNow.Date;
            var monthStart = new DateTime(today.Year, today.Month, 1, 0, 0, 0, DateTimeKind.Utc);
            var nextMonthStart = monthStart.AddMonths(1);

            var result = new DashboardOverviewResponse(
                await _dashboardRepo.GetRevenueByDateAsync(today, today.AddDays(1), cancellationToken),
                await _dashboardRepo.GetRevenueByDateAsync(monthStart, nextMonthStart, cancellationToken),
                await _dashboardRepo.GetTicketsSoldByDateAsync(today, today.AddDays(1), cancellationToken),
                await _dashboardRepo.GetTicketsSoldByDateAsync(monthStart, nextMonthStart, cancellationToken),
                await _dashboardRepo.GetTotalCustomers(cancellationToken),
                await _dashboardRepo.GetUpcomingShowtimes(cancellationToken));
            return ApiResponse<DashboardOverviewResponse>.Success(result);
        }

        public async Task<ApiResponse<decimal>> GetRevenueByDateAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
        {
            ValidateDateRange(startDate, endDate);
            var revenue = await _dashboardRepo.GetRevenueByDateAsync(startDate, endDate, cancellationToken);
            return ApiResponse<decimal>.Success(revenue);
        }

        public async Task<ApiResponse<decimal>> GetRevenueByMovieAsync(Guid movieId, DateTime? startDate, DateTime? endDate, CancellationToken cancellationToken = default)
        {
            if (startDate.HasValue && endDate.HasValue)
                ValidateDateRange(startDate.Value, endDate.Value);

            var revenue = await _dashboardRepo.GetRevenueByMovieAsync(movieId, startDate, endDate, cancellationToken);
            if (revenue is null)
                throw new NotFoundException("Not Found movie with this Id");
            return ApiResponse<decimal>.Success(revenue.Value);
        }

        public async Task<ApiResponse<int>> GetTicketsSoldByDateAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
        {
            ValidateDateRange(startDate, endDate);
            var tickets = await _dashboardRepo.GetTicketsSoldByDateAsync(startDate, endDate, cancellationToken);
            return ApiResponse<int>.Success(tickets);
        }

        public async Task<ApiResponse<int>> GetTicketsSoldByMovieAsync(Guid movieId, DateTime? startDate, DateTime? endDate, CancellationToken cancellationToken = default)
        {
            if (startDate.HasValue && endDate.HasValue)
                ValidateDateRange(startDate.Value, endDate.Value);

            var tickets = await _dashboardRepo.GetTicketsSoldByMovieAsync(movieId, startDate, endDate, cancellationToken);
            if (tickets is null)
                throw new NotFoundException("Not Found movie with this Id");
            return ApiResponse<int>.Success(tickets.Value);
        }

        private static void ValidateDateRange(DateTime startDate, DateTime endDate)
        {
            if (startDate >= endDate)
                throw new BadRequestException("Start date must be earlier than end date.");
        }

        private static void ValidateCount(int count)
        {
            if (count is < 1 or > 50)
                throw new BadRequestException("Count must be between 1 and 50.");
        }

        public async Task<ApiResponse<IReadOnlyList<TopMovieResponse>>> GetTopMoviesAsync(DateTime startDate, DateTime endDate, int count = 5, CancellationToken cancellationToken = default)
        {
            ValidateDateRange(startDate, endDate);
            ValidateCount(count);
            var result = await _dashboardRepo.GetTopMoviesAsync(startDate, endDate, count, cancellationToken);
            return ApiResponse<IReadOnlyList<TopMovieResponse>>.Success(result);
        }

        public async Task<ApiResponse<IReadOnlyList<HallOccupancyResponse>>> GetOccupancyRateAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
        {
            ValidateDateRange(startDate, endDate);
            var result = await _dashboardRepo.GetOccupancyRateAsync(startDate, endDate, cancellationToken);
            return ApiResponse<IReadOnlyList<HallOccupancyResponse>>.Success(result);
        }

        public async Task<ApiResponse<CancellationsSummaryResponse>> GetCancellationsAndRefundsAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
        {
            ValidateDateRange(startDate, endDate);
            var result = await _dashboardRepo.GetCancellationsAndRefundsAsync(startDate, endDate, cancellationToken);
            return ApiResponse<CancellationsSummaryResponse>.Success(result);
        }

        public async Task<ApiResponse<IReadOnlyList<RevenueChartPointResponse>>> GetRevenueChartAsync(DateTime startDate, DateTime endDate, string groupBy = "day", CancellationToken cancellationToken = default)
        {
            ValidateDateRange(startDate, endDate);
            var byMonth = groupBy.Trim().ToLowerInvariant() switch
            {
                "day" => false,
                "month" => true,
                _ => throw new BadRequestException("groupBy must be 'day' or 'month'.")
            };
            var result = await _dashboardRepo.GetRevenueChartAsync(startDate, endDate, byMonth, cancellationToken);
            return ApiResponse<IReadOnlyList<RevenueChartPointResponse>>.Success(result);
        }

        public async Task<ApiResponse<IReadOnlyList<PaymentMethodBreakdownResponse>>> GetPaymentMethodsBreakdownAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
        {
            ValidateDateRange(startDate, endDate);
            var result = await _dashboardRepo.GetPaymentMethodsBreakdownAsync(startDate, endDate, cancellationToken);
            return ApiResponse<IReadOnlyList<PaymentMethodBreakdownResponse>>.Success(result);
        }

        public async Task<ApiResponse<IReadOnlyList<PeakShowtimeResponse>>> GetPeakShowtimesAsync(DateTime startDate, DateTime endDate, int count = 5, CancellationToken cancellationToken = default)
        {
            ValidateDateRange(startDate, endDate);
            ValidateCount(count);
            var result = await _dashboardRepo.GetPeakShowtimesAsync(startDate, endDate, count, cancellationToken);
            return ApiResponse<IReadOnlyList<PeakShowtimeResponse>>.Success(result);
        }
    }
}