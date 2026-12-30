using Cinema.Shared.Dtos.Dashboard;

namespace Cinema.Presentation.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DashboardController(IDashboardServices _dashboardServices) : ApiController
    {
        [HttpGet]
        public async Task<ActionResult<ApiResponse<DashboardOverviewResponse>>> GetOverView(CancellationToken cancellationToken)
        {
            var result = await _dashboardServices.GetDashboardOverviewAsync(cancellationToken);
            return Ok(result);
        }

        [HttpGet("GetRevenueByDate")]
        public async Task<ActionResult<ApiResponse<decimal>>> GetRevenueByDate(DateOnly start, DateOnly end, CancellationToken cancellationToken)
        {
            var result = await _dashboardServices.GetRevenueByDateAsync(start, end, cancellationToken);
            return Ok(result);
        }

        [HttpGet("GetRevenueByMovie")]
        public async Task<ActionResult<ApiResponse<decimal>>> GetRevenueByMovie(Guid movieId, DateOnly? start, DateOnly? end, CancellationToken cancellationToken)
        {
            var result = await _dashboardServices.GetRevenueByMovieAsync(movieId, start, end, cancellationToken);
            return Ok(result);
        }

        [HttpGet("GetTicketsSoldByDate")]
        public async Task<ActionResult<ApiResponse<int>>> GetTicketsSoldByDate(DateOnly start, DateOnly end, CancellationToken cancellationToken)
        {
            var result = await _dashboardServices.GetTicketsSoldByDateAsync(start, end, cancellationToken);
            return Ok(result);
        }

        [HttpGet("GetTicketsSoldByMovie")]
        public async Task<ActionResult<ApiResponse<int>>> GetTicketsSoldByMovie(Guid movieId, DateOnly? start, DateOnly? end, CancellationToken cancellationToken)
        {
            var result = await _dashboardServices.GetTicketsSoldByMovieAsync(movieId, start, end, cancellationToken);
            return Ok(result);
        }

        [HttpGet("TopMovies")]
        public async Task<ActionResult<ApiResponse<IReadOnlyList<TopMovieResponse>>>> GetTopMovies(DateOnly start, DateOnly end, int count = 5, CancellationToken cancellationToken = default)
        {
            var result = await _dashboardServices.GetTopMoviesAsync(start, end, count, cancellationToken);
            return Ok(result);
        }

        [HttpGet("OccupancyRate")]
        public async Task<ActionResult<ApiResponse<IReadOnlyList<HallOccupancyResponse>>>> GetOccupancyRate(DateOnly start, DateOnly end, CancellationToken cancellationToken)
        {
            var result = await _dashboardServices.GetOccupancyRateAsync(start, end, cancellationToken);
            return Ok(result);
        }

        [HttpGet("CancellationsAndRefunds")]
        public async Task<ActionResult<ApiResponse<CancellationsSummaryResponse>>> GetCancellationsAndRefunds(DateOnly start, DateOnly end, CancellationToken cancellationToken)
        {
            var result = await _dashboardServices.GetCancellationsAndRefundsAsync(start, end, cancellationToken);
            return Ok(result);
        }

        [HttpGet("RevenueChart")]
        public async Task<ActionResult<ApiResponse<IReadOnlyList<RevenueChartPointResponse>>>> GetRevenueChart(DateOnly start, DateOnly end, string groupBy = "day", CancellationToken cancellationToken = default)
        {
            var result = await _dashboardServices.GetRevenueChartAsync(start, end, groupBy, cancellationToken);
            return Ok(result);
        }

        [HttpGet("PaymentMethodsBreakdown")]
        public async Task<ActionResult<ApiResponse<IReadOnlyList<PaymentMethodBreakdownResponse>>>> GetPaymentMethodsBreakdown(DateOnly start, DateOnly end, CancellationToken cancellationToken)
        {
            var result = await _dashboardServices.GetPaymentMethodsBreakdownAsync(start, end, cancellationToken);
            return Ok(result);
        }

        [HttpGet("PeakShowtimes")]
        public async Task<ActionResult<ApiResponse<IReadOnlyList<PeakShowtimeResponse>>>> GetPeakShowtimes(DateOnly start, DateOnly end, int count = 5, CancellationToken cancellationToken = default)
        {
            var result = await _dashboardServices.GetPeakShowtimesAsync(start, end, count, cancellationToken);
            return Ok(result);
        }
    }
}