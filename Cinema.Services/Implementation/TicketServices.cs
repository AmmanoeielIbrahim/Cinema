using Cinema.Shared.Dtos.Booking;

namespace Cinema.Services.Implementation
{
    public class TicketServices(IUnitOfWork _unitOfWork, ITicketRepo _ticketRepo, TicketMappers _mappers,
        ILogger<TicketServices> _logger, IHttpContextAccessor _httpContextAccessor) : ITicketServices
    {
        private void LogTicketAction(string action, Guid targetId, string? details = null)
        {
            var principal = _httpContextAccessor.HttpContext?.User;
            var employeeId = principal?.FindFirstValue(ClaimTypes.NameIdentifier) ?? "Unknown";
            var employeeName = principal?.FindFirstValue(ClaimTypes.Name) ?? "Unknown";
            var employeeEmail = principal?.FindFirstValue(ClaimTypes.Email) ?? "Unknown";
            var employeeRole = principal?.FindFirstValue(ClaimTypes.Role) ?? "Unknown";

            _logger.LogInformation(
                "Ticket {Action} | TargetId: {TargetId} | Details: {Details} | ByEmployeeId: {EmployeeId} | ByEmployeeName: {EmployeeName} | ByEmployeeEmail: {EmployeeEmail} | ByEmployeeRole: {EmployeeRole} | At: {Timestamp}",
                action, targetId, details ?? "-", employeeId, employeeName, employeeEmail, employeeRole, DateTime.UtcNow);
        }

        public async Task<ApiResponse<bool>> CheckTicket(Guid ticketId, CancellationToken cancellationToken = default)
        {
            var checkedIn = await _ticketRepo.TryCheckInAsync(ticketId, DateTime.UtcNow, cancellationToken);
            if (checkedIn)
            {
                LogTicketAction("CheckIn", ticketId);
                return ApiResponse<bool>.Success(true);
            }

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
            {
                LogTicketAction("CheckInBooking", bookingId, $"{updatedCount} ticket(s)");
                return ApiResponse<bool>.Success(true, $"{updatedCount} ticket(s) checked in successfully.");
            }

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
