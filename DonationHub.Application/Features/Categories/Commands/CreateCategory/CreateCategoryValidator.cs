using DonationHub.Application.Common.Localization;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Categories.Commands.CreateCategory
{
    public class CreateCategoryValidator: AbstractValidator<CreateCategoryCommand>
    {
        public CreateCategoryValidator(IAppLocalizer localizer)
        {
            RuleFor(x => x.NameAr)
                .NotEmpty()
                .WithMessage(localizer.Get("Category.NameArRequired"))
                .MaximumLength(100)
                .WithMessage(localizer.Get("Category.NameArMaximumLength"));

            RuleFor(x => x.NameEn)
                .NotEmpty()
                .WithMessage(localizer.Get("Category.NameEnRequired"))
                .MaximumLength(100)
                .WithMessage(localizer.Get("Category.NameEnMaximumLength"));
        }
    }
}
