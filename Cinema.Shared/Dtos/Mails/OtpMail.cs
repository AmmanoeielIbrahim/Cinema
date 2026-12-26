namespace Cinema.Shared.Dtos.Mails
{
    public record OtpMail(string FullName, string OTP, int ExpirationMinutes);
}