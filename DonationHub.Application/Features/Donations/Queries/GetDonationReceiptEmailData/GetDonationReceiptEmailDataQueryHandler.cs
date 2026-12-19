using DonationHub.Application.Features.Donations.DTOs.Responses;
using DonationHub.Application.Interfaces.Repositories;
using DonationHub.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Donations.Queries.GetDonationReceiptEmailData
{
    public sealed class GetDonationReceiptEmailDataQueryHandler : IRequestHandler<GetDonationReceiptEmailDataQuery, Result<DonationReceiptEmailDataDto>>
    {
        private readonly IDonationRepository _donationRepository;

        public GetDonationReceiptEmailDataQueryHandler(IDonationRepository donationRepository)
        {
            _donationRepository = donationRepository;
        }
        public async Task<Result<DonationReceiptEmailDataDto>> Handle(GetDonationReceiptEmailDataQuery request, CancellationToken ct)
        {
            var emailData = await _donationRepository.GetDonationReceiptEmailDataAsync(request.DonationId, ct);

            if (emailData is null)
                return Errors.Donation.ReceiptNotReady;

            return Result.Success(emailData);
        }
    }
}
