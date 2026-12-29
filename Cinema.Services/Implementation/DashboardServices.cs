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

        public async Task<ApiResponse<decimal>> GetRevenueByDateAsync(DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken = default)
        {
            var (startUtc, endUtc) = ToUtcRange(startDate, endDate);
            var revenue = await _dashboardRepo.GetRevenueByDateAsync(startUtc, endUtc, cancellationToken);
            return ApiResponse<decimal>.Success(revenue);
        }

        public async Task<ApiResponse<decimal>> GetRevenueByMovieAsync(Guid movieId, DateOnly? startDate, DateOnly? endDate, CancellationToken cancellationToken = default)
        {
            if (startDate.HasValue && endDate.HasValue)
                ValidateDateRange(startDate.Value, endDate.Value);

            var startUtc = startDate?.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            var endUtc = endDate?.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);

            var revenue = await _dashboardRepo.GetRevenueByMovieAsync(movieId, startUtc, endUtc, cancellationToken);
            if (revenue is null)
                throw new NotFoundException("Not Found movie with this Id");
            return ApiResponse<decimal>.Success(revenue.Value);
        }

        public async Task<ApiResponse<int>> GetTicketsSoldByDateAsync(DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken = default)
        {
            var (startUtc, endUtc) = ToUtcRange(startDate, endDate);
            var tickets = await _dashboardRepo.GetTicketsSoldByDateAsync(startUtc, endUtc, cancellationToken);
            return ApiResponse<int>.Success(tickets);
        }

        public async Task<ApiResponse<int>> GetTicketsSoldByMovieAsync(Guid movieId, DateOnly? startDate, DateOnly? endDate, CancellationToken cancellationToken = default)
        {
            if (startDate.HasValue && endDate.HasValue)
                ValidateDateRange(startDate.Value, endDate.Value);

            var startUtc = startDate?.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            var endUtc = endDate?.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);

            var tickets = await _dashboardRepo.GetTicketsSoldByMovieAsync(movieId, startUtc, endUtc, cancellationToken);
            if (tickets is null)
                throw new NotFoundException("Not Found movie with this Id");
            return ApiResponse<int>.Success(tickets.Value);
        }

        private static (DateTime StartUtc, DateTime EndExclusiveUtc) ToUtcRange(DateOnly startDate, DateOnly endDate)
        {
            ValidateDateRange(startDate, endDate);
            return (
                startDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc),
                endDate.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc));
        }

        private static void ValidateDateRange(DateOnly startDate, DateOnly endDate)
        {
            if (startDate > endDate)
                throw new BadRequestException("Start date must be earlier than or equal to end date.");
        }

        private static void ValidateCount(int count)
        {
            if (count is < 1 or > 50)
                throw new BadRequestException("Count must be between 1 and 50.");
        }

        public async Task<ApiResponse<IReadOnlyList<TopMovieResponse>>> GetTopMoviesAsync(DateOnly startDate, DateOnly endDate, int count = 5, CancellationToken cancellationToken = default)
        {
            var (startUtc, endUtc) = ToUtcRange(startDate, endDate);
            ValidateCount(count);
            var result = await _dashboardRepo.GetTopMoviesAsync(startUtc, endUtc, count, cancellationToken);
            return ApiResponse<IReadOnlyList<TopMovieResponse>>.Success(result);
        }

        public async Task<ApiResponse<IReadOnlyList<HallOccupancyResponse>>> GetOccupancyRateAsync(DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken = default)
        {
            var (startUtc, endUtc) = ToUtcRange(startDate, endDate);
            var result = await _dashboardRepo.GetOccupancyRateAsync(startUtc, endUtc, cancellationToken);
            return ApiResponse<IReadOnlyList<HallOccupancyResponse>>.Success(result);
        }

        public async Task<ApiResponse<CancellationsSummaryResponse>> GetCancellationsAndRefundsAsync(DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken = default)
        {
            var (startUtc, endUtc) = ToUtcRange(startDate, endDate);
            var result = await _dashboardRepo.GetCancellationsAndRefundsAsync(startUtc, endUtc, cancellationToken);
            return ApiResponse<CancellationsSummaryResponse>.Success(result);
        }

        public async Task<ApiResponse<IReadOnlyList<RevenueChartPointResponse>>> GetRevenueChartAsync(DateOnly startDate, DateOnly endDate, string groupBy = "day", CancellationToken cancellationToken = default)
        {
            var (startUtc, endUtc) = ToUtcRange(startDate, endDate);
            var byMonth = groupBy.Trim().ToLowerInvariant() switch
            {
                "day" => false,
                "month" => true,
                _ => throw new BadRequestException("groupBy must be 'day' or 'month'.")
            };
            var result = await _dashboardRepo.GetRevenueChartAsync(startUtc, endUtc, byMonth, cancellationToken);
            return ApiResponse<IReadOnlyList<RevenueChartPointResponse>>.Success(result);
        }

        public async Task<ApiResponse<IReadOnlyList<PaymentMethodBreakdownResponse>>> GetPaymentMethodsBreakdownAsync(DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken = default)
        {
            var (startUtc, endUtc) = ToUtcRange(startDate, endDate);
            var result = await _dashboardRepo.GetPaymentMethodsBreakdownAsync(startUtc, endUtc, cancellationToken);
            return ApiResponse<IReadOnlyList<PaymentMethodBreakdownResponse>>.Success(result);
        }

        public async Task<ApiResponse<IReadOnlyList<PeakShowtimeResponse>>> GetPeakShowtimesAsync(DateOnly startDate, DateOnly endDate, int count = 5, CancellationToken cancellationToken = default)
        {
            var (startUtc, endUtc) = ToUtcRange(startDate, endDate);
            ValidateCount(count);
            var result = await _dashboardRepo.GetPeakShowtimesAsync(startUtc, endUtc, count, cancellationToken);
            return ApiResponse<IReadOnlyList<PeakShowtimeResponse>>.Success(result);
        }
    }
}