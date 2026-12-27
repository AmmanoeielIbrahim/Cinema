using Cinema.Shared.Dtos.Booking;
using Cinema.Shared.Enums;

namespace Cinema.Services.Implementation
{
    public class TicketServices(IUnitOfWork _unitOfWork, ITicketRepo _ticketRepo, TicketMappers _mappers) : ITicketServices
    {
        public async Task<ApiResponse<bool>> CheckTicket(Guid ticketId, CancellationToken cancellationToken = default)
        {
            var checkedIn = await _ticketRepo.TryCheckInAsync(ticketId, DateTime.UtcNow, cancellationToken);
            if (checkedIn)
                return ApiResponse<bool>.Success(true);

            var specification = new TicketWithBookingSpecification(ticketId);
            var ticket = await _unitOfWork.GetGenericRepo<Ticket>()
                .GetByIdAsync(specification, withTracking: false, cancellationToken) ??
                throw new NotFoundException($"Not found ticket with this ID");

            if (ticket.Booking.Status != BookingStatus.Completed)
                throw new BadRequestException($"Cannot check in a ticket for a {ticket.Booking.Status} booking");

            throw new BadRequestException($"Ticket with this ID has already been used");
        }

        public async Task<ApiResponse<bool>> CheckInBooking(Guid bookingId, CancellationToken cancellationToken = default)
        {
            var updatedCount = await _ticketRepo.TryCheckInByBookingAsync(bookingId, DateTime.UtcNow, cancellationToken);
            if (updatedCount > 0)
                return ApiResponse<bool>.Success(true, $"{updatedCount} ticket(s) checked in successfully.");

            var booking = await _unitOfWork.GetGenericRepo<Booking>()
                .GetByIdAsync(bookingId, cancellationToken) ??
                throw new NotFoundException($"Not found booking with this ID");

            if (booking.Status != BookingStatus.Completed)
                throw new BadRequestException($"Cannot check in a {booking.Status} booking");

            throw new BadRequestException($"All tickets for this booking have already been used");
        }

        public async Task<ApiResponse<TicketResponse>> GetTicket(Guid userId, Guid ticketId, CancellationToken cancellationToken = default)
        {
            var specification = new TicketWithBookingSpecification(ticketId);
            var ticket = await _unitOfWork.GetGenericRepo<Ticket>()
                .GetByIdAsync(specification, withTracking: false, cancellationToken) ??
                throw new NotFoundException($"Not found ticket with this ID");

            if (ticket.Booking.UserId != userId)
                throw new ForbiddenException($"You are not the owner of this ticket");

            var dto = _mappers.ToDto(ticket);
            return ApiResponse<TicketResponse>.Success(dto);
        }

        public async Task<ApiResponse<IEnumerable<TicketResponse>>> ListTickets(Guid userId, Guid bookingId, CancellationToken cancellationToken = default)
        {
            var booking = await _unitOfWork.GetGenericRepo<Booking>()
                .GetByIdAsync(bookingId, cancellationToken) ??
                throw new NotFoundException($"Not found booking with this ID");

            if (booking.UserId != userId)
                throw new ForbiddenException($"You are not the owner of this booking");

            var specification = new TicketsByBookingSpecification(bookingId);
            var tickets = await _unitOfWork.GetGenericRepo<Ticket>()
                .GetAllAsync(specification, withTracking: false, cancellationToken);

            var dtos = _mappers.ToDtos(tickets);
            return ApiResponse<IEnumerable<TicketResponse>>.Success(dtos);
        }
    }
}