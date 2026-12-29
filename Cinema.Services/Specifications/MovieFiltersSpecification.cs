using Cinema.Core.Abstractions.Specifications;
using Cinema.Shared.Dtos.Movie;

namespace Cinema.Services.Specifications
{
    internal class MovieFiltersSpecification : BaseSpecification<Movie>
    {
        public MovieFiltersSpecification(MovieFiltersRequest request) : base(e => e.IsActive
        && e.AvgRating >= request.AvgRating && e.DurationMinutes >= request.Min && e.DurationMinutes <= request.Max
        && (request.Genres == 0 || (e.Genres & request.Genres) != 0)
        && (string.IsNullOrWhiteSpace(request.Name) || e.Title.ToLower().Contains(request.Name.ToLower())))
        {
        }

        public MovieFiltersSpecification(Guid movieId) : base(e => e.Id == movieId && e.IsActive)
        {
        }

        public MovieFiltersSpecification(MovieFiltersRequest request, int pageIndex) :
            this(request)
        {
            AddOrderDesc(e => e.AvgRating);
            AddThenByAsc(e => e.Id);
            ApplyPagenation(pageIndex);
        }
    }
}