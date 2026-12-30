using Cinema.Shared.Dtos.Seat;

namespace Cinema.Presentation.Controllers
{
    [Authorize(Roles = "Admin")]
    public class SeatController(ISeatServices _seatServices, IValidator<CreateSeatRequest> _validatorCreateSeat
        , IValidator<UpdateSeatRequest> _validatorUpdateSeat) : ApiController
    {
        [HttpPost]
        public async Task<ActionResult<ApiResponse<bool>>> CreateSeats(CreateSeatRequest request, CancellationToken cancellationToken)
        {
            CheckValidator(_validatorCreateSeat, request);
            var result = await _seatServices.CreateSeats(request, cancellationToken);
            return Ok(result);
        }

        [HttpPut("{seatId}")]
        public async Task<ActionResult<ApiResponse<SeatResponse>>> UpdateSeat(Guid seatId, UpdateSeatRequest request, CancellationToken cancellationToken)
        {
            CheckValidator(_validatorUpdateSeat, request);
            var result = await _seatServices.UpdateSeat(seatId, request, cancellationToken);
            return Ok(result);
        }

        [HttpDelete("{seatId}")]
        public async Task<ActionResult<ApiResponse<bool>>> DeleteSeat(Guid seatId, CancellationToken cancellationToken)
        {
            var result = await _seatServices.DeleteSeat(seatId, cancellationToken);
            return Ok(result);
        }

        [HttpGet("{seatId}")]
        public async Task<ActionResult<ApiResponse<SeatResponse>>> GetSeat(Guid seatId, CancellationToken cancellationToken)
        {
            var result = await _seatServices.GetSeat(seatId, cancellationToken);
            return Ok(result);
        }

        [HttpGet("hall/{hallId}")]
        public async Task<ActionResult<ApiResponse<PagenatedResult<SeatResponse>>>> GetAllSeats(Guid hallId, int? pageIndex, CancellationToken cancellationToken)
        {
            var result = await _seatServices.GetAllSeats(hallId, pageIndex, cancellationToken);
            return Ok(result);
        }
    }
}