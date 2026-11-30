using DonationHub.Application.Features.Campaigns.DTOs.Response;
using DonationHub.Application.Features.DTOs.Responses;
using DonationHub.Application.Interfaces.Repositories;
using DonationHub.Application.Interfaces.Services;
using DonationHub.Domain.Common.Results;
using MediatR;

namespace DonationHub.Application.Features.Campaigns.Queries.GetMyCampaigns
{
    public sealed class GetMyCampaignsHandler : IRequestHandler<GetMyCampaignsQuery, Result<PagedResponse<MyCampaignResponseDto>>>
    {
        private readonly ICampaignRepository _campaignRepository;
        private readonly ICurrentUserService _currentUser;

        public GetMyCampaignsHandler(ICampaignRepository campaignRepository, ICurrentUserService currentUser)
        {
            _campaignRepository = campaignRepository;
            _currentUser = currentUser;
        }
        public async Task<Result<PagedResponse<MyCampaignResponseDto>>> Handle(GetMyCampaignsQuery request, CancellationToken ct)
        {
            var userId = _currentUser.UserId;

            if (userId is null)
                return Errors.Auth.Unauthorized;

            var pageNumber = Math.Max(1, request.PageNumber);
            var pageSize = Math.Clamp(request.PageSize, 1, 50);

            var (campaigns, totalCount) = await _campaignRepository.GetMyCampaignsPagedAsync(userId.Value, request.SortBy,request.Descending, request.PageNumber, request.PageSize, ct);

            var data = campaigns.Select(c => new MyCampaignResponseDto(
                c.Id,
                c.TitleAr,
                c.TitleEn,
                c.DescriptionAr,
                c.DescriptionEn,
                c.GoalAmount.Amount,
                c.GoalAmount.Currency,
                c.RaisedAmount,
                c.EndDate,
                c.CategoryId,
                c.BannerFileName,
                c.Status
                )).ToList();

            var response = new PagedResponse<MyCampaignResponseDto>(data, request.PageNumber, request.PageSize, totalCount);

            return Result.Success(response);
        }
    }
}
