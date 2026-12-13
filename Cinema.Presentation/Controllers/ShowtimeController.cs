using Cinema.Shared.Dtos.Seat;
using Cinema.Shared.Dtos.Showtime;

namespace Cinema.Presentation.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ShowtimeController(IShowtimeServices _showtimeServices,
        IValidator<CreateShowtimeRequest> _createRequestValidator,
        IValidator<UpdateShowtimeRequest> _updateRequestValidator,
        IValidator<ShowtimeFilter> _filterValidator) : ApiController
    {
        [HttpPost]
        public async Task<ActionResult<ApiResponse<ShowtimeResponse>>> CreateShowtime(CreateShowtimeRequest request)
        {
            CheckValidator(_createRequestValidator, request);
            var result = await _showtimeServices.CreateShowtimesAsync(request);
            return Ok(result);
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<ApiResponse<ShowtimeResponse>>> UpdateShowtime(Guid id, UpdateShowtimeRequest request)
        {
            CheckValidator(_updateRequestValidator, request);
            var result = await _showtimeServices.UpdateShowtimeAsync(id, request);
            return Ok(result);
        }

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<ApiResponse<bool>>> DeleteShowtime(Guid id)
        {
            var result = await _showtimeServices.DeleteShowtimeAsync(id);
            return Ok(result);
        }

        [Authorize]
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ApiResponse<ShowtimeResponse>>> GetShowtime(Guid id)
        {
            var result = await _showtimeServices.GetShowtimeAsync(id);
            return Ok(result);
        }

        [Authorize]
        [HttpGet("GetShowtimes")]
        public async Task<ActionResult<PagenatedResult<ShowtimeResponse>>> GetShowtimes([FromQuery] ShowtimeFilter filter)
        {
            CheckValidator(_filterValidator, filter);
            var result = await _showtimeServices.GetShowtimesAsync(filter);
            return Ok(result);
        }

        [Authorize]
        [HttpGet("GetMapSeat/{showtimeId:guid}")]
        public async Task<ActionResult<ApiResponse<ICollection<MapSeatsResponse>>>> GetMapSeat(Guid showtimeId)
        {
            var result = await _showtimeServices.GetMapSeatAsync(showtimeId);
            return Ok(result);
        }
    }
}