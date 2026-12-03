using Donation.Tests.Common;
using DonationHub.Domain.Common.Results;
using DonationHub.Domain.Entities;
using DonationHub.Domain.Enums;
using DonationHub.Domain.ValueObjects;
using FluentAssertions;

namespace Donation.Tests.EntitiesTest
{
    public class DonationTests
    {
        private static DonationHub.Domain.Entities.Donation CreateDonation()
        {
            var result = DonationHub.Domain.Entities.Donation.Create(
                Guid.NewGuid(),
                Guid.NewGuid(),
                Money.Create(100m, "EGP").Value,
                TestDateTime.Now,
                null);

            return result.Value;
        }

        [Fact]
        public void MarkSucceeded_WhenDonationIsPending_ShouldSucceed()
        {
            // Arrange
            var donation = CreateDonation();
            const string receiptNumber = "DN-2026-000001";

            // Act
            var result = donation.MarkSucceeded(TestDateTime.Later, receiptNumber,
                null);

            // Assert
            result.IsSuccess.Should().BeTrue();
            donation.Status.Should().Be(DonationStatus.Succeeded);
        }

        [Fact]
        public void MarkFailed_WhenDonationIsPending_ShouldSucceed()
        {
            // Arrange
            var donation = CreateDonation();

            // Act
            var result = donation.MarkFailed("Payment declined", TestDateTime.Later, null);

            // Assert
            result.IsSuccess.Should().BeTrue();
            donation.Status.Should().Be(DonationStatus.Failed);
        }

        [Fact]
        public void MarkFailed_WhenDonationIsSucceeded_ShouldFail()
        {
            // Arrange
            var donation = CreateDonation();

            donation.MarkSucceeded(TestDateTime.Now, "DN-2026-000001", null);

            // Act
            var result = donation.MarkFailed("Payment declined", TestDateTime.Later, null);

            // Assert
            result.IsFailure.Should().BeTrue();
            result.Error.Should().Be(Errors.Donation.InvalidState);
            donation.Status.Should().Be(DonationStatus.Succeeded);
        }

        [Fact]
        public void MarkSucceeded_WhenDonationIsFailed_ShouldFail()
        {
            // Arrange
            var donation = CreateDonation();

            donation.MarkFailed("Payment declined", TestDateTime.Now, null);

            // Act
            var result = donation.MarkSucceeded(TestDateTime.Later, "DN-2026-000001", null);

            // Assert
            result.IsFailure.Should().BeTrue();
            result.Error.Should().Be(Errors.Donation.InvalidState);
            donation.Status.Should().Be(DonationStatus.Failed);
        }
    }
}
