using DonationHub.Application.Common.Localization;
using DonationHub.Application.Features.Campaigns.DTOs.Response;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.Queries.GetCampaignById
{
    public class GetCampaignByIdValidator: AbstractValidator<GetCampaignByIdQuery>
    {
        public GetCampaignByIdValidator(IAppLocalizer localizer)
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage(localizer.Get("Common.IdRequired"));

            RuleFor(x => x.Language)
                .NotEmpty()
                .WithMessage(localizer.Get("User.LanguageRequired"))
                .Must(x => x == "ar" || x == "en")
                .WithMessage(localizer.Get("User.LanguageMustBeArOrEn"));
        }
    }
}
