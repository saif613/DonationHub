using DonationHub.Application.Common.Localization;
using FluentValidation;
using FluentValidation.Validators;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Categories.Queries.GetCategoryById
{
    public class GetCategoryByIdValidator: AbstractValidator<GetCategoryByIdQuery>
    {
        public GetCategoryByIdValidator(IAppLocalizer localizer)
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage(localizer.Get("Common.IdRequired"));
        }
    }
}
