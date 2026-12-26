using Cinema.Shared.Enums;

namespace Cinema.Shared.Dtos.Payment
{
    public record CashierWalkInRequest(
        Guid ShowtimeId,
        ICollection<Guid> SeatIds,
        PaymentMethod Method,
        string? TransactionRef = null,
        string? CustomerEmail = null);
}