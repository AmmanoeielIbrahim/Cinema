using Cinema.Shared.Enums;

namespace Cinema.Shared.Dtos.Payment
{
    public sealed record CreatePaymobPaymentRequest(Guid BookingId, PaymentMethod Method);
}