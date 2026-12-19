using DonationHub.Application.Features.Donations.Commands.GenerateDonationReceipt;
using DonationHub.Application.Interfaces.Services;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Infrastructure.BackgroundJobs
{
    public class GenerateDonationReceiptJob
    {
        private readonly ISender _sender;
        private readonly IReceiptEmailJobScheduler _emailJobScheduler;

        public GenerateDonationReceiptJob(ISender sender, IReceiptEmailJobScheduler emailJobScheduler)
        {
            _sender = sender;
            _emailJobScheduler = emailJobScheduler;
        }

        public async Task ExecuteAsync(Guid donationId)
        {
            var result = await _sender.Send(new GenerateDonationReceiptCommand(donationId));

            if (result.IsFailure)            
                throw new InvalidOperationException($"Failed to generate receipt for donation {donationId}.");

            _emailJobScheduler.EnqueueReceiptEmail(donationId);
            
        }
    }
}
