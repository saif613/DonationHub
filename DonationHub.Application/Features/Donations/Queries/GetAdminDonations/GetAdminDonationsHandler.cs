using DonationHub.Application.Features.Donations.DTOs.Responses;
using DonationHub.Application.Features.DTOs.Responses;
using DonationHub.Application.Interfaces.Repositories;
using DonationHub.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Donations.Queries.GetAdminDonations
{
    public sealed class GetAdminDonationsHandler : IRequestHandler<GetAdminDonationsQuery, Result<PagedResponse<AdminDonationResponseDto>>>
    {
        private readonly IDonationRepository _donationRepository;

        public GetAdminDonationsHandler(IDonationRepository donationRepository)
        {
            _donationRepository = donationRepository;
        }
        public async Task<Result<PagedResponse<AdminDonationResponseDto>>> Handle(GetAdminDonationsQuery request, CancellationToken ct = default)
        {
            var (items, totalCount) = await _donationRepository.GetAdminDonationsAsync(
                request.Status,
                request.CampaignId,
                request.DonorId,
                request.From,
                request.To,
                request.PageNumber,
                request.PageSize,
                ct);

            var response = new PagedResponse<AdminDonationResponseDto>(items.ToList(), request.PageNumber, request.PageSize, totalCount);

            return Result.Success(response);
        }
    }
}
