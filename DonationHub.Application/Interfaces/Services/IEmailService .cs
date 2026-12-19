using DonationHub.Application.Interfaces.Services.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Interfaces.Services
{
    public interface IEmailService
    {
        Task SendEmailAsync(string to, string subject, string body, IEnumerable<EmailAttachment>? attachments = null, CancellationToken ct = default);
    }
}
