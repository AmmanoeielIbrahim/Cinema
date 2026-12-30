namespace Cinema.Shared.Dtos.User
{
    public sealed record VerfiedAccountRequest(string OTP, string Email);
}