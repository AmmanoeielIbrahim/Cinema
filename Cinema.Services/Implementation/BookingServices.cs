using Cinema.Shared.Dtos.Booking;
using Cinema.Shared.Enums;
using Microsoft.EntityFrameworkCore;

namespace Cinema.Services.Implementation
{
    public class BookingServices(IUnitOfWork _unitOfWork) : IBookingServices
    {
        private static readonly TimeSpan BookingHoldDuration = TimeSpan.FromMinutes(15);

        public async Task<ApiResponse<BookingResponse>> CreateBookingAsync(Guid userId, BookingRequest request, CancellationToken cancellationToken = default)
        {
            var now = DateTime.UtcNow;
            var showtime = await GetValidShowtimeAsync(request.ShowtimeId, now, cancellationToken);
            var seats = await GetValidSeatsAsync(showtime.HallId, request.SeatIds, cancellationToken);

            await EnsureSeatsAvailableAndCleanStaleTicketsAsync(showtime.Id, request.SeatIds, now, cancellationToken: cancellationToken);

            var bookingId = Guid.CreateVersion7();
            var booking = new Booking
            {
                Id = bookingId,
                UserId = userId,
                CreatedAt = now,
                ExpiresAt = now.Add(BookingHoldDuration),
                Status = BookingStatus.Pending,
                Tickets = seats.Select(seat => new Ticket
                {
                    Id = Guid.CreateVersion7(),
                    BookingId = bookingId,
                    SeatId = seat.Id,
                    ShowtimeId = showtime.Id,
                    Price = showtime.Price
                }).ToList()
            };

            await _unitOfWork.GetGenericRepo<Booking>().AddAsync(booking, cancellationToken);

            try
            {
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException)
            {
                throw new ConflictException("One or more selected seats are already booked.");
            }

            return ApiResponse<BookingResponse>.Success(
                MapToResponse(booking, showtime, seats),
                "Booking created successfully.");
        }

        public async Task<ApiResponse<BookingResponse>> GetBookingAsync(Guid userId, Guid bookingId, CancellationToken cancellationToken = default)
        {
            var booking = await GetOwnedBookingAsync(userId, bookingId, withTracking: false, cancellationToken);
            var showtimeId = booking.Tickets.FirstOrDefault()?.ShowtimeId;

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
                .GetByIdAsync(new ShowtimeWithHallAndMovieSpecification(showtimeId.Value), withTracking: false, cancellationToken)
                ?? throw new NotFoundException("Not found showtime with this ID.");

            var seatIds = booking.Tickets.Select(t => t.SeatId).ToList();
            var seats = (await _unitOfWork.GetGenericRepo<Seat>()
                .GetAllAsync(new SeatsByIdsAndHallSpecification(showtime.HallId, seatIds), withTracking: false, cancellationToken))
                .ToList();

            return ApiResponse<BookingResponse>.Success(MapToResponse(booking, showtime, seats));
        }

        public async Task<ApiResponse<IEnumerable<BookingResponse>>> GetMyBookingsAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            var bookings = (await _unitOfWork.GetGenericRepo<Booking>()
                .GetAllAsync(new BookingsByUserSpecification(userId), withTracking: false, cancellationToken))
                .ToList();

            if (bookings.Count == 0)
                return ApiResponse<IEnumerable<BookingResponse>>.Success([]);

            var showtimeIds = bookings
                .SelectMany(b => b.Tickets)
                .Select(t => t.ShowtimeId)
                .Distinct()
                .ToList();

            var showtimeLookup = new Dictionary<Guid, Showtime>();
            var hallSeatLookup = new Dictionary<Guid, List<Seat>>();

            foreach (var showtimeId in showtimeIds)
            {
                var showtime = await _unitOfWork.GetGenericRepo<Showtime>()
                    .GetByIdAsync(new ShowtimeWithHallAndMovieSpecification(showtimeId), withTracking: false, cancellationToken);
                if (showtime is not null)
                    showtimeLookup[showtimeId] = showtime;
            }

            foreach (var group in bookings
                .SelectMany(b => b.Tickets)
                .Where(t => showtimeLookup.ContainsKey(t.ShowtimeId))
                .GroupBy(t => showtimeLookup[t.ShowtimeId].HallId))
            {
                var seatIds = group.Select(t => t.SeatId).Distinct().ToList();
                var seats = (await _unitOfWork.GetGenericRepo<Seat>()
                    .GetAllAsync(new SeatsByIdsAndHallSpecification(group.Key, seatIds), withTracking: false, cancellationToken))
                    .ToList();
                hallSeatLookup[group.Key] = seats;
            }

            var responses = bookings.Select(booking =>
            {
                var showtimeId = booking.Tickets.FirstOrDefault()?.ShowtimeId;
                if (showtimeId is null || !showtimeLookup.TryGetValue(showtimeId.Value, out var showtime))
                {
                    return new BookingResponse
                    {
                        Id = booking.Id,
                        CreatedAt = booking.CreatedAt,
                        ExpiresAt = booking.ExpiresAt,
                        Status = booking.Status
                    };
                }

                var seats = hallSeatLookup.TryGetValue(showtime.HallId, out var hallSeats) ? hallSeats : [];
                return MapToResponse(booking, showtime, seats);
            }).ToList();

            return ApiResponse<IEnumerable<BookingResponse>>.Success(responses);
        }

        public async Task<ApiResponse<bool>> ConfirmBooking(Guid bookingId, CancellationToken cancellationToken = default)
        {
            var booking = await _unitOfWork.GetGenericRepo<Booking>().GetByIdAsync(bookingId, cancellationToken)
                ?? throw new NotFoundException("Not found booking with this ID.");

            if (booking.Status != BookingStatus.Pending)
                throw new BadRequestException("Only pending bookings can be confirmed.");

            if (booking.ExpiresAt <= DateTime.UtcNow)
            {
                booking.Status = BookingStatus.Expired;
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                throw new BadRequestException("Booking has expired and cannot be confirmed.");
            }

            booking.Status = BookingStatus.Completed;
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return ApiResponse<bool>.Success(true, "Booking confirmed successfully.");
        }

        public async Task<ApiResponse<bool>> DeleteBookingAsync(Guid userId, Guid bookingId, CancellationToken cancellationToken = default)
        {
            var booking = await GetOwnedBookingAsync(userId, bookingId, withTracking: true, cancellationToken);

            if (booking.Status == BookingStatus.Completed)
                throw new BadRequestException("Completed bookings cannot be deleted.");

            if (booking.Payments.Any(p => p.Status == PaymentStatus.Pending))
                throw new BadRequestException("Cannot delete a booking with a pending payment.");

            var ticketRepo = _unitOfWork.GetGenericRepo<Ticket>();
            foreach (var ticket in booking.Tickets.ToList())
                ticketRepo.Delete(ticket);

            _unitOfWork.GetGenericRepo<Booking>().Delete(booking);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return ApiResponse<bool>.Success(true, "Booking deleted successfully.");
        }

        public async Task<ApiResponse<BookingResponse>> UpdateBookingAsync(Guid userId, Guid bookingId, BookingRequest request, CancellationToken cancellationToken = default)
        {
            var now = DateTime.UtcNow;
            var booking = await GetOwnedBookingAsync(userId, bookingId, withTracking: true, cancellationToken);

            if (booking.Status != BookingStatus.Pending || booking.ExpiresAt <= now)
                throw new BadRequestException("Only active pending bookings can be updated.");

            if (booking.Payments.Any(p => p.Status == PaymentStatus.Pending))
                throw new BadRequestException("Cannot update a booking with a pending payment.");

            var showtime = await GetValidShowtimeAsync(request.ShowtimeId, now, cancellationToken);
            var seats = await GetValidSeatsAsync(showtime.HallId, request.SeatIds, cancellationToken);

            await EnsureSeatsAvailableAndCleanStaleTicketsAsync(showtime.Id, request.SeatIds, now, excludeBookingId: bookingId, cancellationToken: cancellationToken);

            var ticketRepo = _unitOfWork.GetGenericRepo<Ticket>();
            foreach (var oldTicket in booking.Tickets.ToList())
                ticketRepo.Delete(oldTicket);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var newTickets = seats.Select(seat => new Ticket
            {
                Id = Guid.CreateVersion7(),
                BookingId = booking.Id,
                SeatId = seat.Id,
                ShowtimeId = showtime.Id,
                Price = showtime.Price
            }).ToList();

            await ticketRepo.AddRangeAsync(newTickets, cancellationToken);
            booking.Tickets = newTickets;
            booking.ExpiresAt = now.Add(BookingHoldDuration);

            try
            {
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException)
            {
                throw new ConflictException("One or more selected seats are already booked.");
            }

            return ApiResponse<BookingResponse>.Success(MapToResponse(booking, showtime, seats),
                "Booking updated successfully.");
        }

        private async Task<Showtime> GetValidShowtimeAsync(Guid showtimeId, DateTime now, CancellationToken cancellationToken)
        {
            var specification = new ShowtimeWithHallAndMovieSpecification(showtimeId);
            var showtime = await _unitOfWork.GetGenericRepo<Showtime>().GetByIdAsync(specification, withTracking: false, cancellationToken)
                ?? throw new NotFoundException("Not found showtime with this ID.");

            if (!showtime.Hall.IsActive)
                throw new BadRequestException("This hall is currently inactive.");

            if (showtime.StartTime <= now)
                throw new BadRequestException("Cannot book tickets for a showtime that has already started.");

            return showtime;
        }

        private async Task<List<Seat>> GetValidSeatsAsync(Guid hallId, ICollection<Guid> seatIds, CancellationToken cancellationToken)
        {
            var specification = new SeatsByIdsAndHallSpecification(hallId, seatIds);
            var seats = (await _unitOfWork.GetGenericRepo<Seat>().GetAllAsync(specification, withTracking: false, cancellationToken)).ToList();

            if (seats.Count != seatIds.Count)
                throw new BadRequestException("One or more selected seats are invalid or do not belong to this showtime's hall.");

            return seats;
        }

        private async Task EnsureSeatsAvailableAndCleanStaleTicketsAsync(Guid showtimeId, ICollection<Guid> seatIds,
            DateTime now, Guid? excludeBookingId = null, CancellationToken cancellationToken = default)
        {
            var specification = new TicketsByShowtimeAndSeatsSpecification(showtimeId, seatIds);
            var existingTickets = (await _unitOfWork.GetGenericRepo<Ticket>()
                .GetAllAsync(specification, withTracking: true, cancellationToken))
                .Where(t => excludeBookingId is null || t.BookingId != excludeBookingId.Value).ToList();

            var hasActiveConflict = existingTickets.Any(t => t.Booking.Status == BookingStatus.Completed ||
                (t.Booking.Status == BookingStatus.Pending && t.Booking.ExpiresAt > now));

            if (hasActiveConflict)
                throw new ConflictException("One or more selected seats are already booked.");

            if (existingTickets.Count == 0)
                return;

            var ticketRepo = _unitOfWork.GetGenericRepo<Ticket>();

            foreach (var staleTicket in existingTickets)
            {
                if (staleTicket.Booking.Status == BookingStatus.Pending && staleTicket.Booking.ExpiresAt <= now)
                    staleTicket.Booking.Status = BookingStatus.Expired;

                ticketRepo.Delete(staleTicket);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        private async Task<Booking> GetOwnedBookingAsync(Guid userId, Guid bookingId, bool withTracking, CancellationToken cancellationToken)
        {
            var specification = new BookingWithDetailsSpecification(bookingId);
            var booking = await _unitOfWork.GetGenericRepo<Booking>().GetByIdAsync(specification, withTracking, cancellationToken)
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