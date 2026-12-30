using Cinema.ServicesAbstraction.Abstractions.Email;
using Cinema.Shared.Dtos.Mails;
using Cinema.Shared.Dtos.Payment;
using System.Globalization;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Cinema.Services.Implementation
{
    public class PaymentServices(
        IUnitOfWork _unitOfWork,
        IOptions<PaymobSettings> _paymobOptions,
        UserManager<User> _userManager,
        IBookingServices _bookingServices,
        IEmailService _emailService,
        IConfiguration _config,
        IWebHostEnvironment _environment,
        HttpClient _httpClient,
        IDistributedCache _cache,
        ILogger<PaymentServices> _logger) : IPaymentServices
    {
        private static readonly JsonSerializerOptions WebhookJsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        private static string GetCheckoutUrlCacheKey(Guid paymentId) => $"payment:checkout:{paymentId}";

        private void LogPaymentAction(string action, Payment payment, Guid? actorUserId = null)
        {
            _logger.LogInformation(
                "Payment {Action} | PaymentId: {PaymentId} | BookingId: {BookingId} | Amount: {Amount} | Method: {Method} | Provider: {Provider} | Status: {Status} | TransactionRef: {TransactionRef} | ByUserId: {UserId} | At: {Timestamp}",
                action,
                payment.Id,
                payment.BookingId,
                payment.Amount,
                payment.Method,
                payment.Provider,
                payment.Status,
                payment.TransactionRef ?? "None",
                actorUserId?.ToString() ?? "PaymobWebhook",
                DateTime.UtcNow);
        }

        private async Task<string> GetAuthTokenAsync(CancellationToken cancellationToken)
        {
            string url = $"{_paymobOptions.Value.BaseUrl.TrimEnd('/')}/api/auth/tokens";
            using var response = await _httpClient.PostAsJsonAsync(url, new { api_key = _paymobOptions.Value.ApiKey }, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("Paymob auth token request failed | StatusCode: {StatusCode} | Reason: {Reason}",
                    (int)response.StatusCode, response.ReasonPhrase);
                throw new BadRequestException($"Failed to get auth token: {response.ReasonPhrase}");
            }

            var result = await response.Content.ReadFromJsonAsync<AutTokenResponse>(cancellationToken)
                ?? throw new BadRequestException("Auth token is null");

            return result.token;
        }

        private async Task<int> CreateOrderAsync(decimal amount, string authToken, Guid paymentId, CancellationToken cancellationToken)
        {
            string url = $"{_paymobOptions.Value.BaseUrl.TrimEnd('/')}/api/ecommerce/orders";
            using var response = await _httpClient.PostAsJsonAsync(url, new
            {
                auth_token = authToken,
                delivery_needed = false,
                amount_cents = Convert.ToInt64(Math.Round(amount * 100m, MidpointRounding.AwayFromZero)),
                currency = _paymobOptions.Value.Currency,
                merchant_order_id = paymentId.ToString(),
                items = Array.Empty<object>()
            }, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("Paymob create order failed | PaymentId: {PaymentId} | StatusCode: {StatusCode} | Reason: {Reason}",
                    paymentId, (int)response.StatusCode, response.ReasonPhrase);
                throw new BadRequestException($"Failed to create Paymob order: {response.ReasonPhrase}");
            }

            var result = await response.Content.ReadFromJsonAsync<OrderResponse>(cancellationToken)
                ?? throw new BadRequestException("Paymob order response is null");

            return result.Id;
        }

        private async Task<string> GetPaymentKeysAsync(decimal amount, string authToken,
            int orderId, User user, string integrationId, CancellationToken cancellationToken)
        {
            string url = $"{_paymobOptions.Value.BaseUrl.TrimEnd('/')}/api/acceptance/payment_keys";
            using var response = await _httpClient.PostAsJsonAsync(url, new
            {
                auth_token = authToken,
                amount_cents = Convert.ToInt64(Math.Round(amount * 100m, MidpointRounding.AwayFromZero)),
                expiration = 3600,
                order_id = orderId,
                billing_data = new
                {
                    apartment = "NA",
                    first_name = string.IsNullOrWhiteSpace(user.FirstName) ? "NA" : user.FirstName,
                    last_name = string.IsNullOrWhiteSpace(user.LastName) ? "NA" : user.LastName,
                    street = "NA",
                    building = "NA",
                    phone_number = string.IsNullOrWhiteSpace(user.PhoneNumber) ? "+201000000000" : user.PhoneNumber,
                    city = "NA",
                    country = "EG",
                    email = string.IsNullOrWhiteSpace(user.Email) ? "user@cinema.local" : user.Email,
                    floor = "NA",
                    state = "NA",
                    shipping_method = "NA",
                    postal_code = "NA"
                },
                currency = _paymobOptions.Value.Currency,
                integration_id = integrationId
            }, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("Paymob payment key request failed | OrderId: {OrderId} | StatusCode: {StatusCode} | Reason: {Reason}",
                    orderId, (int)response.StatusCode, response.ReasonPhrase);
                throw new BadRequestException($"Failed to get Paymob payment key: {response.ReasonPhrase}");
            }

            var result = await response.Content.ReadFromJsonAsync<PeymentKeysResponse>(cancellationToken)
                ?? throw new BadRequestException("Paymob payment key response is null");

            return result.token;
        }

        private async Task<PaymobPaymentResult> CreatePaymentLinkAsync(decimal amount, User user,
            Guid paymentId, PaymentMethod method, CancellationToken cancellationToken = default)
        {
            var settings = _paymobOptions.Value;
            var integrationId = method switch
            {
                PaymentMethod.Card => settings.CardIntegrationId,
                PaymentMethod.Wallet => settings.WalletIntegrationId,
                _ => throw new BadRequestException("Unsupported Paymob payment method.")
            };

            if (string.IsNullOrWhiteSpace(integrationId))
                throw new InvalidOperationException($"Paymob integration ID for '{method}' is not configured.");

            string authToken = await GetAuthTokenAsync(cancellationToken);
            int orderId = await CreateOrderAsync(amount, authToken, paymentId, cancellationToken);
            string paymentToken = await GetPaymentKeysAsync(amount, authToken, orderId, user, integrationId, cancellationToken);

            string link = $"{settings.BaseUrl.TrimEnd('/')}/api/acceptance/iframes/{settings.IframedId}?payment_token={paymentToken}";
            return new PaymobPaymentResult(link, orderId.ToString(CultureInfo.InvariantCulture));
        }

        public async Task<ApiResponse<PaymentResponse>> CreatePaymobPaymentAsync(
            Guid userId,
            CreatePaymobPaymentRequest request,
            CancellationToken cancellationToken = default)
        {
            var settings = _paymobOptions.Value;
            if (string.IsNullOrWhiteSpace(settings.ApiKey) || string.IsNullOrWhiteSpace(settings.IframedId))
                throw new InvalidOperationException("Paymob ApiKey or IframedId configuration is missing.");

            var booking = await _unitOfWork.GetGenericRepo<Booking>()
                .GetByIdAsync(new BookingWithDetailsSpecification(request.BookingId), withTracking: true, cancellationToken)
                ?? throw new NotFoundException("Not found booking with this ID.");

            if (booking.UserId != userId)
                throw new ForbiddenException("You do not have permission to pay for this booking.");

            ValidatePayableBooking(booking);

            var existingPending = booking.Payments
                .FirstOrDefault(p => p.Status == PaymentStatus.Pending);

            if (existingPending is not null)
            {
                if (existingPending.Method != request.Method)
                    throw new ConflictException("There is already a pending payment for this booking with a different payment method.");

                var cachedUrl = await _cache.GetStringAsync(GetCheckoutUrlCacheKey(existingPending.Id), cancellationToken);
                if (!string.IsNullOrEmpty(cachedUrl))
                    return ApiResponse<PaymentResponse>.Success(
                        MapToResponse(existingPending, cachedUrl),
                        "A pending payment link already exists for this booking.");

                throw new ConflictException("A pending payment is already in progress for this booking.");
            }

            var user = await _userManager.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken)
                ?? throw new NotFoundException("Not Found user with this Account.");

            var amount = booking.Tickets.Sum(t => t.Price);
            var payment = new Payment
            {
                Id = Guid.CreateVersion7(),
                BookingId = booking.Id,
                Amount = amount,
                Method = request.Method,
                Provider = PaymentProvider.Paymob,
                Status = PaymentStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            var paymobResult = await CreatePaymentLinkAsync(amount, user, payment.Id, request.Method, cancellationToken);
            payment.TransactionRef = paymobResult.OrderId;

            await _unitOfWork.GetGenericRepo<Payment>().AddAsync(payment, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var remaining = booking.ExpiresAt - DateTime.UtcNow;
            if (remaining > TimeSpan.Zero)
            {
                var ttl = remaining > TimeSpan.FromHours(1) ? TimeSpan.FromHours(1) : remaining;
                await _cache.SetStringAsync(
                    GetCheckoutUrlCacheKey(payment.Id),
                    paymobResult.PaymentUrl,
                    new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = ttl },
                    cancellationToken);
            }

            LogPaymentAction("Initiated", payment, userId);

            return ApiResponse<PaymentResponse>.Success(MapToResponse(payment, paymobResult.PaymentUrl),
                "Payment initiated successfully.");
        }

        public async Task<ApiResponse<PaymentResponse>> CreateCashierWalkInPaymentAsync(
            Guid cashierUserId,
            CashierWalkInRequest request,
            CancellationToken cancellationToken = default)
        {
            var now = DateTime.UtcNow;

            var showtime = await _unitOfWork.GetGenericRepo<Showtime>()
                .GetByIdAsync(new ShowtimeWithHallAndMovieSpecification(request.ShowtimeId), withTracking: false, cancellationToken)
                ?? throw new NotFoundException("Not found showtime with this ID.");

            if (!showtime.Hall.IsActive)
                throw new BadRequestException("This hall is currently inactive.");

            if (showtime.StartTime <= now)
                throw new BadRequestException("Cannot book tickets for a showtime that has already started.");

            var seatIds = request.SeatIds.ToList();
            var seats = (await _unitOfWork.GetGenericRepo<Seat>()
                .GetAllAsync(new SeatsByIdsAndHallSpecification(showtime.HallId, seatIds), withTracking: false, cancellationToken))
                .ToList();

            if (seats.Count != seatIds.Count)
                throw new BadRequestException("One or more selected seats are invalid or do not belong to this showtime's hall.");

            var existingTickets = (await _unitOfWork.GetGenericRepo<Ticket>()
                .GetAllAsync(new TicketsByShowtimeAndSeatsSpecification(showtime.Id, seatIds), withTracking: true, cancellationToken))
                .ToList();

            var hasActiveConflict = existingTickets.Any(t => t.Booking.Status == BookingStatus.Completed ||
                (t.Booking.Status == BookingStatus.Pending && t.Booking.ExpiresAt > now));

            if (hasActiveConflict)
                throw new ConflictException("One or more selected seats are already booked.");

            if (existingTickets.Count > 0)
            {
                var ticketRepo = _unitOfWork.GetGenericRepo<Ticket>();
                foreach (var staleTicket in existingTickets)
                {
                    if (staleTicket.Booking.Status == BookingStatus.Pending && staleTicket.Booking.ExpiresAt <= now)
                        staleTicket.Booking.Status = BookingStatus.Expired;

                    ticketRepo.Delete(staleTicket);
                }

                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }

            var bookingId = Guid.CreateVersion7();
            var booking = new Booking
            {
                Id = bookingId,
                UserId = cashierUserId,
                CreatedAt = now,
                ExpiresAt = now,
                Status = BookingStatus.Completed,
                Tickets = seats.Select(seat => new Ticket
                {
                    Id = Guid.CreateVersion7(),
                    BookingId = bookingId,
                    SeatId = seat.Id,
                    ShowtimeId = showtime.Id,
                    Price = showtime.Price
                }).ToList()
            };

            var payment = new Payment
            {
                Id = Guid.CreateVersion7(),
                BookingId = bookingId,
                Amount = seats.Count * showtime.Price,
                Method = request.Method,
                Provider = PaymentProvider.None,
                Status = PaymentStatus.Success,
                TransactionRef = string.IsNullOrWhiteSpace(request.TransactionRef) ? null : request.TransactionRef.Trim(),
                CreatedAt = now,
                PaidAt = now
            };

            await _unitOfWork.GetGenericRepo<Booking>().AddAsync(booking, cancellationToken);
            await _unitOfWork.GetGenericRepo<Payment>().AddAsync(payment, cancellationToken);

            try
            {
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException)
            {
                throw new ConflictException("One or more selected seats are already booked or transaction reference is duplicated.");
            }

            LogPaymentAction("WalkInCompleted", payment, cashierUserId);

            if (!string.IsNullOrWhiteSpace(request.CustomerEmail))
                BackgroundJob.Enqueue<IPaymentServices>(s => s.SendTicketEmailAsync(bookingId, request.CustomerEmail));

            return ApiResponse<PaymentResponse>.Success(
                MapToResponse(payment, null),
                "Walk-in booking completed and paid.");
        }

        public async Task<ApiResponse<PaymentResponse>> GetPaymentByIdAsync(
            Guid userId,
            Guid paymentId,
            CancellationToken cancellationToken = default)
        {
            var payment = await _unitOfWork.GetGenericRepo<Payment>()
                .GetByIdAsync(new PaymentByIdWithBookingSpecification(paymentId), withTracking: false, cancellationToken)
                ?? throw new NotFoundException("Not found payment with this ID.");

            if (payment.Booking.UserId != userId)
                throw new ForbiddenException("You do not have permission to access this payment.");

            return ApiResponse<PaymentResponse>.Success(MapToResponse(payment, null));
        }

        public async Task<ApiResponse<bool>> HandlePaymobWebhookAsync(
            string payloadJson,
            string receivedHmac,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(_paymobOptions.Value.HmacSecret))
                throw new InvalidOperationException("Paymob:HmacSecret configuration is missing.");

            if (string.IsNullOrWhiteSpace(receivedHmac))
            {
                _logger.LogWarning("Paymob webhook rejected due to missing HMAC signature.");
                throw new UnauthenticationException("Missing Paymob HMAC signature.");
            }

            using var doc = JsonDocument.Parse(payloadJson);
            if (!doc.RootElement.TryGetProperty("obj", out var objElement))
                throw new BadRequestException("Invalid Paymob webhook payload.");

            var model = objElement.Deserialize<PaymobTransaction>(WebhookJsonOptions);
            if (!VerifyHmac(model, receivedHmac))
            {
                _logger.LogWarning("Paymob webhook rejected due to invalid HMAC signature | OrderId: {OrderId} | At: {Timestamp}",
                    model?.Order?.Id, DateTime.UtcNow);
                throw new UnauthenticationException("Invalid Paymob HMAC signature.");
            }

            var orderId = model!.Order.Id.ToString(CultureInfo.InvariantCulture);
            var payment = await _unitOfWork.GetGenericRepo<Payment>()
                .GetByIdAsync(new PaymentByTransactionRefSpecification(orderId), withTracking: true, cancellationToken);

            if (payment is null)
            {
                _logger.LogError("Paymob webhook payment not found | OrderId: {OrderId}", orderId);
                throw new NotFoundException("Payment not found.");
            }

            // Idempotent webhook handling
            if (payment.Status == PaymentStatus.Success)
            {
                LogPaymentAction("WebhookDuplicate", payment);
                return ApiResponse<bool>.Success(true, "Payment already processed.");
            }

            if (model.Success)
            {
                if (payment.Booking.Status == BookingStatus.Completed)
                {
                    LogPaymentAction("WebhookBookingAlreadyCompleted", payment);
                    await _cache.RemoveAsync(GetCheckoutUrlCacheKey(payment.Id), cancellationToken);
                    return ApiResponse<bool>.Success(true, "Booking is already paid and completed.");
                }

                payment.Status = PaymentStatus.Success;
                payment.PaidAt = DateTime.UtcNow;

                await _unitOfWork.SaveChangesAsync(cancellationToken);
                await _cache.RemoveAsync(GetCheckoutUrlCacheKey(payment.Id), cancellationToken);
                LogPaymentAction("Confirmed", payment);
                await _bookingServices.ConfirmBooking(payment.BookingId, cancellationToken);

                BackgroundJob.Enqueue<IPaymentServices>(s => s.SendTicketEmailAsync(payment.BookingId, null));
                return ApiResponse<bool>.Success(true, "Payment confirmed.");
            }

            if (!model.Pending)
            {
                payment.Status = PaymentStatus.Failed;
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                await _cache.RemoveAsync(GetCheckoutUrlCacheKey(payment.Id), cancellationToken);
                LogPaymentAction("Failed", payment);
            }

            return ApiResponse<bool>.Success(true, "Webhook processed.");
        }

        public async Task SendTicketEmailAsync(Guid bookingId, string? overrideEmail = null)
        {
            var booking = await _unitOfWork.GetGenericRepo<Booking>()
                .GetByIdAsync(new BookingWithDetailsSpecification(bookingId), withTracking: false);

            if (booking is null || booking.Tickets.Count == 0)
                return;

            var user = await _userManager.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == booking.UserId);

            var targetEmail = !string.IsNullOrWhiteSpace(overrideEmail)
                ? overrideEmail
                : _environment.IsDevelopment() && !string.IsNullOrWhiteSpace(_config["Admin:Email"])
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

            var fullName = $"{user?.FirstName} {user?.LastName}".Trim();
            var mail = new TicketsMail(
                string.IsNullOrWhiteSpace(fullName) ? "Guest" : fullName,
                showtime.Movie?.Title ?? "Movie",
                showtime.Hall?.Name ?? "Hall",
                showtime.StartTime.ToString("ddd, dd MMM yyyy - hh:mm tt"),
                seats,
                booking.Id.ToString());

            await _emailService.SendTicketsAsync(targetEmail, "Cinema - Your E-Ticket", mail);
        }

        private bool VerifyHmac(PaymobTransaction? model, string receivedHmac)
        {
            if (model is null || model.Order is null || model.SourceData is null) return false;
            string hmacSecret = _paymobOptions.Value.HmacSecret;
            string concatenatedValues = string.Concat(
                model.AmountCents.ToString(CultureInfo.InvariantCulture),
                model.CreatedAt,
                model.Currency,
                Bool(model.ErrorOccured),
                Bool(model.HasParentTransaction),
                model.Id.ToString(CultureInfo.InvariantCulture),
                model.IntegrationId.ToString(CultureInfo.InvariantCulture),
                Bool(model.Is3DSecure),
                Bool(model.IsAuth),
                Bool(model.IsCapture),
                Bool(model.IsRefunded),
                Bool(model.IsStandalonePayment),
                Bool(model.IsVoided),
                model.Order.Id.ToString(CultureInfo.InvariantCulture),
                model.Owner.ToString(CultureInfo.InvariantCulture),
                Bool(model.Pending),
                model.SourceData.Pan,
                model.SourceData.SubType,
                model.SourceData.Type,
                Bool(model.Success)
            );
            using var hmac = new HMACSHA512(Encoding.UTF8.GetBytes(hmacSecret));
            byte[] hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(concatenatedValues));
            try
            {
                byte[] receivedBytes = Convert.FromHexString(receivedHmac);
                return CryptographicOperations.FixedTimeEquals(hash, receivedBytes);
            }
            catch (FormatException)
            {
                return false;
            }
        }

        private static string Bool(bool value) => value ? "true" : "false";

        private static void ValidatePayableBooking(Booking booking)
        {
            if (booking.Status != BookingStatus.Pending)
                throw new BadRequestException("Only pending bookings can be paid.");

            if (booking.ExpiresAt <= DateTime.UtcNow)
                throw new BadRequestException("Booking has expired.");

            if (booking.Tickets.Count == 0)
                throw new BadRequestException("Booking has no tickets.");

            if (booking.Payments.Any(p => p.Status == PaymentStatus.Success))
                throw new ConflictException("Booking is already paid.");
        }

        private static PaymentResponse MapToResponse(Payment payment, string? checkoutUrl)
            => new(
                payment.Id,
                payment.BookingId,
                payment.Amount,
                payment.Method,
                payment.Provider,
                payment.Status,
                payment.TransactionRef,
                checkoutUrl,
                payment.CreatedAt,
                payment.PaidAt);
    }
}