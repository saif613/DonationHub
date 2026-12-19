using DonationHub.Application.Interfaces.Services;
using Hangfire;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Infrastructure.BackgroundJobs
{
    public class HangfireCampaignGoalReachedEmailJobScheduler: ICampaignGoalReachedEmailJobScheduler
    {
        private readonly IBackgroundJobClient _backgroundJobClient;

        public HangfireCampaignGoalReachedEmailJobScheduler(IBackgroundJobClient backgroundJobClient)
        {
            _backgroundJobClient = backgroundJobClient;
        }

        public string EnqueueCampaignGoalReachedEmail(Guid campaignId) => _backgroundJobClient.Enqueue<SendCampaignGoalReachedEmailJob>(job => job.ExecuteAsync(campaignId));
    }
}
