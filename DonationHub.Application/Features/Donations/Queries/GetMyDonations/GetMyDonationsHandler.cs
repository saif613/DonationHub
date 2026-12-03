using DonationHub.Application.Features.Donations.DTOs.Responses;
using DonationHub.Application.Features.DTOs.Responses;
using DonationHub.Application.Interfaces.Repositories;
using DonationHub.Application.Interfaces.Services;
using DonationHub.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Donations.Queries.GetMyDonations
{
    public sealed class GetMyDonationsHandler : IRequestHandler<GetMyDonationsQuery, Result<PagedResponse<MyDonationResponseDto>>>
    {
        private readonly IDonationRepository _donationRepository;
        private readonly ICurrentUserService _currentUserService;

        public GetMyDonationsHandler(IDonationRepository donationRepository, ICurrentUserService currentUserService)
        {
            _donationRepository = donationRepository;
            _currentUserService = currentUserService;
        }

        public async Task<Result<PagedResponse<MyDonationResponseDto>>> Handle(GetMyDonationsQuery request, CancellationToken ct = default)
        {
            var userId = _currentUserService.UserId;

            if (userId is null)
                return Errors.Auth.Unauthorized;

            var (items, totalCount) = await _donationRepository.GetMyDonationsAsync(
                userId.Value,
                request.SortBy,
                request.Descending,
                request.PageNumber,
                request.PageSize,
                ct);

            var response = new PagedResponse<MyDonationResponseDto>(
                items.ToList(),
                request.PageNumber,
                request.PageSize,
                totalCount);

            return Result.Success(response);
        }
    }
}
