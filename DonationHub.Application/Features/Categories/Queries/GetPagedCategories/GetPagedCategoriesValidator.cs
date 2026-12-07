using DonationHub.Application.Common.Localization;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Categories.Queries.GetPagedCategories
{
    public class GetPagedCategoriesValidator: AbstractValidator<GetPagedCategoriesQuery>
    {
        public GetPagedCategoriesValidator(IAppLocalizer localizer)
        {
            RuleFor(x => x.PageNumber)
                .GreaterThan(0)
                .WithMessage(localizer.Get("Common.PageNumberMustBePositive"));

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 100)
                .WithMessage(localizer.Get("Common.PageSizeRange"));
        }
    }
}
