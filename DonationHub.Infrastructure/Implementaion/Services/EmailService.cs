using DonationHub.Application.Interfaces.Services;
using DonationHub.Application.Interfaces.Services.Model;
using DonationHub.Infrastructure.Options;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using MailKit;

namespace DonationHub.Infrastructure.Implementation.Services
{
    public class EmailService : IEmailService
    {
        private readonly EmailOptions _emailOptions;

        public EmailService(IOptions<EmailOptions> emailOptions)
        {
            _emailOptions = emailOptions.Value;
        }
        public async Task SendEmailAsync(string to, string subject, string body, IEnumerable<EmailAttachment>? attachments = null, CancellationToken ct = default)
        {
            var message = new MimeMessage();

            message.From.Add(new MailboxAddress(_emailOptions.SenderName, _emailOptions.SenderEmail));

            message.To.Add(MailboxAddress.Parse(to));

            message.Subject = subject;

            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = body
            };

            if(attachments is not null)
            {
                foreach(var attachment in attachments)
                {
                    bodyBuilder.Attachments.Add(attachment.FileName, attachment.Content, ContentType.Parse(attachment.ContentType));
                }
            }

            message.Body = bodyBuilder.ToMessageBody();

            using var client = new SmtpClient();

            try
            {
                await client.ConnectAsync(_emailOptions.Host, _emailOptions.Port, SecureSocketOptions.None, ct);

                if (!string.IsNullOrWhiteSpace(_emailOptions.Username))
                {
                    await client.AuthenticateAsync(
                        _emailOptions.Username,
                        _emailOptions.Password!,
                        ct);
                }

                await client.SendAsync(message, ct);
            }

            finally
            {
                if(client.IsConnected)
                    await client.DisconnectAsync(true, CancellationToken.None);
            }            
        }
    }
}
