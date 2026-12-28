using Cinema.Shared.Enums;

namespace Cinema.Shared.Dtos.Payment
{
    public sealed record PaymentResponse(
        Guid Id,
        Guid BookingId,
        decimal Amount,
        PaymentMethod Method,
        PaymentProvider Provider,
        PaymentStatus Status,
        string? TransactionRef,
        string? CheckoutUrl,
        DateTime CreatedAt,
        DateTime? PaidAt);
}