using DonationHub.Application.Common.Localization;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.Commands.UpdateCampaign
{
    public class UpdateCampaignValidator: AbstractValidator<UpdateCampaignCommand>
    {
        public UpdateCampaignValidator(IAppLocalizer localizer)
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

            RuleFor(x => x.CategoryId)
                .NotEmpty()
                .WithMessage(localizer.Get("Campaign.CategoryRequired"));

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

            RuleFor(x => x.RowVersion)
                .NotEmpty()
                .WithMessage(localizer.Get("Campaign.RowVersionRequired"));
        }
    }
}
