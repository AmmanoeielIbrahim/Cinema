using Cinema.Shared.Enums;

namespace Cinema.Core.Models
{
    public class Movie
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int DurationMinutes { get; set; }
        public Genre Genres { get; set; }
        public double AvgRating { get; set; }
        public string? PosterUrl { get; set; }
        public string? PromoUrl { get; set; }
    }
}