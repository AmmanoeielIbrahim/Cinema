using Cinema.Shared.Enums;

namespace Cinema.Shared.Dtos.Payment
{
    public record CreatePaymobPaymentRequest(Guid BookingId, PaymentMethod Method);
}