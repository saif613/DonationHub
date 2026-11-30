using DonationHub.Application.Features.Campaigns.DTOs.Response;
using DonationHub.Application.Features.DTOs.Responses;
using DonationHub.Domain.Common.Results;
using DonationHub.Domain.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.Queries.GetAllCampaign
{
    public record GetAllCampaignsQuery(
        string Language, 
        string? Search = null,
        Guid? CategoryId = null,
        CampaignStatus? Status = null,
        string? SortBy = null,
        bool Descending = true,
        int PageNumber = 1,
        int PageSize = 20): IRequest<Result<PagedResponse<CampaignListItemResponseDto>>>;    
}
