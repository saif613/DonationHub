using DonationHub.Application.Features.Campaigns.DTOs.Response;
using DonationHub.Application.Features.DTOs.Responses;
using DonationHub.Application.Interfaces.Repositories;
using DonationHub.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.Queries.GetAllCampaignSuccessStories
{
    public sealed class GetAllCampaignSuccessStoriesHandler : IRequestHandler<GetAllCampaignSuccessStoriesQuery, Result<PagedResponse<CampaignListItemResponseDto>>>
    {
        private readonly ICampaignRepository _campaignRepository;
        private readonly TimeProvider _timeProvider;

        public GetAllCampaignSuccessStoriesHandler(ICampaignRepository campaignRepository, TimeProvider timeProvider)
        {
            _campaignRepository = campaignRepository;
            _timeProvider = timeProvider;
        }

        private DateTime GetUtcNow() => _timeProvider.GetUtcNow().UtcDateTime;
        public async Task<Result<PagedResponse<CampaignListItemResponseDto>>> Handle(GetAllCampaignSuccessStoriesQuery request, CancellationToken ct)
        {
            var pageNumber = Math.Max(1, request.PageNumber);
            var pageSize = Math.Clamp(request.PageSize, 1, 50);

            var utcNow =GetUtcNow();

            var (campaigns, totalRecords) =
                await _campaignRepository.GetSuccessStoriesPagedAsync(
                    request.Language,
                    pageNumber,
                    pageSize,
                    utcNow,
                    request.SortBy,
                    request.Descending,
                    ct);

            var pagedResponse = new PagedResponse<CampaignListItemResponseDto>(
                campaigns.ToList(),
                pageNumber,
                pageSize,
                totalRecords);

            return Result.Success(pagedResponse);
        }
    }
}
