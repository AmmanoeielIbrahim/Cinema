namespace Cinema.Core.Abstractions
{
    public interface IReviewRepo
    {
        Task<bool> HaveAtLeastBooking(Guid userId);
    }
}