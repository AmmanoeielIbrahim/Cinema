using Cinema.Shared.Enums;

namespace Cinema.Core.Models
{
    public class Payment
    {
        public Guid Id { get; set; }
        public Guid BookingId { get; set; }
        public decimal Amount { get; set; }
        public PaymentMethod Method { get; set; }
        public PaymentProvider Provider { get; set; }
        public PaymentStatus Status { get; set; }
        public string? TransactionRef { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? PaidAt { get; set; }
    }
}