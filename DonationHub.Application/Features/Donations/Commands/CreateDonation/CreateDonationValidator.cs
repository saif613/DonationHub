using DonationHub.Application.Options;
using FluentValidation;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Donations.Commands.CreateDonation
{
    public class CreateDonationValidator: AbstractValidator<CreateDonationCommand>
    {
        public CreateDonationValidator(IOptions<DonationOptions> options)
        {
            RuleFor(x => x.CampaignId)
                .NotEmpty()
                .WithMessage("CampaignId is required.");

             RuleFor(x => x.Amount)
            .InclusiveBetween(options.Value.MinimumDonationAmount, options.Value.MaximumDonationAmount)
            .WithMessage($"Amount must be between {options.Value.MinimumDonationAmount} and {options.Value.MaximumDonationAmount}.");
        }
    }
}
