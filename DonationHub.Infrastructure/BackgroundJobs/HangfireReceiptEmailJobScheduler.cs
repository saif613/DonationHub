using DonationHub.Application.Interfaces.Services;
using Hangfire;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Infrastructure.BackgroundJobs
{
    public class HangfireReceiptEmailJobScheduler : IReceiptEmailJobScheduler
    {
        private readonly IBackgroundJobClient _backgroundJobClient;

        public HangfireReceiptEmailJobScheduler(IBackgroundJobClient backgroundJobClient)
        {
            _backgroundJobClient = backgroundJobClient;
        }
        public void EnqueueReceiptEmail(Guid donationId) => _backgroundJobClient.Enqueue<SendDonationReceiptEmailJob>(job => job.ExecuteAsync(donationId));
    }
}
