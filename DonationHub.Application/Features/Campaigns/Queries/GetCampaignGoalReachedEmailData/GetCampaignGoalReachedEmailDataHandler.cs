using DonationHub.Application.Features.Campaigns.DTOs.Response;
using DonationHub.Application.Interfaces.Repositories;
using DonationHub.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.Queries.GetCampaignGoalReachedEmailData
{
    public sealed class GetCampaignGoalReachedEmailDataHandler : IRequestHandler<GetCampaignGoalReachedEmailDataQuery, Result<CampaignGoalReachedEmailDataDto>>
    {
        private readonly ICampaignRepository _campaignRepository;

        public GetCampaignGoalReachedEmailDataHandler(ICampaignRepository campaignRepository)
        {
            _campaignRepository = campaignRepository;
        }
        public async Task<Result<CampaignGoalReachedEmailDataDto>> Handle(GetCampaignGoalReachedEmailDataQuery request, CancellationToken ct)
        {
            var data = await _campaignRepository.GetGoalReachedEmailDataAsync(request.CampaignId, ct);

            if (data is null)
                return Errors.Campaign.NotFound;

            return Result.Success(data);
        }
    }
}
