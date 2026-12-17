using DonationHub.Application.Features.Donations.Commands.GenerateDonationReceipt;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Infrastructure.BackgroundJobs
{
    public class GenerateDonationReceiptJob
    {
        private readonly ISender _sender;

        public GenerateDonationReceiptJob(ISender sender)
        {
            _sender = sender;
        }

        public async Task ExecuteAsync(Guid donationId)
        {
            var result = await _sender.Send(new GenerateDonationReceiptCommand(donationId));

            if (result.IsFailure)            
                throw new InvalidOperationException($"Failed to generate receipt for donation {donationId}.");
            
        }
    }
}
