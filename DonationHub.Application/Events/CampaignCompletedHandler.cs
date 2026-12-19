using DonationHub.Application.Interfaces.Services;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Events
{
    public sealed class CampaignCompletedHandler : INotificationHandler<CampaignCompletedNotification>
    {
        private readonly ICampaignGoalReachedEmailJobScheduler _scheduler;
        private readonly ILogger<CampaignCompletedHandler> _logger;

        public CampaignCompletedHandler(ICampaignGoalReachedEmailJobScheduler scheduler, ILogger<CampaignCompletedHandler> logger)
        {
            _scheduler = scheduler;
            _logger = logger;
        }
        public Task Handle(CampaignCompletedNotification notification, CancellationToken ct)
        {
            var jobId = _scheduler.EnqueueCampaignGoalReachedEmail(notification.CampaignId);

            _logger.LogInformation("Campaign goal reached email job {JobId} scheduled for Campaign {CampaignId}", jobId, notification.CampaignId);

            return Task.CompletedTask;
        }
    }
}
