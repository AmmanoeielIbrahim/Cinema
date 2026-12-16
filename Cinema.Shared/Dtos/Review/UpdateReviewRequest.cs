namespace Cinema.Shared.Dtos.Review
{
    public record UpdateReviewRequest(int Rating, string? Comment, Guid reviewId);
}