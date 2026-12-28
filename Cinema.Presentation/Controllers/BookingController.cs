using Cinema.Shared.Dtos.Booking;

namespace Cinema.Presentation.Controllers
{
    [Authorize]
    public class BookingController(
        IBookingServices _bookingServices,
        IValidator<BookingRequest> _bookingValidator,
        IValidator<UpdateBookingRequest> _updateBookingValidator) : ApiController
    {
        [HttpPost]
        public async Task<ActionResult<ApiResponse<BookingResponse>>> CreateBooking(BookingRequest request, CancellationToken cancellationToken)
        {
            CheckValidator(_bookingValidator, request);
            var userId = GetCurrentUserId();
            var result = await _bookingServices.CreateBookingAsync(userId, request, cancellationToken);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("confirm/{id:guid}")]
        public async Task<ActionResult<ApiResponse<bool>>> ConfirmBooking(Guid id, CancellationToken cancellationToken)
        {
            var result = await _bookingServices.ConfirmBooking(id, cancellationToken);
            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<BookingResponse>>>> GetMyBookings(CancellationToken cancellationToken)
        {
            var userId = GetCurrentUserId();
            var result = await _bookingServices.GetMyBookingsAsync(userId, cancellationToken);
            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ApiResponse<BookingResponse>>> GetBooking(Guid id, CancellationToken cancellationToken)
        {
            var userId = GetCurrentUserId();
            var result = await _bookingServices.GetBookingAsync(userId, id, cancellationToken);
            return Ok(result);
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<ApiResponse<BookingResponse>>> UpdateBooking(Guid id, UpdateBookingRequest request, CancellationToken cancellationToken)
        {
            CheckValidator(_updateBookingValidator, request);
            var userId = GetCurrentUserId();
            var result = await _bookingServices.UpdateBookingAsync(userId, id, request, cancellationToken);
            return Ok(result);
        }

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<ApiResponse<bool>>> DeleteBooking(Guid id, CancellationToken cancellationToken)
        {
            var userId = GetCurrentUserId();
            var result = await _bookingServices.DeleteBookingAsync(userId, id, cancellationToken);
            return Ok(result);
        }

        [HttpPost("{id:guid}/cancel")]
        public async Task<ActionResult<ApiResponse<bool>>> CancelBooking(Guid id, CancellationToken cancellationToken)
        {
            var userId = GetCurrentUserId();
            var result = await _bookingServices.CancelBookingAsync(userId, id, cancellationToken);
            return Ok(result);
        }

        [Authorize(Roles = "Admin,Cashier")]
        [HttpPost("refund")]
        public async Task<ActionResult<ApiResponse<RefundResponse>>> RefundBooking(RefundRequest request, CancellationToken cancellationToken)
        {
            var result = await _bookingServices.RefundAsync(request, cancellationToken);
            return Ok(result);
        }
    }
}