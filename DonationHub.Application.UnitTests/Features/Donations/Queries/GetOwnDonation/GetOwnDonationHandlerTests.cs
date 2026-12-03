using DonationHub.Application.Features.Donations.DTOs.Responses;
using DonationHub.Application.Features.Donations.Queries.GetMyDonations;
using DonationHub.Application.Interfaces.Repositories;
using DonationHub.Application.Interfaces.Services;
using DonationHub.Domain.Common.Results;
using DonationHub.Domain.Enums;
using FluentAssertions;
using Moq;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.UnitTests.Features.Donations.Queries.GetOwnDonation
{
    public class GetOwnDonationHandlerTests
    {
        private readonly Mock<IDonationRepository> _donationRepository = new();
        private readonly Mock<ICurrentUserService> _currentUser = new();

        private GetMyDonationsHandler CreateHandler()
        {
            return new GetMyDonationsHandler(_donationRepository.Object, _currentUser.Object);
        }

        [Fact]
        public async Task Handle_WithValidUser_ShouldReturnMyDonations()
        {
        
            var userId = Guid.NewGuid();

            _currentUser
                .SetupGet(x => x.UserId)
                .Returns(userId);

            var items = new List<MyDonationResponseDto>
            {
                new(
                    500m,
                    new DateTime(2026, 11, 5, 10, 0, 0, DateTimeKind.Utc),
                    DonationStatus.Succeeded,
                    "Patients Treatment")
            };

            const int totalCount = 1;

            _donationRepository
                .Setup(x => x.GetMyDonationsAsync(
                    userId,
                    null,
                    true,
                    1,
                    20,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(((IReadOnlyList<MyDonationResponseDto>)items, totalCount));

            var query = new GetMyDonationsQuery();

            var handler = CreateHandler();

            var result = await handler.Handle(query);

            result.IsSuccess.Should().BeTrue();
            result.Value.items.Should().BeEquivalentTo(items);
            result.Value.page.Should().Be(1);
            result.Value.pageSize.Should().Be(20);
            result.Value.totalCount.Should().Be(totalCount);

            _donationRepository.Verify(
                x => x.GetMyDonationsAsync(
                    userId,
                    null,
                    true,
                    1,
                    20,
                    It.IsAny<CancellationToken>()),
                Times.Once);
        }

        [Fact]
        public async Task Handle_WithoutAuthenticatedUser_ShouldReturnUnauthorized()
        {
            _currentUser
                .SetupGet(x => x.UserId)
                .Returns((Guid?)null);

            var handler = CreateHandler();

            var query = new GetMyDonationsQuery();

            var result = await handler.Handle(query);

            result.IsFailure.Should().BeTrue();
            result.Error.Should().Be(Errors.Auth.Unauthorized);

            _donationRepository.Verify(
                x => x.GetMyDonationsAsync(
                    It.IsAny<Guid>(),
                    It.IsAny<string?>(),
                    It.IsAny<bool>(),
                    It.IsAny<int>(),
                    It.IsAny<int>(),
                    It.IsAny<CancellationToken>()),
                Times.Never);
        }
    }
}
