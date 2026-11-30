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

            var (campaigns, totalRecords) =
               await _campaignRepository.GetSuccessStoriesPagedAsync(request.SortBy, request.Descending, pageNumber, pageSize, ct);

            var isArabic = request.Language == "ar";

            var utcNow = GetUtcNow();

            var response = campaigns.Select(c =>
            {
                var progressPercent = Math.Min(
                    100m,
                    (c.RaisedAmount / c.GoalAmount.Amount) * 100m);

                var daysLeft = Math.Max(
                    0,
                    (c.EndDate.Date - utcNow.Date).Days);

                return new CampaignListItemResponseDto(
                    c.Id,
                    isArabic ? c.TitleAr : c.TitleEn,
                    isArabic ? c.DescriptionAr : c.DescriptionEn,
                    c.GoalAmount.Amount,
                    c.GoalAmount.Currency,
                    c.RaisedAmount,
                    c.EndDate,
                    c.CategoryId,
                    c.Status,
                    c.BannerFileName,
                    progressPercent,
                    daysLeft
                );
            }).ToList();

            var pagedResponse = new PagedResponse<CampaignListItemResponseDto>(response, pageNumber, pageSize, totalRecords);

            return Result.Success<PagedResponse<CampaignListItemResponseDto>>(pagedResponse);
        }
    }
}
