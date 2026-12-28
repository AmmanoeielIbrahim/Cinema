namespace Cinema.Shared.Dtos.Review
{
    public sealed record ReviewResponse(Guid Id, int Rating, string? Comment, DateTime CreatedAt);
}