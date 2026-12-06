using DonationHub.Application.Constants.Caching;
using DonationHub.Application.Features.Campaigns.DTOs.Response;
using DonationHub.Application.Features.Category.DTOs.Responses;
using DonationHub.Application.Features.DTOs.Responses;
using DonationHub.Application.Interfaces.Repositories;
using DonationHub.Application.Interfaces.Services.Caching;
using DonationHub.Application.Options;
using DonationHub.Domain.Common.Results;
using MediatR;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.Queries.GetAllCampaign
{
    public sealed class GetAllCampaignsHandler: IRequestHandler<GetAllCampaignsQuery, Result<PagedResponse<CampaignListItemResponseDto>>>
    {
        private readonly ICampaignRepository _campaignRepository;
        private readonly TimeProvider _timeProvider;
        private readonly ICacheService _cacheService;
        private readonly CacheOptions _cacheOptions;

        public GetAllCampaignsHandler(ICampaignRepository campaignRepository, TimeProvider timeProvider, ICacheService cacheService, IOptions<CacheOptions> cacheOptions)
        {
            _campaignRepository = campaignRepository;
            _timeProvider = timeProvider;
            _cacheService = cacheService;
            _cacheOptions = cacheOptions.Value;
        }

        private DateTime GetUtcNow() => _timeProvider.GetUtcNow().UtcDateTime;
        public async Task<Result<PagedResponse<CampaignListItemResponseDto>>> Handle(GetAllCampaignsQuery request, CancellationToken ct)
        {          

            var pageNumber = Math.Max(1, request.PageNumber);
            var pageSize = Math.Clamp(request.PageSize, 1, 50);

            var cacheKey = CacheKeys.Campaigns(
                request.Language,
                pageNumber,
                pageSize,
                request.CategoryId,
                request.Status?.ToString(),
                request.Search,
                request.SortBy,
                request.Descending);

            var cachedCampaigns = await _cacheService.GetAsync<PagedResponse<CampaignListItemResponseDto>>(cacheKey, ct);

            if (cachedCampaigns is not null)
                return Result.Success(cachedCampaigns);

            var utcNow = GetUtcNow();

            var (campaigns, totalRecords) =
                await _campaignRepository.GetCampaignsPagedAsync(
                    request.Language,
                    request.Search,
                    request.CategoryId,
                    request.Status,
                    request.SortBy,
                    request.Descending,
                    pageNumber,
                    pageSize,
                    utcNow,
                    ct);

            var pagedResponse = new PagedResponse<CampaignListItemResponseDto>(
                campaigns.ToList(),
                pageNumber,
                pageSize,
                totalRecords);

            await _cacheService.SetAsync(cacheKey, pagedResponse, absoluteExpiration: TimeSpan.FromMinutes(_cacheOptions.CampaignsExpirationMinutes), cacheGroup: CacheGroups.CampaignLists, ct: ct);

            return Result.Success(pagedResponse);
        }             
    }
}
