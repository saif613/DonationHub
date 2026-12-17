using DonationHub.Application.Exceptions;
using DonationHub.Application.Interfaces.Repositories;
using DonationHub.Application.Interfaces.Services;
using DonationHub.Application.Interfaces.Services.Caching;
using DonationHub.Application.Interfaces.UnitOfWork;
using DonationHub.Domain.Common.Results;
using DonationHub.Domain.Enums;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Donations.Commands.MarkDonationSucceeded
{
    public sealed class MarkDonationSucceededHandler : IRequestHandler<MarkDonationSucceededCommand, Result>
    {
        private const int MaxAttempts = 3;
        private readonly IReceiptJobScheduler _receiptJobScheduler;
        private readonly IDonationRepository _donationRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly TimeProvider _timeProvider;
        private readonly IReceiptNumberGenerator _receiptNumberGenerator;
        private readonly ICurrentUserService _currentUser;
        private readonly ILogger<MarkDonationSucceededHandler> _logger;
        private readonly ICacheInvalidationService _cacheInvalidationService;

        public MarkDonationSucceededHandler(IDonationRepository donationRepository, IUnitOfWork unitOfWork, TimeProvider timeProvider, IReceiptNumberGenerator receiptNumberGenerator, ICurrentUserService currentUser, ILogger<MarkDonationSucceededHandler> logger, ICacheInvalidationService cacheInvalidationService, IReceiptJobScheduler receiptJobScheduler)
        {
            _donationRepository = donationRepository;
            _unitOfWork = unitOfWork;
            _timeProvider = timeProvider;
            _receiptNumberGenerator = receiptNumberGenerator;
            _currentUser = currentUser;
            _logger = logger;
            _cacheInvalidationService = cacheInvalidationService;
            _receiptJobScheduler = receiptJobScheduler;
        }

        private DateTime GetUtcNow() => _timeProvider.GetUtcNow().UtcDateTime;
        public async Task<Result> Handle(MarkDonationSucceededCommand request, CancellationToken ct)
        {
            var userId = _currentUser.UserId;

            if (userId is null)
                return Errors.Auth.Unauthorized;

            for(var attempt = 1; attempt <= MaxAttempts; attempt++)
            {
                try
                {
                    return await TryMarkDonationSucceededAsync(request.DonationId, userId.Value, ct);
                }
                catch (ConcurrencyException ex) 
                {
                    _logger.LogWarning(
                        ex,
                        "Concurrency conflict while marking Donation {DonationId} as succeeded. Attempt {Attempt}/{MaxAttempts}",
                        request.DonationId,
                        attempt,
                        MaxAttempts);

                    _unitOfWork.ClearChangeTracker();

                    if (attempt == MaxAttempts)
                        return Errors.Campaign.ConcurrencyConflict;
                }
            }
            return Errors.Campaign.ConcurrencyConflict;
        }

        private async Task<Result> TryMarkDonationSucceededAsync(Guid donationId, Guid userId, CancellationToken ct)
        {
            var isLatePayment = false;
            Guid campaignId = Guid.Empty;
            CampaignStatus campaignStatus = default;
            DateTime campaignEndDate = default;           

            var result = await _unitOfWork.ExcuteInTRansactionAsync(async () =>
            {
                var donation = await _donationRepository.GetByIdWithCampaignAsync(donationId, ct);

                if (donation is null)
                    return Errors.Donation.NotFound;

                var donationStatus = donation.Status;

                if (donationStatus != DonationStatus.Pending)
                    return Errors.Donation.InvalidState;

                var campaign = donation.Campaign;

                var utcNow = GetUtcNow();

                isLatePayment = campaign.Status != CampaignStatus.Active || campaign.EndDate <= utcNow;

                var receiptNumber = await _receiptNumberGenerator.GenerateAsync(ct);

                var markSucceededResult = donation.MarkSucceeded(utcNow, receiptNumber, userId, null);

                if (markSucceededResult.IsFailure)
                    return markSucceededResult.Error;

                var registerSuccessfulDonation = campaign.RegisterSuccessfulDonation(donation.Amount, utcNow, userId);

                if (registerSuccessfulDonation.IsFailure)
                    return registerSuccessfulDonation.Error;

                campaignId = campaign.Id;
                campaignStatus = campaign.Status;
                campaignEndDate = campaign.EndDate;

                await _unitOfWork.SaveChangesAsync(ct);

                return Result.Success();

            }, ct);

            if(result.IsSuccess)
            {
                ScheduleReceiptGeneration(donationId);

                await _cacheInvalidationService.InvalidateCampaignListsAsync(ct);

                await _cacheInvalidationService.InvalidateCampaignDetailsAsync(campaignId, ct);

                await _cacheInvalidationService.InvalidateSuccessStoriesAsync(ct);
            }

            if (result.IsSuccess && isLatePayment)
            {
                _logger.LogWarning("Late payment succeeded for Donation {DonationId}, Campaign {CampaignId}. Campaign status: {CampaignStatus}, EndDate: {EndDate}",
                    donationId,
                    campaignId,
                    campaignStatus,
                    campaignEndDate);
            }

            return result;
        }

        private void ScheduleReceiptGeneration(Guid donationId)
        {
            try
            {
                var jobId = _receiptJobScheduler.EnqueueReceiptGeneration(donationId);

                _logger.LogInformation("Receipt generation job {JobId} scheduled for Donation {DonationId}", jobId, donationId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to schedule receipt generation for Donation {DonationId}", donationId);
            }
        }
    }
}
