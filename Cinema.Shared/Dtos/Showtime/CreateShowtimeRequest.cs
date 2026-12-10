namespace Cinema.Shared.Dtos.Showtime
{
    public record CreateShowtimeRequest
    {
        public DateTime StartTime { get; set; }
        public decimal Price { get; set; }
        public Guid MovieId { get; set; }
        public Guid HallId { get; set; }
    }
}