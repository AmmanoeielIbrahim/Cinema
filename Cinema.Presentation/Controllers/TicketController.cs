using Cinema.Shared.Dtos.Booking;

namespace Cinema.Presentation.Controllers
{
    public class TicketController(ITicketServices _ticketServices) : ApiController
    {
        [Authorize(Roles = "Admin,Cashier")]
        [HttpPost("{ticketId:guid}/check-in")]
        public async Task<ActionResult<ApiResponse<bool>>> CheckTicket(Guid ticketId, CancellationToken cancellationToken)
            => Ok(await _ticketServices.CheckTicket(ticketId, cancellationToken));

        [Authorize(Roles = "Admin,Cashier")]
        [HttpPost("booking/{bookingId:guid}/check-in")]
        public async Task<ActionResult<ApiResponse<bool>>> CheckInBooking(Guid bookingId, CancellationToken cancellationToken)
            => Ok(await _ticketServices.CheckInBooking(bookingId, cancellationToken));

        [Authorize]
        [HttpGet("MyTickets/{bookingId:guid}")]
        public async Task<ActionResult<ApiResponse<IEnumerable<TicketResponse>>>> ListTickets(Guid bookingId, CancellationToken cancellationToken)
        {
            var userId = GetCurrentUserId();
            var result = await _ticketServices.ListTickets(userId, bookingId, cancellationToken);
            return Ok(result);
        }

        [Authorize]
        [HttpGet("{ticketId:guid}")]
        public async Task<ActionResult<ApiResponse<TicketResponse>>> GetTicket(Guid ticketId, CancellationToken cancellationToken)
        {
            var userId = GetCurrentUserId();
            var result = await _ticketServices.GetTicket(userId, ticketId, cancellationToken);
            return Ok(result);
        }
    }
}