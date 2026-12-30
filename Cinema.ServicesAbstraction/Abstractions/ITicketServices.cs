using Cinema.Shared.Dtos.Booking;

namespace Cinema.ServicesAbstraction.Abstractions
{
    public interface ITicketServices
    {
        Task<ApiResponse<bool>> CheckTicket(Guid ticketId, CancellationToken cancellationToken = default);

        Task<ApiResponse<bool>> CheckInBooking(Guid bookingId, CancellationToken cancellationToken = default);

        Task<ApiResponse<TicketResponse>> GetTicket(Guid userId, Guid ticketId, CancellationToken cancellationToken = default);

        Task<ApiResponse<IEnumerable<TicketResponse>>> ListTickets(Guid userId, Guid bookingId, CancellationToken cancellationToken = default);
    }
}