using Cinema.Shared.Dtos.Movie;

namespace Cinema.Services.Mappers
{
    [Mapper]
    public partial class MovieMappers
    {
        public partial Movie ToEntity(CreateMovieRequest request);

        public partial MovieResponse ToDto(Movie model);

        public partial IEnumerable<MovieResponse> ToDtos(IEnumerable<Movie> models);
    }
}
