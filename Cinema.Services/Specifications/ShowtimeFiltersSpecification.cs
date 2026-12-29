using Cinema.Core.Abstractions.Specifications;
using Cinema.Shared.Dtos.Showtime;

namespace Cinema.Services.Specifications
{
    internal class ShowtimeFiltersSpecification : BaseSpecification<Showtime>
    {
        public ShowtimeFiltersSpecification(ShowtimeFilter filter)
            : base(e => e.StartTime >= (filter.StartTime ?? DateTime.UtcNow) && e.Price <= filter.MaximumPrice
            && (string.IsNullOrWhiteSpace(filter.MovieName) || e.Movie.Title.Contains(filter.MovieName))
            && (filter.HallType == null || e.Hall.Type == filter.HallType)
            && (filter.MovieTypes == null || (e.Movie.Genres & filter.MovieTypes) != 0))
        {
        }

        public ShowtimeFiltersSpecification(ShowtimeFilter filter, int pageIndex) : this(filter)
        {
            AddIncluding(e => e.Movie);
            AddIncluding(e => e.Hall);
            AddOrder(e => e.StartTime);
            AddThenByAsc(e => e.Id);
            ApplyPagenation(pageIndex);
        }
    }
}