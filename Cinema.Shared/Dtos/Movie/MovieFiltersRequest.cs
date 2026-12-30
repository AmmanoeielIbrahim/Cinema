using Cinema.Shared.Enums;

namespace Cinema.Shared.Dtos.Movie
{
    public sealed record MovieFiltersRequest
    {
        public string? Name { get; set; }
        public int Min { get; set; } = 60;
        public int Max { get; set; } = 300;
        public Genre Genres { get; set; }
        public double AvgRating { get; set; } = 0;
        public int PageIndex { get; set; } = 1;
    }
}