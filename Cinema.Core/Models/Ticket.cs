namespace Cinema.Core.Models
{
    public class Ticket
    {
        public Guid Id { get; set; }
        public decimal Price { get; set; }
        public DateTime? UsedIt { get; set; }

        #region Relations

        public Guid BookingId { get; set; }
        public Booking Booking { get; set; } = default!;

        public Guid SeatId { get; set; }
        public Seat Seat { get; set; } = default!;

        public Guid ShowTimeId { get; set; }
        public Showtime Showtime { get; set; } = default!;

        #endregion Relations
    }
}