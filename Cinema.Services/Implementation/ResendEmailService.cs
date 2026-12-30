using Cinema.ServicesAbstraction.Abstractions.Email;
using Cinema.Shared.Dtos.Mails;
using QRCoder;
using Resend;

namespace Cinema.Services.Implementation
{
    public sealed class ResendEmailService(IResend resend, IOptions<ResendMailing> _options,
        IEmailTemplateService _templateService, ILogger<ResendEmailService> _logger) : IEmailService
    {
        private async Task SendEmailAsync(string to, string subject, string body,
            List<EmailAttachment>? attachments = null, CancellationToken cancellationToken = default)
        {
            var message = new EmailMessage
            {
                From = _options.Value.From,
                Subject = subject,
                HtmlBody = body,
                Attachments = attachments
            };
            message.To.Add(to);

            try
            {
                var response = await resend.EmailSendAsync(message, cancellationToken);
                _logger.LogInformation(
                    "Email Sent | To: {To} | Subject: {Subject} | EmailId: {EmailId} | At: {Timestamp}",
                    to, subject, response.Content, DateTime.UtcNow);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Email Failed | To: {To} | Subject: {Subject} | At: {Timestamp}",
                    to, subject, DateTime.UtcNow);
                throw;
            }
        }

        private static byte[] GenerateQrCodePng(string content)
        {
            using var generator = new QRCodeGenerator();
            using var data = generator.CreateQrCode(content, QRCodeGenerator.ECCLevel.Q);
            using var qrCode = new PngByteQRCode(data);
            return qrCode.GetGraphic(8);
        }

        public async Task SendOtpAsync(string to, string subject, OtpMail model, CancellationToken cancellationToken = default)
        {
            var body = await _templateService.RenderAsync("OtpEmail", model, cancellationToken);
            await SendEmailAsync(to, subject, body, cancellationToken: cancellationToken);
        }

        public async Task SendResetPasswordAsync(string to, string subject, OtpMail model, CancellationToken cancellationToken = default)
        {
            var body = await _templateService.RenderAsync("ResetPassword", model, cancellationToken);
            await SendEmailAsync(to, subject, body, cancellationToken: cancellationToken);
        }

        public async Task SendTicketsAsync(string to, string subject, TicketsMail model, CancellationToken cancellationToken = default)
        {
            var body = await _templateService.RenderAsync("Tickets", model, cancellationToken);
            var qrBytes = GenerateQrCodePng(model.BookingReference);
            var attachments = new List<EmailAttachment>
            {
                new()
                {
                    Filename = "ticket-qr.png",
                    ContentType = "image/png",
                    ContentId = "ticket-qr",
                    Content = qrBytes
                }
            };
            await SendEmailAsync(to, subject, body, attachments, cancellationToken);
        }

        public async Task SendRefundVoucherAsync(string to, string subject, RefundMail model, CancellationToken cancellationToken = default)
        {
            var body = await _templateService.RenderAsync("RefundVoucher", model, cancellationToken);
            var qrBytes = GenerateQrCodePng(model.RefundCode);
            var attachments = new List<EmailAttachment>
            {
                new()
                {
                    Filename = "refund-qr.png",
                    ContentType = "image/png",
                    ContentId = "refund-qr",
                    Content = qrBytes
                }
            };
            await SendEmailAsync(to, subject, body, attachments, cancellationToken);
        }
    }
}