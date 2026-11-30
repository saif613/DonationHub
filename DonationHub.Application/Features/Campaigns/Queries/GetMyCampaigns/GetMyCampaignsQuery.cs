using DonationHub.Application.Features.Campaigns.DTOs.Response;
using DonationHub.Application.Features.DTOs.Responses;
using DonationHub.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.Queries.GetMyCampaigns
{
    public record GetMyCampaignsQuery(
        string? SortBy = null,
        bool Descending = true,
        int PageNumber = 1,
        int PageSize = 10) : IRequest<Result<PagedResponse<MyCampaignResponseDto>>>;

}
