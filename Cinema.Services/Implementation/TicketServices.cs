using Cinema.Shared.Dtos.Booking;

namespace Cinema.Services.Implementation
{
    public class TicketServices(IUnitOfWork _unitOfWork, TicketMappers _mappers) : ITicketServices
    {
        public async Task<ApiResponse<bool>> CheckTicket(Guid ticketId)
        {
            var ticket = await _unitOfWork.GetGenericRepo<Ticket>().GetByIdAsync(ticketId) ??
                throw new NotFoundException($"Not found ticket with this ID");

            if (ticket.UsedAt is not null)
                throw new BadRequestException($"Ticket with this ID has already been used");
            ticket.UsedAt = DateTime.UtcNow;
            _unitOfWork.GetGenericRepo<Ticket>().Update(ticket);
            await _unitOfWork.SaveChangesAsync();
            return ApiResponse<bool>.Success(true);
        }

        public async Task<ApiResponse<TicketResponse>> GetTicket(Guid userId, Guid ticketId)
        {
            var specification = new TicketWithBookingSpecification(ticketId);
            var ticket = await _unitOfWork.GetGenericRepo<Ticket>().GetByIdAsync(specification) ??
                throw new NotFoundException($"Not found ticket with this ID");

            if (ticket.UsedAt is not null)
                throw new BadRequestException($"Ticket with this ID has already been used");
            if (ticket.Booking.UserId != userId)
                throw new ForbiddenException($"You are not the owner of this ticket");

            var dto = _mappers.ToDto(ticket);
            return ApiResponse<TicketResponse>.Success(dto);
        }

        public async Task<ApiResponse<IEnumerable<TicketResponse>>> ListTickets(Guid userId, Guid bookingId)
        {
            var specification = new BookingWithDetailsSpecification(bookingId);
            var booking = await _unitOfWork.GetGenericRepo<Booking>().GetByIdAsync(specification) ??
                throw new NotFoundException($"Not found booking with this ID");
            if (booking.UserId != userId)
                throw new ForbiddenException($"You are not the owner of this booking");
            var dtos = _mappers.ToDtos(booking.Tickets);
            return ApiResponse<IEnumerable<TicketResponse>>.Success(dtos);
        }
    }
}