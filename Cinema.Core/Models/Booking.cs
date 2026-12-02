namespace Cinema.Core.Models
{
    public class Booking
    {
        public Guid Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime ExpiresAt { get; set; }
        public BookingStatus Status { get; set; }

        #region Relations

        public Guid UserId { get; set; }
        public User User { get; set; } = default!;

        public ICollection<Payment> Payments { get; set; } = [];
        public ICollection<Ticket> Tickets { get; set; } = [];

        #endregion Relations
    }
}