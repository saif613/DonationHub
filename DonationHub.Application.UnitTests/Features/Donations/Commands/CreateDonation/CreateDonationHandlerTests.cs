using DonationHub.Application.Features.Donations.Commands.CreateDonation;
using DonationHub.Application.Interfaces.Repositories;
using DonationHub.Application.Interfaces.Services;
using DonationHub.Application.Interfaces.UnitOfWork;
using DonationHub.Application.UnitTests.Common.TestData;
using DonationHub.Domain.Common;
using DonationHub.Domain.Common.Results;
using DonationHub.Domain.Entities;
using DonationHub.Domain.Enums;
using FluentAssertions;
using Moq;

namespace DonationHub.Application.UnitTests.Features.Donations.Commands.CreateDonation
{
    public class CreateDonationHandlerTests
    {
        private readonly DonationTestData _testData = new();

        private readonly Mock<IDonationRepository> _donationRepository = new();
        private readonly Mock<ICampaignRepository> _campaignRepository = new();
        private readonly Mock<IUnitOfWork> _unitOfWork = new();
        private readonly Mock<ICurrentUserService> _currentUser = new();

        private CreateDonationHandler CreateHandler()
        {
            return new CreateDonationHandler(
                _donationRepository.Object,
                _campaignRepository.Object,
                _unitOfWork.Object,
                _currentUser.Object,
                _testData.TimeProvider,
                Microsoft.Extensions.Options.Options.Create(_testData.Options));
        }

        private void SetupCurrentUser()
        {
            _currentUser
                .SetupGet(x => x.UserId)
                .Returns(_testData.DonorId);
        }

        private void SetupCampaign(Campaign campaign)
        {
            _campaignRepository
                .Setup(x => x.GetByIdAsync(
                    campaign.Id,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(campaign);
        }

        private void SetupSuccessfulSave()
        {
            _donationRepository
                .Setup(x => x.AddAsync(
                    It.IsAny<Donation>(),
                    It.IsAny<CancellationToken>()))
                .Callback<Donation, CancellationToken>((donation, _) =>
                {
                    typeof(BaseEntity)
                    .GetProperty(nameof(BaseEntity.Id))!
                    .SetValue(donation, Guid.NewGuid());
                })
                .Returns(Task.CompletedTask);

            _unitOfWork
                .Setup(x => x.SaveChangesAsync(
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);
        }

        [Fact]
        public async Task Handle_WithValidData_ShouldCreateDonation()
        {
            
            SetupCurrentUser();

            var campaign = _testData.CreateCampaign();

            SetupCampaign(campaign);
            SetupSuccessfulSave();

            var command = _testData.CreateDonationCommand(
                campaign.Id,
                500m);

            var handler = CreateHandler();

           
            var result = await handler.Handle(command);

            
            result.IsSuccess.Should().BeTrue();
            result.Value.Should().NotBeEmpty();

            _donationRepository.Verify(
                x => x.AddAsync(
                    It.Is<Donation>(d =>
                        d.CampaignId == campaign.Id &&
                        d.DonorUserId == _testData.DonorId &&
                        d.Status == DonationStatus.Pending &&
                        d.Amount.Amount == 500m),
                    It.IsAny<CancellationToken>()),
                Times.Once);

            _unitOfWork.Verify(
                x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
                Times.Once);
        }


        [Fact]
        public async Task Handle_WithNonActiveCampaign_ShouldReturnNotActive()
        {
            
            SetupCurrentUser();

            var campaign = _testData.CreateCampaign();

            campaign.Expire(
                _testData.CampaignData.FutureDate,
                _testData.DonorId);

            SetupCampaign(campaign);

            var command = _testData.CreateDonationCommand(
                campaign.Id,
                500m);

            var handler = CreateHandler();

            
            var result = await handler.Handle(command);

            
            result.IsFailure.Should().BeTrue();
            result.Error.Should().Be(Errors.Campaign.NotActive);
        }

        [Fact]
        public async Task Handle_WithExpiredCampaign_ShouldReturnEndDateInPast()
        {
            
            SetupCurrentUser();

            var campaign = _testData.CreateCampaign();

          
            _testData.TimeProvider.Advance(
                TimeSpan.FromDays(30));

            SetupCampaign(campaign);

            var command = _testData.CreateDonationCommand(
                campaign.Id,
                500m);

            var handler = CreateHandler();

            var result = await handler.Handle(command);

            
            result.IsFailure.Should().BeTrue();
            result.Error.Should().Be(Errors.Campaign.EndDateInPast);
        }


        [Theory]
        [InlineData(0.99)]
        [InlineData(10000.01)]
        public async Task Handle_WithAmountOutOfRange_ShouldReturnFailure(
            decimal amount)
        {
            
            SetupCurrentUser();

            var campaign = _testData.CreateCampaign();

            SetupCampaign(campaign);

            var command = _testData.CreateDonationCommand(
                campaign.Id,
                amount);

            var handler = CreateHandler();

           
            var result = await handler.Handle(command);

            
            result.IsFailure.Should().BeTrue();
            result.Error.Should().Be(Errors.Donation.AmountOutOfRange);
        }

        [Theory]
        [InlineData(1.00)]
        [InlineData(10000.00)]
        public async Task Handle_WithBoundaryAmount_ShouldCreateDonation(
            decimal amount)
        {
            
            SetupCurrentUser();

            var campaign = _testData.CreateCampaign();

            SetupCampaign(campaign);
            SetupSuccessfulSave();

            var command = _testData.CreateDonationCommand(
                campaign.Id,
                amount);

            var handler = CreateHandler();

            
            var result = await handler.Handle(command);

            
            result.IsSuccess.Should().BeTrue();

            _donationRepository.Verify(
                x => x.AddAsync(
                    It.IsAny<Donation>(),
                    It.IsAny<CancellationToken>()),
                Times.Once);

            _unitOfWork.Verify(
                x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
                Times.Once);
        }

    }
}
