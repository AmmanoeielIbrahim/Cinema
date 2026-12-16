namespace Cinema.Shared.Dtos.Review
{
    public record CreateReviewRequest(int Rating, string? Comment, Guid MovieId);
}