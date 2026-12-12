using Cinema.Shared.Dtos.Booking;
using Cinema.Shared.Enums;

namespace Cinema.Services.Implementation
{
    public class BookingServices(IUnitOfWork _unitOfWork) : IBookingServices
    {
        private static readonly TimeSpan BookingHoldDuration = TimeSpan.FromMinutes(15);

        public async Task<ApiResponse<BookingResponse>> CreateBookingAsync(Guid userId, BookingRequest request)
        {
            var now = DateTime.UtcNow;
            var showtime = await GetValidShowtimeAsync(request.ShowtimeId, now);
            var seats = await GetValidSeatsAsync(showtime.HallId, request.SeatIds);

            await EnsureSeatsAvailableAndCleanStaleTicketsAsync(showtime.Id, request.SeatIds, now);

            var bookingId = Guid.NewGuid();
            var booking = new Booking
            {
                Id = bookingId,
                UserId = userId,
                CreatedAt = now,
                ExpiresAt = now.Add(BookingHoldDuration),
                Status = BookingStatus.Pending,
                Tickets = seats.Select(seat => new Ticket
                {
                    Id = Guid.NewGuid(),
                    BookingId = bookingId,
                    SeatId = seat.Id,
                    ShowTimeId = showtime.Id,
                    Price = showtime.Price
                }).ToList()
            };

            await _unitOfWork.GetGenericRepo<Booking>().AddAsync(booking);
            await _unitOfWork.SaveChangesAsync();

            return ApiResponse<BookingResponse>.Success(
                MapToResponse(booking, showtime, seats),
                "Booking created successfully.");
        }

        public async Task<ApiResponse<BookingResponse>> GetBookingAsync(Guid userId, Guid bookingId)
        {
            var booking = await GetOwnedBookingAsync(userId, bookingId);
            var showtimeId = booking.Tickets.FirstOrDefault()?.ShowTimeId;

            if (showtimeId is null)
            {
                return ApiResponse<BookingResponse>.Success(new BookingResponse
                {
                    Id = booking.Id,
                    CreatedAt = booking.CreatedAt,
                    ExpiresAt = booking.ExpiresAt,
                    Status = booking.Status
                });
            }

            var showtime = await _unitOfWork.GetGenericRepo<Showtime>()
                .GetByIdAsync(new ShowtimeWithHallAndMovieSpecification(showtimeId.Value))
                ?? throw new NotFoundException("Not found showtime with this ID.");

            var seatIds = booking.Tickets.Select(t => t.SeatId).ToList();
            var seats = (await _unitOfWork.GetGenericRepo<Seat>()
                .GetAllAsync(new SeatsByIdsAndHallSpecification(showtime.HallId, seatIds)))
                .ToList();

            return ApiResponse<BookingResponse>.Success(MapToResponse(booking, showtime, seats));
        }

        public async Task<ApiResponse<bool>> ConfirmBooking(Guid bookingId)
        {
            var booking = await _unitOfWork.GetGenericRepo<Booking>().GetByIdAsync(bookingId)
                ?? throw new NotFoundException("Not found booking with this ID.");
            booking.Status = BookingStatus.Completed;
            _unitOfWork.GetGenericRepo<Booking>().Update(booking);
            await _unitOfWork.SaveChangesAsync();
            return ApiResponse<bool>.Success(true, "Booking confirmed successfully.");
        }

        public async Task<ApiResponse<bool>> DeleteBookingAsync(Guid userId, Guid bookingId)
        {
            var booking = await GetOwnedBookingAsync(userId, bookingId);

            if (booking.Status == BookingStatus.Completed)
                throw new BadRequestException("Completed bookings cannot be deleted.");

            var ticketRepo = _unitOfWork.GetGenericRepo<Ticket>();
            foreach (var ticket in booking.Tickets.ToList())
                ticketRepo.Delete(ticket);

            _unitOfWork.GetGenericRepo<Booking>().Delete(booking);
            await _unitOfWork.SaveChangesAsync();

            return ApiResponse<bool>.Success(true, "Booking deleted successfully.");
        }

        public async Task<ApiResponse<BookingResponse>> UpdateBookingAsync(Guid userId, Guid bookingId, BookingRequest request)
        {
            var now = DateTime.UtcNow;
            var booking = await GetOwnedBookingAsync(userId, bookingId);

            if (booking.Status != BookingStatus.Pending || booking.ExpiresAt <= now)
                throw new BadRequestException("Only active pending bookings can be updated.");

            var showtime = await GetValidShowtimeAsync(request.ShowtimeId, now);
            var seats = await GetValidSeatsAsync(showtime.HallId, request.SeatIds);

            await EnsureSeatsAvailableAndCleanStaleTicketsAsync(showtime.Id, request.SeatIds, now, excludeBookingId: bookingId);

            var ticketRepo = _unitOfWork.GetGenericRepo<Ticket>();
            foreach (var oldTicket in booking.Tickets.ToList())
                ticketRepo.Delete(oldTicket);

            var newTickets = seats.Select(seat => new Ticket
            {
                Id = Guid.NewGuid(),
                BookingId = booking.Id,
                SeatId = seat.Id,
                ShowTimeId = showtime.Id,
                Price = showtime.Price
            }).ToList();

            await ticketRepo.AddRangeAsync(newTickets);
            booking.Tickets = newTickets;
            booking.ExpiresAt = now.Add(BookingHoldDuration);

            _unitOfWork.GetGenericRepo<Booking>().Update(booking);
            await _unitOfWork.SaveChangesAsync();

            return ApiResponse<BookingResponse>.Success(MapToResponse(booking, showtime, seats),
                "Booking updated successfully.");
        }

        private async Task<Showtime> GetValidShowtimeAsync(Guid showtimeId, DateTime now)
        {
            var specification = new ShowtimeWithHallAndMovieSpecification(showtimeId);
            var showtime = await _unitOfWork.GetGenericRepo<Showtime>().GetByIdAsync(specification)
                ?? throw new NotFoundException("Not found showtime with this ID.");

            if (!showtime.Hall.isActive)
                throw new BadRequestException("This hall is currently inactive.");

            if (showtime.StartTime <= now)
                throw new BadRequestException("Cannot book tickets for a showtime that has already started.");

            return showtime;
        }

        private async Task<List<Seat>> GetValidSeatsAsync(Guid hallId, ICollection<Guid> seatIds)
        {
            var specification = new SeatsByIdsAndHallSpecification(hallId, seatIds);
            var seats = (await _unitOfWork.GetGenericRepo<Seat>().GetAllAsync(specification)).ToList();

            if (seats.Count != seatIds.Count)
                throw new BadRequestException("One or more selected seats are invalid or do not belong to this showtime's hall.");

            return seats;
        }

        private async Task EnsureSeatsAvailableAndCleanStaleTicketsAsync
            (Guid showtimeId, ICollection<Guid> seatIds, DateTime now, Guid? excludeBookingId = null)
        {
            var specification = new TicketsByShowtimeAndSeatsSpecification(showtimeId, seatIds);
            var existingTickets = (await _unitOfWork.GetGenericRepo<Ticket>()
                .GetAllAsync(specification, withTracking: true))
                .Where(t => excludeBookingId is null || t.BookingId != excludeBookingId.Value).ToList();

            var hasActiveConflict = existingTickets.Any(t => t.Booking.Status == BookingStatus.Completed ||
                (t.Booking.Status == BookingStatus.Pending && t.Booking.ExpiresAt > now));

            if (hasActiveConflict)
                throw new ConflictException("One or more selected seats are already booked.");

            var ticketRepo = _unitOfWork.GetGenericRepo<Ticket>();
            var bookingRepo = _unitOfWork.GetGenericRepo<Booking>();

            foreach (var staleTicket in existingTickets)
            {
                if (staleTicket.Booking.Status == BookingStatus.Pending && staleTicket.Booking.ExpiresAt <= now)
                {
                    staleTicket.Booking.Status = BookingStatus.Expired;
                    bookingRepo.Update(staleTicket.Booking);
                }
                ticketRepo.Delete(staleTicket);
            }
        }

        private async Task<Booking> GetOwnedBookingAsync(Guid userId, Guid bookingId)
        {
            var specification = new BookingWithDetailsSpecification(bookingId);
            var booking = await _unitOfWork.GetGenericRepo<Booking>().GetByIdAsync(specification)
                ?? throw new NotFoundException("Not found booking with this ID.");

            if (booking.UserId != userId)
                throw new ForbiddenException("You do not have permission to access this booking.");

            return booking;
        }

        private static BookingResponse MapToResponse(Booking booking, Showtime showtime, IEnumerable<Seat> seats)
        {
            var seatLookup = seats.ToDictionary(s => s.Id);
            var ticketResponses = booking.Tickets.Select(t =>
            {
                seatLookup.TryGetValue(t.SeatId, out var seat);
                return new TicketResponse
                {
                    Id = t.Id,
                    SeatId = t.SeatId,
                    RowLabel = seat?.RowLabel ?? string.Empty,
                    SeatNumber = seat?.SeatNumber ?? 0,
                    SeatType = seat?.Type ?? SeatType.Standard,
                    Price = t.Price
                };
            }).OrderBy(t => t.RowLabel).ThenBy(t => t.SeatNumber).ToList();

            return new BookingResponse
            {
                Id = booking.Id,
                ShowtimeId = showtime.Id,
                MovieTitle = showtime.Movie?.Title ?? string.Empty,
                HallName = showtime.Hall?.Name ?? string.Empty,
                ShowtimeStartTime = showtime.StartTime,
                CreatedAt = booking.CreatedAt,
                ExpiresAt = booking.ExpiresAt,
                Status = booking.Status,
                TotalPrice = ticketResponses.Sum(t => t.Price),
                Tickets = ticketResponses
            };
        }
    }
}