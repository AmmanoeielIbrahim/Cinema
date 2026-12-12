using Cinema.Shared.Dtos.Booking;

namespace Cinema.Presentation.Controllers
{
    [Authorize]
    public class BookingController(
        IBookingServices _bookingServices,
        IValidator<BookingRequest> _bookingValidator) : ApiController
    {
        [HttpPost]
        public async Task<ActionResult<ApiResponse<BookingResponse>>> CreateBooking(BookingRequest request)
        {
            CheckValidator(_bookingValidator, request);
            var userId = GetCurrentUserId();
            var result = await _bookingServices.CreateBookingAsync(userId, request);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("confirm/{id:guid}")]
        public async Task<ActionResult<ApiResponse<bool>>> ConfirmBooking(Guid id)
        {
            var result = await _bookingServices.ConfirmBooking(id);
            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ApiResponse<BookingResponse>>> GetBooking(Guid id)
        {
            var userId = GetCurrentUserId();
            var result = await _bookingServices.GetBookingAsync(userId, id);
            return Ok(result);
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<ApiResponse<BookingResponse>>> UpdateBooking(Guid id, BookingRequest request)
        {
            CheckValidator(_bookingValidator, request);
            var userId = GetCurrentUserId();
            var result = await _bookingServices.UpdateBookingAsync(userId, id, request);
            return Ok(result);
        }

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<ApiResponse<bool>>> DeleteBooking(Guid id)
        {
            var userId = GetCurrentUserId();
            var result = await _bookingServices.DeleteBookingAsync(userId, id);
            return Ok(result);
        }
    }
}