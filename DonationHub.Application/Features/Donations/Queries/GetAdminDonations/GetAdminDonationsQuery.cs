using DonationHub.Application.Features.Donations.DTOs.Responses;
using DonationHub.Application.Features.DTOs.Responses;
using DonationHub.Domain.Common.Results;
using DonationHub.Domain.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Donations.Queries.GetAdminDonations
{
    public record GetAdminDonationsQuery(
        DonationStatus? Status = null,
        Guid? CampaignId = null,
        Guid? DonorId = null,
        DateTime? From = null,
        DateTime? To = null,
        int PageNumber = 1,
        int PageSize = 20): IRequest<Result<PagedResponse<AdminDonationResponseDto>>>;    
}
