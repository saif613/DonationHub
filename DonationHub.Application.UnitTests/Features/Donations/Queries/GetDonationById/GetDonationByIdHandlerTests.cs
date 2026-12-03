using DonationHub.Application.Features.Donations.Queries.GetDonationById;
using DonationHub.Application.Interfaces.Repositories;
using DonationHub.Application.Interfaces.Services;
using DonationHub.Domain.Common;
using DonationHub.Domain.Common.Results;
using DonationHub.Domain.Entities;
using DonationHub.Domain.ValueObjects;
using FluentAssertions;
using Moq;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.UnitTests.Features.Donations.Queries.GetDonationById
{
    public class GetDonationByIdHandlerTests
    {
        private readonly Mock<IDonationRepository> _donationRepository = new();
        private readonly Mock<ICurrentUserService> _currentUser = new();

        private GetDonationByIdHandler CreateHandler()
        {
            return new GetDonationByIdHandler(
                _donationRepository.Object,
                _currentUser.Object);
        }

        private void SetupCurrentUser(Guid? userId, bool isAdmin = false)
        {
            _currentUser
                .SetupGet(x => x.UserId)
                .Returns(userId);

            _currentUser
                .SetupGet(x => x.IsAdmin)
                .Returns(isAdmin);
        }

        private void SetupDonation(Donation donation)
        {
            _donationRepository
                .Setup(x => x.GetByIdAsync(
                    donation.Id,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(donation);
        }

        [Fact]
        public async Task Handle_WithOwner_ShouldReturnDonation()
        {
            // Arrange
            var donorId = Guid.NewGuid();
            var donation = CreateDonation(donorId);

            SetupCurrentUser(donorId);
            SetupDonation(donation);

            var query = new GetDonationByIdQuery(donation.Id);
            var handler = CreateHandler();

            // Act
            var result = await handler.Handle(query);

            // Assert
            result.IsSuccess.Should().BeTrue();

            result.Value.Id.Should().Be(donation.Id);
            result.Value.DonorUserId.Should().Be(donorId);

            _donationRepository.Verify(
                x => x.GetByIdAsync(
                    donation.Id,
                    It.IsAny<CancellationToken>()),
                Times.Once);
        }

        [Fact]
        public async Task Handle_WithOtherUser_ShouldReturnNotFound()
        {
            // Arrange
            var donorId = Guid.NewGuid();
            var otherUserId = Guid.NewGuid();

            var donation = CreateDonation(donorId);

            SetupCurrentUser(otherUserId);
            SetupDonation(donation);

            var query = new GetDonationByIdQuery(donation.Id);
            var handler = CreateHandler();

            // Act
            var result = await handler.Handle(query);

            // Assert
            result.IsFailure.Should().BeTrue();
            result.Error.Should().Be(Errors.Donation.NotFound);
        }

        [Fact]
        public async Task Handle_WithAdmin_ShouldReturnDonation()
        {
            // Arrange
            var donorId = Guid.NewGuid();
            var adminId = Guid.NewGuid();

            var donation = CreateDonation(donorId);

            SetupCurrentUser(adminId, isAdmin: true);
            SetupDonation(donation);

            var query = new GetDonationByIdQuery(donation.Id);
            var handler = CreateHandler();

            // Act
            var result = await handler.Handle(query);

            // Assert
            result.IsSuccess.Should().BeTrue();

            result.Value.Id.Should().Be(donation.Id);
            result.Value.DonorUserId.Should().Be(donorId);
        }

        private static Donation CreateDonation(Guid donorId)
        {
            var campaignId = Guid.NewGuid();
            var amount = Money.Create(500m, "EGP").Value;

            var result = Donation.Create(
                campaignId,
                donorId,
                amount,
                new DateTime(2026, 11, 5, 10, 0, 0, DateTimeKind.Utc),
                donorId);

            result.IsSuccess.Should().BeTrue();

            typeof(BaseEntity)
                .GetProperty(nameof(BaseEntity.Id))!
                .SetValue(result.Value, Guid.NewGuid());

            return result.Value;
        }
    }
}
