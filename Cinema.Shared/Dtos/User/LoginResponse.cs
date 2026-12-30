namespace Cinema.Shared.Dtos.User
{
    public sealed record LoginResponse(string Token, string RefreshToken);
}