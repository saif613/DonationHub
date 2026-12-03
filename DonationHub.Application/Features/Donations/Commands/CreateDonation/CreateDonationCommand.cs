using DonationHub.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Donations.Commands.CreateDonation
{
    public record CreateDonationCommand(
        Guid CampaignId,
        decimal Amount
        ) : IRequest<Result<Guid>>;
}
