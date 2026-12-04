using DonationHub.Application.Features.Campaigns.DTOs.Response;
using DonationHub.Application.Features.Category.DTOs.Responses;
using DonationHub.Application.Interfaces.Repositories;
using DonationHub.Application.Interfaces.Services;
using DonationHub.Application.Interfaces.UnitOfWork;
using DonationHub.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.Queries.GetCampaignById
{
    public sealed class GetCampaignByIdHandler : IRequestHandler<GetCampaignByIdQuery, Result<CampaignDetailsResponseDto>>
    {
        private readonly ICampaignRepository _campaignRepository;
        private readonly TimeProvider _timeProvider;

        public GetCampaignByIdHandler(ICampaignRepository campaignRepository, TimeProvider timeProvider)
        {
            _campaignRepository = campaignRepository;
            _timeProvider = timeProvider;
        }
        private DateTime GetUtcNow() => _timeProvider.GetUtcNow().UtcDateTime;
        public async Task<Result<CampaignDetailsResponseDto>> Handle(GetCampaignByIdQuery request, CancellationToken ct)
        {
            var utcNow = GetUtcNow();

            var campaign = await _campaignRepository.GetDetailsByIdAsync(request.Id, request.Language, utcNow, ct);

            if (campaign is null)
                return Errors.Campaign.NotFound;

            return Result.Success(campaign);
        }
    }
}
