namespace Cinema.Shared.Dtos.Review
{
    public record ReviewResponse(Guid Id, int Rating, string? Comment, DateTime CreatedAt);
}