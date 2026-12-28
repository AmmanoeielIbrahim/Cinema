namespace Cinema.Shared.Dtos.User
{
    public sealed record UpdateProfileRequest(string FirstName, string LastName, DateOnly BirthDate);
}