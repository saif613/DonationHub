using DonationHub.Application.Interfaces.Services;
using Hangfire;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Infrastructure.BackgroundJobs
{
    public class HangfireReceiptJobScheduler : IReceiptJobScheduler
    {
        private readonly IBackgroundJobClient _backgroundJobClient;

        public HangfireReceiptJobScheduler(IBackgroundJobClient backgroundJobClient)
        {
            _backgroundJobClient = backgroundJobClient;
        }
        public string EnqueueReceiptGeneration(Guid donationId) => _backgroundJobClient.Enqueue<GenerateDonationReceiptJob>(job => job.ExecuteAsync(donationId));
    }
}
