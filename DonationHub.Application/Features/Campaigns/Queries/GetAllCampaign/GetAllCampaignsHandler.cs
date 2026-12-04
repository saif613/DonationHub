using DonationHub.Application.Features.Campaigns.DTOs.Response;
using DonationHub.Application.Features.Category.DTOs.Responses;
using DonationHub.Application.Features.DTOs.Responses;
using DonationHub.Application.Interfaces.Repositories;
using DonationHub.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.Queries.GetAllCampaign
{
    public sealed class GetAllCampaignsHandler: IRequestHandler<GetAllCampaignsQuery, Result<PagedResponse<CampaignListItemResponseDto>>>
    {
        private readonly ICampaignRepository _campaignRepository;
        private readonly TimeProvider _timeProvider;

        public GetAllCampaignsHandler(ICampaignRepository campaignRepository, TimeProvider timeProvider)
        {
            _campaignRepository = campaignRepository;
            _timeProvider = timeProvider;
        }

        private DateTime GetUtcNow() => _timeProvider.GetUtcNow().UtcDateTime;
        public async Task<Result<PagedResponse<CampaignListItemResponseDto>>> Handle(GetAllCampaignsQuery request, CancellationToken ct)
        {
            var pageNumber = Math.Max(1, request.PageNumber);
            var pageSize = Math.Clamp(request.PageSize, 1, 50);

            var utcNow =GetUtcNow();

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

            return Result.Success(pagedResponse);
        }             
    }
}
