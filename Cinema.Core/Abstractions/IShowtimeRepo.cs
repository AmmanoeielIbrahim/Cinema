using Cinema.Shared.Dtos.Seat;

namespace Cinema.Core.Abstractions
{
    public interface IShowtimeRepo
    {
        Task<bool> ValidShowTime(Guid? id, Guid HallId, DateTime startTime, DateTime endTime, CancellationToken cancellationToken = default);

        Task<ICollection<MapSeatsResponse>?> GetSeatMap(Guid showtimeId, CancellationToken cancellationToken = default);
    }
}