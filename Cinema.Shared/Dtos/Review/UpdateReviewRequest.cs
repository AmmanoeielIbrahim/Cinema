namespace Cinema.Shared.Dtos.Review
{
    public sealed record UpdateReviewRequest(int Rating, string? Comment, Guid reviewId);
}