using DonationHub.Application.Common.Localization;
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
        public CreateDonationValidator(IOptions<DonationOptions> options, IAppLocalizer localizer)
        {
            var minimumAmount = options.Value.MinimumDonationAmount;
            var maximumAmount = options.Value.MaximumDonationAmount;

            RuleFor(x => x.CampaignId)
                .NotEmpty()
                .WithMessage(localizer.Get("Donation.CampaignIdRequired"));

            RuleFor(x => x.Amount)
                .InclusiveBetween(minimumAmount, maximumAmount)
                .WithMessage(localizer.Get("Donation.AmountRange", minimumAmount, maximumAmount));
        }
    }
}
