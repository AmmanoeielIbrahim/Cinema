namespace Cinema.Core.Abstractions
{
    public interface IReviewRepo
    {
        Task<bool> HaveAtLeastBooking(Guid userId, Guid movieId, CancellationToken cancellationToken = default);
    }
}