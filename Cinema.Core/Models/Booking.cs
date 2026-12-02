using Cinema.Shared.Enums;

namespace Cinema.Core.Models
{
    public class Booking
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime ExpiresAt { get; set; }
        public BookingStatus Status { get; set; }
    }
}