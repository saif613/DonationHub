using DonationHub.Application.Interfaces.Repositories;
using DonationHub.Application.Interfaces.Services;
using DonationHub.Application.Interfaces.UnitOfWork;
using DonationHub.Application.Options;
using DonationHub.Domain.Common.Results;
using DonationHub.Domain.Entities;
using DonationHub.Domain.Enums;
using DonationHub.Domain.ValueObjects;
using MediatR;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Donations.Commands.CreateDonation
{
    public sealed class CreateDonationHandler : IRequestHandler<CreateDonationCommand, Result<Guid>>
    {
        private readonly IDonationRepository _donationRepository;
        private readonly ICampaignRepository _campaignRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUserService;
        private readonly TimeProvider _timeProvider;
        private readonly IOptions<DonationOptions> _donationOptions;

        public CreateDonationHandler(IDonationRepository donationRepository, ICampaignRepository campaignRepository, IUnitOfWork unitOfWork, ICurrentUserService currentUserService,
            TimeProvider timeProvider, IOptions<DonationOptions> donationOptions)
        {
            _donationRepository = donationRepository;
            _campaignRepository = campaignRepository;
            _unitOfWork = unitOfWork;
            _currentUserService = currentUserService;
            _timeProvider = timeProvider;
            _donationOptions = donationOptions;
        }
        private DateTime GetUtcNow() => _timeProvider.GetUtcNow().UtcDateTime;

        public async Task<Result<Guid>> Handle(CreateDonationCommand request, CancellationToken ct = default)
        {
            var userId = _currentUserService.UserId;

            if (userId is null)
                return Errors.Auth.Unauthorized;

            var dateTimeNow = GetUtcNow();

            var campaign = await _campaignRepository.GetByIdAsync(request.CampaignId, ct);

            if (campaign is null)
                return Errors.Campaign.NotFound;

            if (campaign.Status != CampaignStatus.Active)
                return Errors.Campaign.NotActive;

            if (campaign.EndDate <= dateTimeNow)
                return Errors.Campaign.EndDateInPast;

            var options = _donationOptions.Value;

            if (request.Amount < options.MinimumDonationAmount || request.Amount > options.MaximumDonationAmount)
                return Errors.Donation.AmountOutOfRange;

            var campaignCurrency = campaign.GoalAmount.Currency;

            var money = Money.Create(request.Amount, campaignCurrency);

            if (money.IsFailure)
                return money.Error;            

            var donation = Donation.Create(campaign.Id, userId.Value, money.Value, dateTimeNow, userId.Value);

            if (donation.IsFailure)
                return donation.Error;

            await _donationRepository.AddAsync(donation.Value, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            return Result.Success(donation.Value.Id);
        }
    }
}
