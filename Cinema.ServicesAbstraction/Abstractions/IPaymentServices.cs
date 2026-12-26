using Cinema.Shared.Dtos.Payment;

namespace Cinema.ServicesAbstraction.Abstractions
{
    public interface IPaymentServices
    {
        Task<ApiResponse<PaymentResponse>> CreatePaymobPaymentAsync(Guid userId, CreatePaymobPaymentRequest request, CancellationToken cancellationToken = default);

        Task<ApiResponse<PaymentResponse>> CreateCashierWalkInPaymentAsync(Guid cashierUserId, CashierWalkInRequest request, CancellationToken cancellationToken = default);

        Task<ApiResponse<PaymentResponse>> GetPaymentByIdAsync(Guid userId, Guid paymentId, CancellationToken cancellationToken = default);

        Task<ApiResponse<bool>> HandlePaymobWebhookAsync(string payloadJson, string receivedHmac, CancellationToken cancellationToken = default);

        Task SendTicketEmailAsync(Guid bookingId, string? overrideEmail = null);
    }
}