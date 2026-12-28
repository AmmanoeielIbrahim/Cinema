namespace Cinema.Shared.Dtos.Mails
{
    public sealed record OtpMail(string FullName, string OTP, int ExpirationMinutes);
}