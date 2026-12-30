using Cinema.Shared.Enums;

namespace Cinema.Shared.Dtos.Dashboard
{
    public sealed record PaymentMethodBreakdownResponse(
        PaymentMethod Method,
        int PaymentsCount,
        decimal TotalAmount);
}