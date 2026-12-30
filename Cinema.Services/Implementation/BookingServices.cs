using Cinema.ServicesAbstraction.Abstractions.Email;
using Cinema.Shared.Dtos.Booking;
using Cinema.Shared.Dtos.Mails;
using System.Globalization;

using System.Security.Cryptography;
using System.Text;

namespace Cinema.Services.Implementation
{
    public class BookingServices(IUnitOfWork _unitOfWork, IEmailService _emailService, IOptions<JWT> _jwtOptions,
        UserManager<User> _userManager, IWebHostEnvironment _environment, ILogger<BookingServices> _logger,
        IConfiguration _config, IHttpContextAccessor _httpContextAccessor) : IBookingServices
    {
        private static readonly TimeSpan BookingHoldDuration = TimeSpan.FromMinutes(15);

        private void LogBookingAction(string action, Guid bookingId, string? details = null)
        {
            var principal = _httpContextAccessor.HttpContext?.User;
            var userId = principal?.FindFirstValue(ClaimTypes.NameIdentifier) ?? "Unknown";
            var userEmail = principal?.FindFirstValue(ClaimTypes.Email) ?? "Unknown";

            _logger.LogInformation(
                "Booking {Action} | BookingId: {BookingId} | Details: {Details} | ByUserId: {UserId} | ByUserEmail: {UserEmail} | At: {Timestamp}",
                action, bookingId, details ?? "-", userId, userEmail, DateTime.UtcNow);
        }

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

            LogBookingAction("Create", booking.Id, $"ShowtimeId: {showtime.Id}, Seats: {seats.Count}");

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
                return ApiResponse<BookingResponse>.Success(new BookingResponse(
                    booking.Id,
                    Guid.Empty,
                    string.Empty,
                    string.Empty,
                    default,
                    booking.CreatedAt,
                    booking.ExpiresAt,
                    booking.Status,
                    0m,
                    []));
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
                    return new BookingResponse(
                        booking.Id,
                        Guid.Empty,
                        string.Empty,
                        string.Empty,
                        default,
                        booking.CreatedAt,
                        booking.ExpiresAt,
                        booking.Status,
                        0m,
                        []);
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
                LogBookingAction("Expire", booking.Id);
                throw new BadRequestException("Booking has expired and cannot be confirmed.");
            }

            booking.Status = BookingStatus.Completed;
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            LogBookingAction("Confirm", booking.Id);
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
            LogBookingAction("Delete", booking.Id);

            return ApiResponse<bool>.Success(true, "Booking deleted successfully.");
        }

        public async Task<ApiResponse<BookingResponse>> UpdateBookingAsync(Guid userId, Guid bookingId, UpdateBookingRequest request, CancellationToken cancellationToken = default)
        {
            var now = DateTime.UtcNow;
            var booking = await GetOwnedBookingAsync(userId, bookingId, withTracking: true, cancellationToken);

            if (booking.Status != BookingStatus.Pending || booking.ExpiresAt <= now)
                throw new BadRequestException("Only active pending bookings can be updated.");

            if (booking.Payments.Any(p => p.Status == PaymentStatus.Pending))
                throw new BadRequestException("Cannot update a booking with a pending payment.");

            var currentShowtimeId = booking.Tickets.FirstOrDefault()?.ShowtimeId
                ?? throw new BadRequestException("Booking has no tickets.");

            var showtime = await GetValidShowtimeAsync(currentShowtimeId, now, cancellationToken);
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

            LogBookingAction("Update", booking.Id, $"Seats: {seats.Count}");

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

        private async Task<List<Seat>> GetValidSeatsAsync(Guid hallId, IReadOnlyCollection<Guid> seatIds, CancellationToken cancellationToken)
        {
            var specification = new SeatsByIdsAndHallSpecification(hallId, seatIds);
            var seats = (await _unitOfWork.GetGenericRepo<Seat>().GetAllAsync(specification, withTracking: false, cancellationToken)).ToList();

            if (seats.Count != seatIds.Count)
                throw new BadRequestException("One or more selected seats are invalid or do not belong to this showtime's hall.");

            return seats;
        }

        private async Task EnsureSeatsAvailableAndCleanStaleTicketsAsync(Guid showtimeId, IReadOnlyCollection<Guid> seatIds,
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
                return new TicketResponse(
                    t.Id,
                    t.SeatId,
                    seat?.RowLabel ?? string.Empty,
                    seat?.SeatNumber ?? 0,
                    seat?.Type ?? SeatType.Standard,
                    t.Price,
                    t.UsedAt);
            }).OrderBy(t => t.RowLabel).ThenBy(t => t.SeatNumber).ToList();

            return new BookingResponse(
                booking.Id,
                showtime.Id,
                showtime.Movie?.Title ?? string.Empty,
                showtime.Hall?.Name ?? string.Empty,
                showtime.StartTime,
                booking.CreatedAt,
                booking.ExpiresAt,
                booking.Status,
                ticketResponses.Sum(t => t.Price),
                ticketResponses);
        }

        public async Task<ApiResponse<bool>> CancelBookingAsync(Guid userId, Guid bookingId, CancellationToken cancellationToken = default)
        {
            var booking = await GetOwnedBookingAsync(userId, bookingId, withTracking: true, cancellationToken);

            if (booking.Status != BookingStatus.Completed)
                throw new BadRequestException("Only completed bookings can be cancelled.");

            if (booking.Tickets.Any(t => t.UsedAt is not null))
                throw new BadRequestException("Cannot cancel a booking after tickets have been checked in.");

            var showtimeId = booking.Tickets.FirstOrDefault()?.ShowtimeId
                ?? throw new BadRequestException("Booking has no tickets.");

            var showtime = await _unitOfWork.GetGenericRepo<Showtime>().GetByIdAsync(showtimeId, cancellationToken)
                ?? throw new NotFoundException("Not found showtime with this ID.");

            var originalAmount = booking.Payments.FirstOrDefault(p => p.Status == PaymentStatus.Success)?.Amount
                ?? booking.Tickets.Sum(t => t.Price);

            var (refundAmount, deductionPercent) = CalculateRefund(originalAmount, showtime.StartTime - DateTime.UtcNow);

            booking.Status = BookingStatus.Cancelled;
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            LogBookingAction("Cancel", booking.Id, $"Refund: {refundAmount:0.00} EGP, Fee: {deductionPercent}%");

            var emailJobId = BackgroundJob.Enqueue<IBookingServices>(s => s.SendRefundQrEmailAsync(booking.Id, refundAmount, deductionPercent));
            BackgroundJob.ContinueJobWith<IBookingServices>(emailJobId, s => s.DeleteCancelledBookingTicketsAsync(booking.Id));

            return ApiResponse<bool>.Success(
                true,
                $"Booking cancelled ({deductionPercent}% fee applied). Refund amount: {refundAmount:0.00} EGP. Please visit the cashier with the QR code sent to your email.");
        }

        public async Task<ApiResponse<RefundResponse>> RefundAsync(RefundRequest request, CancellationToken cancellationToken = default)
        {
            if (!TryParseAndVerifyRefundCode(request.RefundCode, out var bookingId, out var deductionPercent, out var refundAmount))
                throw new BadRequestException("Invalid refund QR code.");

            var booking = await _unitOfWork.GetGenericRepo<Booking>()
                .GetByIdAsync(new BookingWithDetailsSpecification(bookingId), withTracking: true, cancellationToken)
                ?? throw new NotFoundException("Not found booking with this ID.");

            if (booking.Status == BookingStatus.Refunded)
                throw new BadRequestException("This booking has already been refunded.");

            if (booking.Status != BookingStatus.Cancelled)
                throw new BadRequestException($"Only cancelled bookings can be refunded. Current status: {booking.Status}.");

            var originalAmount = booking.Payments.FirstOrDefault(p => p.Status == PaymentStatus.Success)?.Amount
                ?? booking.Tickets.Sum(t => t.Price);

            var refundedAt = DateTimeOffset.UtcNow;
            booking.Status = BookingStatus.Refunded;
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            LogBookingAction("Refund", booking.Id, $"Refund: {refundAmount:0.00} EGP, Fee: {deductionPercent}%");

            return ApiResponse<RefundResponse>.Success(
                new RefundResponse(booking.Id, originalAmount, deductionPercent, refundAmount, refundedAt),
                "Cash refund processed successfully.");
        }

        public async Task SendRefundQrEmailAsync(Guid bookingId, decimal refundAmount, int deductionPercent)
        {
            var booking = await _unitOfWork.GetGenericRepo<Booking>()
                .GetByIdAsync(new BookingWithDetailsSpecification(bookingId), withTracking: false);

            if (booking is null || booking.Status != BookingStatus.Cancelled || booking.Tickets.Count == 0)
                return;

            var user = await _userManager.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == booking.UserId);

            var targetEmail = _environment.IsDevelopment() && !string.IsNullOrWhiteSpace(_config["Admin:Email"])
                ? _config["Admin:Email"]!
                : user?.Email;

            if (string.IsNullOrWhiteSpace(targetEmail))
                return;

            var showtimeId = booking.Tickets.First().ShowtimeId;
            var showtime = await _unitOfWork.GetGenericRepo<Showtime>()
                .GetByIdAsync(new ShowtimeWithHallAndMovieSpecification(showtimeId), withTracking: false);

            if (showtime is null)
                return;

            var seatIds = booking.Tickets.Select(t => t.SeatId).ToList();
            var seats = (await _unitOfWork.GetGenericRepo<Seat>()
                .GetAllAsync(new SeatsByIdsAndHallSpecification(showtime.HallId, seatIds), withTracking: false))
                .OrderBy(s => s.RowLabel)
                .ThenBy(s => s.SeatNumber)
                .Select(s => $"{s.RowLabel}{s.SeatNumber}")
                .ToList();

            var originalAmount = booking.Payments.FirstOrDefault(p => p.Status == PaymentStatus.Success)?.Amount
                ?? booking.Tickets.Sum(t => t.Price);

            var fullName = $"{user?.FirstName} {user?.LastName}".Trim();
            var mail = new RefundMail(
                string.IsNullOrWhiteSpace(fullName) ? "Guest" : fullName,
                showtime.Movie?.Title ?? "Movie",
                showtime.Hall?.Name ?? "Hall",
                showtime.StartTime.ToString("ddd, dd MMM yyyy - hh:mm tt"),
                seats,
                originalAmount,
                deductionPercent,
                refundAmount,
                GenerateRefundCode(booking.Id, deductionPercent, refundAmount));

            await _emailService.SendRefundVoucherAsync(targetEmail, "Cinema - Your Refund QR Code", mail);
        }

        public async Task DeleteCancelledBookingTicketsAsync(Guid bookingId)
        {
            var booking = await _unitOfWork.GetGenericRepo<Booking>()
                .GetByIdAsync(new BookingWithDetailsSpecification(bookingId), withTracking: true);

            if (booking is null || booking.Status is not (BookingStatus.Cancelled or BookingStatus.Refunded))
                return;

            if (booking.Tickets.Count == 0)
                return;

            var deletedCount = booking.Tickets.Count;
            var ticketRepo = _unitOfWork.GetGenericRepo<Ticket>();
            foreach (var ticket in booking.Tickets.ToList())
                ticketRepo.Delete(ticket);

            await _unitOfWork.SaveChangesAsync();
            LogBookingAction("DeleteCancelledTickets", booking.Id, $"{deletedCount} ticket(s)");
        }

        private static (decimal RefundAmount, int DeductionPercent) CalculateRefund(decimal originalAmount, TimeSpan timeUntilShowtime)
        {
            var deductionPercent = timeUntilShowtime.TotalHours switch
            {
                >= 12 => 5,
                >= 6 => 30,
                >= 1 => 50,
                _ => throw new BadRequestException("Cannot cancel a booking less than 1 hour before the showtime.")
            };

            var refundAmount = Math.Round(originalAmount * (100 - deductionPercent) / 100m, 2, MidpointRounding.AwayFromZero);
            return (refundAmount, deductionPercent);
        }

        private string GenerateRefundCode(Guid bookingId, int deductionPercent, decimal refundAmount)
        {
            var amountText = refundAmount.ToString("0.00", CultureInfo.InvariantCulture);
            var signature = ComputeRefundSignature(bookingId, deductionPercent, amountText);
            return $"REFUND:{bookingId:D}:{deductionPercent}:{amountText}:{Convert.ToHexString(signature)}";
        }

        private bool TryParseAndVerifyRefundCode(string refundCode, out Guid bookingId, out int deductionPercent, out decimal refundAmount)
        {
            bookingId = Guid.Empty;
            deductionPercent = 0;
            refundAmount = 0m;

            if (string.IsNullOrWhiteSpace(refundCode))
                return false;

            var parts = refundCode.Trim().Split(':');
            if (parts.Length != 5 || !string.Equals(parts[0], "REFUND", StringComparison.OrdinalIgnoreCase))
                return false;

            if (!Guid.TryParse(parts[1], out bookingId) ||
                !int.TryParse(parts[2], NumberStyles.None, CultureInfo.InvariantCulture, out deductionPercent) ||
                !decimal.TryParse(parts[3], NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out refundAmount))
                return false;

            try
            {
                var receivedSignature = Convert.FromHexString(parts[4]);
                var expectedSignature = ComputeRefundSignature(bookingId, deductionPercent, parts[3]);
                return CryptographicOperations.FixedTimeEquals(expectedSignature, receivedSignature);
            }
            catch (FormatException)
            {
                return false;
            }
        }

        private byte[] ComputeRefundSignature(Guid bookingId, int deductionPercent, string amountText)
        {
            var secret = _jwtOptions.Value.SecretKey;
            if (string.IsNullOrWhiteSpace(secret))
                throw new InvalidOperationException("JWT:SecretKey configuration is missing.");

            var payload = Encoding.UTF8.GetBytes($"refund:{bookingId:D}:{deductionPercent}:{amountText}");
            var hash = HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), payload);
            return hash[..16];
        }
    }
}