using DonationHub.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Donations.Commands.GenerateDonationReceipt
{
    public record GenerateDonationReceiptCommand(Guid DonationId): IRequest<Result>;
   
}
