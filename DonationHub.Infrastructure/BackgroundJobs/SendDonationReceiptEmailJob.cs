using DonationHub.Application.Common.Interfaces;
using DonationHub.Application.Features.Donations.Queries.GetDonationReceiptEmailData;
using DonationHub.Application.Interfaces.Services;
using DonationHub.Application.Interfaces.Services.Model;
using DonationHub.Domain.Common.Results;
using DonationHub.Infrastructure.Implementaion.Services.EmailTemplates;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Infrastructure.BackgroundJobs
{
    public class SendDonationReceiptEmailJob
    {
        private readonly ISender _sender;
        private readonly IFileStorage _fileStorage;
        private readonly IEmailService _emailService;
        private readonly IEmailTemplateService _emailTemplateService;

        public SendDonationReceiptEmailJob(ISender sender, IFileStorage fileStorage, IEmailService emailService, IEmailTemplateService emailTemplateService)
        {
            _sender = sender;
            _fileStorage = fileStorage;
            _emailService = emailService;
            _emailTemplateService = emailTemplateService;
        }

        public async Task ExecuteAsync(Guid donationId)
        {
            var result = await _sender.Send(new GetDonationReceiptEmailDataQuery(donationId));

            if (result.IsFailure)
                throw new InvalidOperationException($"Failed to retrieve receipt email data for donation {donationId}.");

            var data = result.Value;

            if (string.IsNullOrWhiteSpace(data.DonorEmail))
                throw new InvalidOperationException($"Donor email is missing for donation {donationId}.");

            var fileResult = await _fileStorage.OpenReadAsync(data.ReceiptFileName);

            if (fileResult.IsFailure)
                throw new InvalidOperationException($"Failed to open receipt PDF for donation {donationId}.");

            await using var pdfStream = fileResult.Value;

            var template = _emailTemplateService.BuildDonationReceipt(
                data.DonorName,
                data.CampaignTitle,
                data.ReceiptNumber,
                data.Amount,
                data.Currency,
                data.DonationDate,
                data.PreferredLanguage);


            var attachment = new EmailAttachment(
                "DonationReceipt.pdf",
                pdfStream,
                "application/pdf");

            await _emailService.SendEmailAsync(
                data.DonorEmail,
                template.Subject,
                template.HtmlBody,
                new[] { attachment });
        }
    }
}
