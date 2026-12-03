using DonationHub.Application.Features.Donations.DTOs.Responses;
using DonationHub.Application.Features.DTOs.Responses;
using DonationHub.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Donations.Queries.GetMyDonations
{
    public record GetMyDonationsQuery(string? SortBy = null, bool Descending = true, int PageNumber = 1, int PageSize = 20) : IRequest<Result<PagedResponse<MyDonationResponseDto>>>;
}
