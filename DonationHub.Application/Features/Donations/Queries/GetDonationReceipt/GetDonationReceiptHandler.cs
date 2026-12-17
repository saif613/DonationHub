using DonationHub.Application.Common.Interfaces;
using DonationHub.Application.Interfaces.Repositories;
using DonationHub.Application.Interfaces.Services;
using DonationHub.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Donations.Queries.GetDonationReceipt
{
    public sealed class GetDonationReceiptHandler : IRequestHandler<GetDonationReceiptQuery, Result<Stream>>
    {
        private readonly IDonationRepository _donationRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly IFileStorage _fileStorage;

        public GetDonationReceiptHandler(IDonationRepository donationRepository, ICurrentUserService currentUserService, IFileStorage fileStorage)
        {
            _donationRepository = donationRepository;
            _currentUserService = currentUserService;
            _fileStorage = fileStorage;
        }

        public async Task<Result<Stream>> Handle(GetDonationReceiptQuery request, CancellationToken ct)
        {
            var donation = await _donationRepository.GetByIdAsync(request.DonationId, ct);

            if (donation is null)
                return Errors.Donation.NotFound;

            var isOwner = donation.DonorUserId == _currentUserService.UserId;
            var isAdmin = _currentUserService.IsAdmin;

            if (!isOwner && !isAdmin)
                return Errors.Donation.NotFound;

            if (string.IsNullOrWhiteSpace(donation.ReceiptFileName))
                return Errors.Donation.ReceiptNotReady;

            return await _fileStorage.OpenReadAsync(donation.ReceiptFileName, ct);

        }
    }
}
