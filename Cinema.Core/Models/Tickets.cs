namespace Cinema.Core.Models
{
    public class Tickets
    {
        public Guid Id { get; set; }
        public Guid BookingId { get; set; }
        public Guid SeatId { get; set; }
        public Guid ShowTimeId { get; set; }
        public decimal Price { get; set; }
    }
}