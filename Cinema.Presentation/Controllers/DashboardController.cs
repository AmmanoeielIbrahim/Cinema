using Cinema.Shared.Dtos.Dashboard;

namespace Cinema.Presentation.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DashboardController(IDashboardServices _dashboardServices) : ApiController
    {
        [HttpGet]
        public async Task<ActionResult<ApiResponse<DashboardOverviewResponse>>> GetOverView()
        {
            var result = await _dashboardServices.GetDashboardOverviewAsync();
            return Ok(result);
        }

        [HttpGet("GetRevenueByDate")]
        public async Task<ActionResult<ApiResponse<decimal>>> GetRevenueByDate(DateTime start, DateTime end)
        {
            var result = await _dashboardServices.GetRevenueByDateAsync(start, end);
            return Ok(result);
        }

        [HttpGet("GetRevenueByMovie")]
        public async Task<ActionResult<ApiResponse<decimal>>> GetRevenueByDate(Guid movieId, DateTime? start, DateTime? end)
        {
            var result = await _dashboardServices.GetRevenueByMovieAsync(movieId, start, end);
            return Ok(result);
        }

        [HttpGet("GetTicketsSoldByDate")]
        public async Task<ActionResult<ApiResponse<decimal>>> GetTicketsSoldByDate(DateTime start, DateTime end)
        {
            var result = await _dashboardServices.GetTicketsSoldByDateAsync(start, end);
            return Ok(result);
        }

        [HttpGet("GetTicketsSoldByMovie")]
        public async Task<ActionResult<ApiResponse<decimal>>> GetTicketsSoldByMovie(Guid movieId, DateTime? start, DateTime? end)
        {
            var result = await _dashboardServices.GetTicketsSoldByMovieAsync(movieId, start, end);
            return Ok(result);
        }
    }
}