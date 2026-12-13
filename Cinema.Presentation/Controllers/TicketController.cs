using Cinema.Shared.Dtos.Booking;

namespace Cinema.Presentation.Controllers
{
    public class TicketController(ITicketServices _ticketServices) : ApiController
    {
        [Authorize(Roles = "Admin")]
        [HttpPost("CheckTicket")]
        public async Task<ActionResult<ApiResponse<bool>>> CheckTicket([FromBody] Guid ticketId)
            => Ok(await _ticketServices.CheckTicket(ticketId));

        [Authorize]
        [HttpGet("ListTickets/{bookingId:guid}")]
        public async Task<ActionResult<ApiResponse<IEnumerable<TicketResponse>>>> ListTickets(Guid bookingId)
        {
            var userId = GetCurrentUserId();
            var result = await _ticketServices.ListTickets(userId, bookingId);
            return Ok(result);
        }

        [Authorize]
        [HttpGet]
        public async Task<ActionResult<ApiResponse<TicketResponse>>> GetTicket([FromQuery] Guid ticketId)
        {
            var userId = GetCurrentUserId();
            var result = await _ticketServices.GetTicket(userId, ticketId);
            return Ok(result);
        }
    }
}