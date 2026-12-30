namespace Cinema.Shared.Dtos.User
{
    public sealed record ResetPasswordRequest(string OTP, string Email, string NewPassword);
}