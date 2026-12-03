namespace Cinema.Shared.Dtos.User
{
    public record ResetPasswordRequest(string OTP, string Email, string NewPassword);
}