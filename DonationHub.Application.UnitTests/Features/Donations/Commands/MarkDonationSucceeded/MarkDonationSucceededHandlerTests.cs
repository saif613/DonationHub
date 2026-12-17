using DonationHub.Application.Features.Donations.Commands.MarkDonationSucceeded;
using DonationHub.Application.Interfaces.Repositories;
using DonationHub.Application.Interfaces.Services;
using DonationHub.Application.Interfaces.Services.Caching;
using DonationHub.Application.Interfaces.UnitOfWork;
using DonationHub.Application.UnitTests.Common.TestData;
using DonationHub.Domain.Common;
using DonationHub.Domain.Entities;
using DonationHub.Domain.Enums;
using DonationHub.Domain.ValueObjects;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Time.Testing;
using Moq;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.UnitTests.Features.Donations.Commands.MarkDonationSucceeded
{
    public class MarkDonationSucceededHandlerTests
    {
        private readonly FakeTimeProvider _timeProvider =
        new(new DateTimeOffset(2026, 11, 5, 10, 0, 0, TimeSpan.Zero));

        private readonly CampaignTestData _campaignData = new();

        private readonly Mock<IDonationRepository> _donationRepository = new();
        private readonly Mock<IUnitOfWork> _unitOfWork = new();
        private readonly Mock<IReceiptNumberGenerator> _receiptNumberGenerator = new();
        private readonly Mock<ICurrentUserService> _currentUser = new();
        private readonly Mock<ILogger<MarkDonationSucceededHandler>> _logger = new();
        private readonly Mock<ICacheInvalidationService> _cacheInvalidationService = new();
        private readonly Mock<IReceiptJobScheduler> _receiptJobScheduler = new();

        private MarkDonationSucceededHandler CreateHandler()
        {
            return new MarkDonationSucceededHandler(
                _donationRepository.Object,
                _unitOfWork.Object,
                _timeProvider,
                _receiptNumberGenerator.Object,
                _currentUser.Object,
                _logger.Object,
                _cacheInvalidationService.Object,
                _receiptJobScheduler.Object);
        }

        private void SetupCurrentUser(Guid userId)
        {
            _currentUser
                .SetupGet(x => x.UserId)
                .Returns(userId);
        }

        private void SetupSuccessfulTransaction()
        {
            _unitOfWork
                .Setup(x => x.ExcuteInTRansactionAsync(
                    It.IsAny<Func<Task<DonationHub.Domain.Common.Results.Result>>>(),
                    It.IsAny<CancellationToken>()))
                .Returns((
                    Func<Task<DonationHub.Domain.Common.Results.Result>> action,
                    CancellationToken _) => action());

            _unitOfWork
                .Setup(x => x.SaveChangesAsync(
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);
        }

        [Fact]
        public async Task Handle_WithValidData_ShouldMarkDonationAsSucceeded()
        {
            
            var userId = Guid.NewGuid();

            SetupCurrentUser(userId);

            var campaign = _campaignData.CreateCampaign();

            typeof(BaseEntity)
                .GetProperty(nameof(BaseEntity.Id))!
                .SetValue(campaign, Guid.NewGuid());

            var amount = Money.Create(500m, "EGP").Value;

            var donation = Donation.Create(
                campaign.Id,
                userId,
                amount,
                _timeProvider.GetUtcNow().UtcDateTime,
                userId).Value;

            typeof(BaseEntity)
                .GetProperty(nameof(BaseEntity.Id))!
                .SetValue(donation, Guid.NewGuid());

            typeof(Donation)
                .GetProperty(nameof(Donation.Campaign))!
                .SetValue(donation, campaign);

            const string receiptNumber = "DN-2026-000001";

            _donationRepository
                .Setup(x => x.GetByIdWithCampaignAsync(
                    donation.Id,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(donation);

            _receiptNumberGenerator
                .Setup(x => x.GenerateAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(receiptNumber);

            SetupSuccessfulTransaction();

            var command = new MarkDonationSucceededCommand(donation.Id);

            var handler = CreateHandler();

            
            var result = await handler.Handle(command, CancellationToken.None);

           
            result.IsSuccess.Should().BeTrue();

            donation.Status.Should().Be(DonationStatus.Succeeded);
            donation.CompletedAt.Should().Be(_timeProvider.GetUtcNow().UtcDateTime);
            donation.ReceiptNumber.Should().Be(receiptNumber);

            campaign.RaisedAmount.Should().Be(500m);

            _receiptNumberGenerator.Verify(
                x => x.GenerateAsync(It.IsAny<CancellationToken>()),
                Times.Once);

            _unitOfWork.Verify(
                x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
                Times.Once);

            _unitOfWork.Verify(
                x => x.ExcuteInTRansactionAsync(
                    It.IsAny<Func<Task<DonationHub.Domain.Common.Results.Result>>>(),
                    It.IsAny<CancellationToken>()),
                Times.Once);
        }
    }
}
