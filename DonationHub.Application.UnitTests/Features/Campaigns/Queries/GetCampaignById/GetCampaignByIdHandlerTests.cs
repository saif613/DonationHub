using DonationHub.Application.Features.Campaigns.DTOs.Response;
using DonationHub.Application.Features.Campaigns.Queries.GetCampaignById;
using DonationHub.Application.Interfaces.Repositories;
using DonationHub.Application.Interfaces.Services.Caching;
using DonationHub.Application.Options;
using DonationHub.Application.UnitTests.Common.TestData;
using DonationHub.Domain.ValueObjects;
using FluentAssertions;
using Moq;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.UnitTests.Features.Campaigns.Queries.GetCampaignById
{
    public class GetCampaignByIdHandlerTests
    {
        [Theory]
        [InlineData(5000, 50)]
        [InlineData(10000, 100)]
        [InlineData(15000, 100)]
        public async Task Handle_WhenReturningProgressPercent_ShouldReturnExpectedValue(
       decimal raisedAmount,
       decimal expectedProgress)
        {
            var data = new CampaignTestData();
            var campaign = data.CreateCampaign();

            var campaignRepo = new Mock<ICampaignRepository>();

            var expectedNow = data.Now;

            var response = new CampaignDetailsResponseDto(
                campaign.Id,
                campaign.TitleEn,
                campaign.DescriptionEn,
                campaign.GoalAmount.Amount,
                campaign.GoalAmount.Currency,
                raisedAmount,
                campaign.EndDate,
                campaign.CategoryId,
                campaign.Status,
                campaign.BannerFileName,
                expectedProgress,
                30,
                campaign.RowVersion
            );

            campaignRepo
                .Setup(x => x.GetDetailsByIdAsync(
                    campaign.Id,
                    "en",
                    expectedNow,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(response);

            var cacheService = new Mock<ICacheService>();

            var cacheOptions = Microsoft.Extensions.Options.Options.Create(new CacheOptions());

            var handler = new GetCampaignByIdHandler(
                campaignRepo.Object,
                data.TimeProvider,
                cacheService.Object,
                cacheOptions);

            var query = new GetCampaignByIdQuery(campaign.Id, "en");

            var result = await handler.Handle(query, CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.Value.ProgressPercent.Should().Be(expectedProgress);

            campaignRepo.Verify(x => x.GetDetailsByIdAsync(
                campaign.Id,
                "en",
                expectedNow,
                It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Handle_WhenTimeAdvances_ShouldReturnUpdatedDaysLeft()
        {
            var data = new CampaignTestData();
            var campaign = data.CreateCampaign();

            var campaignRepo = new Mock<ICampaignRepository>();

            var timeProvider = data.TimeProvider;

            timeProvider.Advance(TimeSpan.FromDays(3));

            var expectedNow = data.Now;

            var response = new CampaignDetailsResponseDto(
                campaign.Id,
                campaign.TitleEn,
                campaign.DescriptionEn,
                campaign.GoalAmount.Amount,
                campaign.GoalAmount.Currency,
                campaign.RaisedAmount,
                campaign.EndDate,
                campaign.CategoryId,
                campaign.Status,
                campaign.BannerFileName,
                0m,
                27,
                campaign.RowVersion
            );

            campaignRepo
                .Setup(x => x.GetDetailsByIdAsync(
                    campaign.Id,
                    "en",
                    expectedNow,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(response);

            var cacheService = new Mock<ICacheService>();

            var cacheOptions = Microsoft.Extensions.Options.Options.Create(new CacheOptions());

            var handler = new GetCampaignByIdHandler(
                campaignRepo.Object,
                data.TimeProvider,
                cacheService.Object,
                cacheOptions);

            var query = new GetCampaignByIdQuery(campaign.Id, "en");

            var result = await handler.Handle(query, CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.Value.DaysLeft.Should().Be(27);

            campaignRepo.Verify(x => x.GetDetailsByIdAsync(
                campaign.Id,
                "en",
                expectedNow,
                It.IsAny<CancellationToken>()),
                Times.Once);
        }

        [Fact]
        public async Task Handle_WhenCampaignHasEnded_ShouldReturnZeroDaysLeft()
        {
            var data = new CampaignTestData();
            var campaign = data.CreateCampaign();

            var campaignRepo = new Mock<ICampaignRepository>();

            var timeProvider = data.TimeProvider;

            timeProvider.Advance(TimeSpan.FromDays(31));

            var expectedNow = data.Now;

            var response = new CampaignDetailsResponseDto(
                campaign.Id,
                campaign.TitleEn,
                campaign.DescriptionEn,
                campaign.GoalAmount.Amount,
                campaign.GoalAmount.Currency,
                campaign.RaisedAmount,
                campaign.EndDate,
                campaign.CategoryId,
                campaign.Status,
                campaign.BannerFileName,
                0m,
                0,
                campaign.RowVersion
            );

            campaignRepo
                .Setup(x => x.GetDetailsByIdAsync(
                    campaign.Id,
                    "en",
                    expectedNow,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(response);

            var cacheService = new Mock<ICacheService>();

            var cacheOptions = Microsoft.Extensions.Options.Options.Create(new CacheOptions());

            var handler = new GetCampaignByIdHandler(
                campaignRepo.Object,
                data.TimeProvider,
                cacheService.Object,
                cacheOptions);

            var query = new GetCampaignByIdQuery(campaign.Id, "en");

            var result = await handler.Handle(query, CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.Value.DaysLeft.Should().Be(0);

            campaignRepo.Verify(x => x.GetDetailsByIdAsync(
                campaign.Id,
                "en",
                expectedNow,
                It.IsAny<CancellationToken>()),
                Times.Once);
        }
    }
}
