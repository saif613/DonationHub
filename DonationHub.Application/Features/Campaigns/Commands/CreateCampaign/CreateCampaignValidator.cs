using DonationHub.Application.Common.Localization;
using DonationHub.Application.Features.Campaigns.DTOs;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.Commands.CreateCampaign
{
    public class CreateCampaignValidator: AbstractValidator<CreateCampaignCommand>
    {
        public CreateCampaignValidator(IAppLocalizer localizer)
        {
            RuleFor(x => x.TitleAr)
                .NotEmpty()
                .WithMessage(localizer.Get("Campaign.TitleArRequired"));

            RuleFor(x => x.TitleEn)
                .NotEmpty()
                .WithMessage(localizer.Get("Campaign.TitleEnRequired"));

            RuleFor(x => x.DescriptionAr)
                .NotEmpty()
                .WithMessage(localizer.Get("Campaign.DescriptionArRequired"));

            RuleFor(x => x.DescriptionEn)
                .NotEmpty()
                .WithMessage(localizer.Get("Campaign.DescriptionEnRequired"));

            RuleFor(x => x.Amount)
                .GreaterThan(0)
                .WithMessage(localizer.Get("Campaign.AmountMustBeGreaterThanZero"));

            RuleFor(x => x.Currency)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage(localizer.Get("Campaign.CurrencyRequired"))
                .Must(currency =>
                    currency.Trim().ToUpperInvariant() is "EGP" or "USD")
                .WithMessage(localizer.Get("Campaign.InvalidCurrency"));

            RuleFor(x => x.CategoryId)
                .NotEmpty()
                .WithMessage(localizer.Get("Campaign.CategoryRequired"));
        }
    }
}
