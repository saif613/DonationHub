using DonationHub.Application.Constants.Caching;
using DonationHub.Application.Features.Campaigns.DTOs.Response;
using DonationHub.Application.Features.Category.DTOs.Responses;
using DonationHub.Application.Interfaces.Repositories;
using DonationHub.Application.Interfaces.Services;
using DonationHub.Application.Interfaces.Services.Caching;
using DonationHub.Application.Interfaces.UnitOfWork;
using DonationHub.Application.Options;
using DonationHub.Domain.Common.Results;
using MediatR;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.Queries.GetCampaignById
{
    public sealed class GetCampaignByIdHandler : IRequestHandler<GetCampaignByIdQuery, Result<CampaignDetailsResponseDto>>
    {
        private readonly ICampaignRepository _campaignRepository;
        private readonly TimeProvider _timeProvider;
        private readonly ICacheService _cacheService;
        private readonly CacheOptions _cacheOptions;

        public GetCampaignByIdHandler(ICampaignRepository campaignRepository, TimeProvider timeProvider, ICacheService cacheService, IOptions<CacheOptions> cacheOptions)
        {
            _campaignRepository = campaignRepository;
            _timeProvider = timeProvider;
            _cacheService = cacheService;
            _cacheOptions = cacheOptions.Value;
        }
        private DateTime GetUtcNow() => _timeProvider.GetUtcNow().UtcDateTime;
        public async Task<Result<CampaignDetailsResponseDto>> Handle(GetCampaignByIdQuery request, CancellationToken ct)
        {
            var cacheKey = CacheKeys.CampaignDetails(request.Id, request.Language);

            var cachedCampaign = await _cacheService.GetAsync<CampaignDetailsResponseDto>(cacheKey, ct);

            if (cachedCampaign is not null)
                return Result.Success(cachedCampaign);

            var utcNow = GetUtcNow();

            var campaign = await _campaignRepository.GetDetailsByIdAsync(request.Id, request.Language, utcNow, ct);

            if (campaign is null)
                return Errors.Campaign.NotFound;

            await _cacheService.SetAsync(cacheKey, campaign, absoluteExpiration: TimeSpan.FromMinutes(_cacheOptions.CampaignDetailsAbsoluteExpirationMinutes), slidingExpiration: TimeSpan.FromMinutes(
                _cacheOptions.CampaignDetailsSlidingExpirationMinutes), cacheGroup: CacheGroups.CampaignDetails(campaign.Id), ct: ct);

            return Result.Success(campaign);
        }
    }
}
