using Cinema.Core.Abstractions.Specifications;

namespace Cinema.Services.Specifications
{
    internal class ShowtimeWithHallAndMovieSpecification : BaseSpecification<Showtime>
    {
        public ShowtimeWithHallAndMovieSpecification(Guid showtime)
            : base(e => e.Id == showtime)
        {
            AddIncluding(e => e.Hall);
            AddIncluding(e => e.Movie);
        }
    }
}