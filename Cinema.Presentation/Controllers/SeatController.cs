using Cinema.Shared.Dtos.Seat;

namespace Cinema.Presentation.Controllers
{
    [Authorize(Roles = "Admin")]
    public class SeatController(ISeatServices _seatServices, IValidator<CreateSeatRequest> _validatorCreateSeat
        , IValidator<UpdateSeatRequest> _validatorUpdateSeat) : ApiController
    {
        [HttpPost]
        public async Task<ActionResult<ApiResponse<bool>>> CreateSeats(CreateSeatRequest request)
        {
            CheckValidator(_validatorCreateSeat, request);
            var result = await _seatServices.CreateSeats(request);
            return Ok(result);
        }

        [HttpPut("{seatId}")]
        public async Task<ActionResult<ApiResponse<bool>>> UpdateSeat(Guid seatId, UpdateSeatRequest request)
        {
            CheckValidator(_validatorUpdateSeat, request);
            var result = await _seatServices.UpdateSeat(seatId, request);
            return Ok(result);
        }

        [HttpDelete("{seatId}")]
        public async Task<ActionResult<ApiResponse<bool>>> DeleteSeat(Guid seatId)
        {
            var result = await _seatServices.DeleteSeat(seatId);
            return Ok(result);
        }

        [HttpGet("{seatId}")]
        public async Task<ActionResult<ApiResponse<SeatResponse>>> GetSeat(Guid seatId)
        {
            var result = await _seatServices.GetSeat(seatId);
            return Ok(result);
        }

        [HttpGet("GetAll/{hallId}")]
        public async Task<ActionResult<PagenatedResult<SeatResponse>>> GetAllSeats(Guid hallId, int? pageIndex)
        {
            var result = await _seatServices.GetAllSeats(hallId, pageIndex);
            return Ok(result);
        }
    }
}