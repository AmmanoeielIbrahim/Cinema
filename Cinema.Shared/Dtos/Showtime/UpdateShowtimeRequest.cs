namespace Cinema.Shared.Dtos.Showtime
{
    public class UpdateShowtimeRequest
    {
        public DateTime StartTime { get; set; }
        public decimal Price { get; set; }
        public Guid HallId { get; set; }
    }
}