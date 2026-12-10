namespace Cinema.Core.Abstractions
{
    public interface IShowtimeRepo
    {
        Task<bool> ValidShowTime(Guid? id, Guid HallId, DateTime startTime, DateTime endTime);
    }
}