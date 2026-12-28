using Cinema.Shared.Dtos.Mails;

namespace Cinema.ServicesAbstraction.Abstractions.Email
{
    public interface IEmailService
    {
        Task SendOtpAsync(string to, string subject, OtpMail model, CancellationToken cancellationToken = default);

        Task SendResetPasswordAsync(string to, string subject, OtpMail model, CancellationToken cancellationToken = default);

        Task SendTicketsAsync(string to, string subject, TicketsMail model, CancellationToken cancellationToken = default);

        Task SendRefundVoucherAsync(string to, string subject, RefundMail model, CancellationToken cancellationToken = default);
    }
}