namespace Cinema.Shared.Dtos.Review
{
    public sealed record CreateReviewRequest(int Rating, string? Comment, Guid MovieId);
}