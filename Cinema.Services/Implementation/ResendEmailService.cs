using Cinema.ServicesAbstraction.Abstractions.Email;
using Cinema.Shared.Dtos.Mails;
using Cinema.Shared.Setting;
using Microsoft.Extensions.Options;
using Resend;

namespace Cinema.Services.Implementation
{
    public sealed class ResendEmailService(IResend resend, IOptions<ResendMailing> _options,
        IEmailTemplateService _templateService) : IEmailService
    {
        private async Task SendEmailAsync(string to, string subject, string body, CancellationToken cancellationToken = default)
        {
            var message = new EmailMessage
            {
                From = _options.Value.From,
                Subject = subject,
                HtmlBody = body
            };
            message.To.Add(to);
            await resend.EmailSendAsync(message, cancellationToken);
        }

        public async Task SendOtpAsync(string to, string subject, OtpMail model, CancellationToken cancellationToken = default)
        {
            var body = await _templateService.RenderAsync("OtpEmail", model, cancellationToken);
            await SendEmailAsync(to, subject, body, cancellationToken);
        }

        public async Task SendResetPasswordAsync(string to, string subject, OtpMail model, CancellationToken cancellationToken = default)
        {
            var body = await _templateService.RenderAsync("ResetPassword", model, cancellationToken);
            await SendEmailAsync(to, subject, body, cancellationToken);
        }

        public async Task SendTicketsAsync(string to, string subject, TicketsMail model, CancellationToken cancellationToken = default)
        {
            var body = await _templateService.RenderAsync("Tickets", model, cancellationToken);
            await SendEmailAsync(to, subject, body, cancellationToken);
        }
    }
}