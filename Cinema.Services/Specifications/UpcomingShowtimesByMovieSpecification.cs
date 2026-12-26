using Cinema.Core.Abstractions.Specifications;

namespace Cinema.Services.Specifications
{
    internal class UpcomingShowtimesByMovieSpecification : BaseSpecification<Showtime>
    {
        public UpcomingShowtimesByMovieSpecification(Guid movieId, DateTime now)
            : base(e => e.MovieId == movieId && e.StartTime >= now)
        {
        }
    }
}
