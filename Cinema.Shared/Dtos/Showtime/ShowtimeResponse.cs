using Cinema.Shared.Dtos.Hall;
using Cinema.Shared.Dtos.Movie;

namespace Cinema.Shared.Dtos.Showtime
{
    public class ShowtimeResponse
    {
        public Guid Id { get; set; }
        public DateTime StartTime { get; set; }
        public int Duration { get; set; }
        public decimal Price { get; set; }
        public MovieResponse Movie { get; set; } = default;
        public HallResponse Hall { get; set; } = default!;
    }
}