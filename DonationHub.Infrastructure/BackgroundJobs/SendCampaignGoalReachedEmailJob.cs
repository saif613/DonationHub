using DonationHub.Application.Features.Campaigns.Queries.GetCampaignGoalReachedEmailData;
using DonationHub.Application.Interfaces.Services;
using DonationHub.Infrastructure.Implementaion.Services.EmailTemplates;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Infrastructure.BackgroundJobs
{
    public class SendCampaignGoalReachedEmailJob
    {
        private readonly ISender _sender;
        private readonly IEmailService _emailService;
        private readonly IEmailTemplateService _emailTemplateService;
        private readonly ILogger<SendCampaignGoalReachedEmailJob> _logger;

        public SendCampaignGoalReachedEmailJob(ISender sender, IEmailService emailService, IEmailTemplateService emailTemplateService,         ILogger<SendCampaignGoalReachedEmailJob> logger)
        {
            _sender = sender;
            _emailService = emailService;
            _emailTemplateService = emailTemplateService;
            _logger = logger;
        }

        public async Task ExecuteAsync(Guid campaignId)
        {
            var result = await _sender.Send(new GetCampaignGoalReachedEmailDataQuery(campaignId));

            if (result.IsFailure)
                throw new InvalidOperationException($"Failed to get campaign email data. CampaignId: {campaignId}");

            var data = result.Value;

            if (string.IsNullOrWhiteSpace(data.OwnerEmail))
                throw new InvalidOperationException($"Campaign owner email is missing. CampaignId: {campaignId}");

            var template = _emailTemplateService.BuildCampaignGoalReached(
                data.OwnerName,
                data.CampaignTitle,
                data.GoalAmount,
                data.Currency,
                data.PreferredLanguage);

            await _emailService.SendEmailAsync(
                data.OwnerEmail,
                template.Subject,
                template.HtmlBody);

            _logger.LogInformation("Campaign goal reached email sent successfully. CampaignId: {CampaignId}", campaignId);
        }
    }
}
