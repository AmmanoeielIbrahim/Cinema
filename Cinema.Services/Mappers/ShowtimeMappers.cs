using Cinema.Shared.Dtos.Showtime;
using Riok.Mapperly.Abstractions;

namespace Cinema.Services.Mappers
{
    [Mapper]
    public partial class ShowtimeMappers
    {
        [MapProperty(nameof(showtime.Movie.DurationMinutes), nameof(ShowtimeResponse.Duration))]
        public partial ShowtimeResponse ToDto(Showtime showtime);

        public partial Showtime ToEntity(CreateShowtimeRequest request);

        public partial IEnumerable<ShowtimeResponse> ToDtos(IEnumerable<Showtime> showtimes);
    }
}