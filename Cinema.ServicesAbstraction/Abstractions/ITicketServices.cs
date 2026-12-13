using Cinema.Shared.Dtos.Booking;

namespace Cinema.ServicesAbstraction.Abstractions
{
    public interface ITicketServices
    {
        Task<ApiResponse<bool>> CheckTicket(Guid ticketId);

        Task<ApiResponse<TicketResponse>> GetTicket(Guid userId, Guid ticketId);

        Task<ApiResponse<IEnumerable<TicketResponse>>> ListTickets(Guid userId, Guid bookingId);
    }
}