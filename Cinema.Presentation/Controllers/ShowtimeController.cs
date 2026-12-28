using Cinema.Shared.Dtos.Seat;
using Cinema.Shared.Dtos.Showtime;

namespace Cinema.Presentation.Controllers
{
    public class ShowtimeController(IShowtimeServices _showtimeServices,
        IValidator<CreateShowtimeRequest> _createRequestValidator,
        IValidator<UpdateShowtimeRequest> _updateRequestValidator,
        IValidator<ShowtimeFilter> _filterValidator) : ApiController
    {
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<ApiResponse<ShowtimeResponse>>> CreateShowtime(CreateShowtimeRequest request, CancellationToken cancellationToken)
        {
            CheckValidator(_createRequestValidator, request);
            var result = await _showtimeServices.CreateShowtimesAsync(request, cancellationToken);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id:guid}")]
        public async Task<ActionResult<ApiResponse<ShowtimeResponse>>> UpdateShowtime(Guid id, UpdateShowtimeRequest request, CancellationToken cancellationToken)
        {
            CheckValidator(_updateRequestValidator, request);
            var result = await _showtimeServices.UpdateShowtimeAsync(id, request, cancellationToken);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<ApiResponse<bool>>> DeleteShowtime(Guid id, CancellationToken cancellationToken)
        {
            var result = await _showtimeServices.DeleteShowtimeAsync(id, cancellationToken);
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ApiResponse<ShowtimeResponse>>> GetShowtime(Guid id, CancellationToken cancellationToken)
        {
            var result = await _showtimeServices.GetShowtimeAsync(id, cancellationToken);
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpGet("GetShowtimes")]
        public async Task<ActionResult<ApiResponse<PagenatedResult<ShowtimeResponse>>>> GetShowtimes([FromQuery] ShowtimeFilter filter, CancellationToken cancellationToken)
        {
            CheckValidator(_filterValidator, filter);
            var result = await _showtimeServices.GetShowtimesAsync(filter, cancellationToken);
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpGet("GetMapSeat/{showtimeId:guid}")]
        public async Task<ActionResult<ApiResponse<ICollection<MapSeatsResponse>>>> GetMapSeat(Guid showtimeId, CancellationToken cancellationToken)
        {
            var result = await _showtimeServices.GetMapSeatAsync(showtimeId, cancellationToken);
            return Ok(result);
        }
    }
}