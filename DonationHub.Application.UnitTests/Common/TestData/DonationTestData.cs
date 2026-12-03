using DonationHub.Application.Features.Donations.Commands.CreateDonation;
using DonationHub.Application.Options;
using DonationHub.Domain.Entities;
using DonationHub.Domain.ValueObjects;
using Microsoft.Extensions.Time.Testing;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.UnitTests.Common.TestData
{
    public class DonationTestData
    {
        public FakeTimeProvider TimeProvider { get; }

        public DateTime Now => TimeProvider.GetUtcNow().UtcDateTime;

        public DateTime FutureDate => Now.AddDays(30);

        public Guid DonorId { get; } = Guid.NewGuid();

        public Guid CreatorId { get; } = Guid.NewGuid();

        public Money Amount { get; } = Money.Create(500m, "EGP").Value;

        public DonationOptions Options { get; } = new();

        public CampaignTestData CampaignData { get; }

        public DonationTestData()
        {
            var initialTime = new DateTimeOffset(2026, 11, 5, 10, 0, 0, TimeSpan.Zero);

            TimeProvider = new FakeTimeProvider(initialTime);

            CampaignData = new CampaignTestData();
        }

        public Campaign CreateCampaign()
        {
            return CampaignData.CreateCampaign();
        }

        public Donation CreateDonation(Guid campaignId)
        {
            return Donation.Create(campaignId, DonorId, Amount, Now, DonorId).Value;
        }

        public CreateDonationCommand CreateDonationCommand(Guid? campaignId = null, decimal amount = 500m)
        {
            return new CreateDonationCommand(campaignId ?? CampaignData.CreateCampaign().Id, amount);
        }
    }
}
