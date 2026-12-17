using DonationHub.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Donations.Queries.GetDonationReceipt
{
    public record GetDonationReceiptQuery(Guid DonationId): IRequest<Result<Stream>>;
}
