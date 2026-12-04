using DonationHub.Application.Interfaces.Repositories;
using DonationHub.Application.Interfaces.Services;
using DonationHub.Application.Interfaces.UnitOfWork;
using DonationHub.Domain.Common.Results;
using DonationHub.Domain.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.Commands.DeleteCampaign
{
    public sealed class DeleteCampaignHandler : IRequestHandler<DeleteCampaignCommand, Result>
    {
        private readonly ICampaignRepository _campaignRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICampaignOwnershipService _campaignOwnershipService;
        public DeleteCampaignHandler(ICampaignRepository campaignRepository, IUnitOfWork unitOfWork, ICampaignOwnershipService campaignOwnershipService)
        {
            _campaignRepository = campaignRepository;
            _unitOfWork = unitOfWork;
            _campaignOwnershipService = campaignOwnershipService;
        }
        public async Task<Result> Handle(DeleteCampaignCommand request, CancellationToken ct)
        {
            var campaign = await _campaignRepository.GetByIdAsync(request.Id, ct);

            if (campaign is null)
                return Errors.Campaign.NotFound;

            if (!_campaignOwnershipService.CanManage(campaign))
                return Errors.Campaign.NotFound;

            if (campaign.Status == CampaignStatus.Active)
                return Errors.Campaign.CannotDeleteActiveCampaign;

            _campaignRepository.Delete(campaign);

            await _unitOfWork.SaveChangesAsync(ct);

            return Result.Success();
        }
    }
}
