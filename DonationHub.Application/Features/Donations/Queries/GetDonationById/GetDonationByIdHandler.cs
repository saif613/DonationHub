using DonationHub.Application.Features.Donations.DTOs.Responses;
using DonationHub.Application.Interfaces.Repositories;
using DonationHub.Application.Interfaces.Services;
using DonationHub.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Donations.Queries.GetDonationById
{
    public sealed class GetDonationByIdHandler : IRequestHandler<GetDonationByIdQuery, Result<DonationDetailsResponseDto>>
    {
        private readonly IDonationRepository _donationRepository;
        private readonly ICurrentUserService _currentUserService;

        public GetDonationByIdHandler(IDonationRepository donationRepository, ICurrentUserService currentUserService)
        {
            _donationRepository = donationRepository;
            _currentUserService = currentUserService;
        }

        
        public async Task<Result<DonationDetailsResponseDto>> Handle(GetDonationByIdQuery request, CancellationToken ct = default)
        {
            var userId = _currentUserService.UserId;

            if (userId is null)
                return Errors.Auth.Unauthorized;

            var donation = await _donationRepository.GetByIdAsync(request.DonationId, ct);

            if (donation is null)
                return Errors.Donation.NotFound;

            var isOwner = donation.DonorUserId == userId.Value;

            if(!isOwner && !_currentUserService.IsAdmin)
                return Errors.Donation.NotFound;

            var response = new DonationDetailsResponseDto(
                donation.Id,
                donation.CampaignId,
                donation.DonorUserId,
                donation.Amount.Amount,
                donation.Amount.Currency,
                donation.Status,
                donation.CreatedAt,
                donation.CompletedAt,
                donation.ReceiptNumber,
                donation.ReceiptFileName);

            return Result.Success(response);
        }
    }
}
