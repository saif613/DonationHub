using DonationHub.Application.Features.Donations.DTOs.Responses;
using DonationHub.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Donations.Queries.GetDonationReceiptEmailData
{
    public record GetDonationReceiptEmailDataQuery(Guid DonationId) : IRequest<Result<DonationReceiptEmailDataDto>>;
}
