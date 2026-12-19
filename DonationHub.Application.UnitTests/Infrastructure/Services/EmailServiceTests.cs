using DonationHub.Application.Interfaces.Services.Model;
using DonationHub.Infrastructure.Implementation.Services;
using DonationHub.Infrastructure.Options;
using Xunit.Sdk;

namespace DonationHub.Application.UnitTests.Infrastructure.Services
{
    public class EmailServiceTests
    {
        [Fact]
        public async Task SendEmailAsync_ShouldSendEmailSuccessfully()
        {
            var options = Microsoft.Extensions.Options.Options.Create(new EmailOptions
            {
                Host = "localhost",
                Port = 1025,
                SenderEmail = "noreply@donationhub.com",
                SenderName = "DonationHub"
            });

            var emailService = new EmailService(options);
            
            await emailService.SendEmailAsync(
                to: "test@example.com",
                subject: "DonationHub Test Email",
                body: "<h1>Hello from DonationHub!</h1>");
        }

        [Fact]
        public async Task SendEmailAsync_ShouldSendEmailWithPdfAttachment()
        {
            var options = Microsoft.Extensions.Options.Options.Create(new EmailOptions
            {
                Host = "localhost",
                Port = 1025,
                SenderEmail = "noreply@donationhub.com",
                SenderName = "DonationHub"
            });

            var emailService = new EmailService(options);

            var pdfPath = Path.Combine(AppContext.BaseDirectory, "TestFiles", "TestReceipt.pdf");

            await using var pdfStream = File.OpenRead(pdfPath);

            var attachment = new EmailAttachment(
                FileName: "DonationReceipt.pdf",
                Content: pdfStream,
                ContentType: "application/pdf");

            await emailService.SendEmailAsync(
                to: "test@example.com",
                subject: "DonationHub Receipt",
                body: "<h1>Thank you for your donation!</h1>",
                attachments: new[] { attachment });
        }
    }
}
