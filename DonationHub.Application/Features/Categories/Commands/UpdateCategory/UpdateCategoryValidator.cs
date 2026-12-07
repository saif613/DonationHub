using DonationHub.Application.Common.Localization;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Categories.Commands.UpdateCategory
{
    public sealed class UpdateCategoryValidator:AbstractValidator<UpdateCategoryCommand>
    {
        public UpdateCategoryValidator(IAppLocalizer localizer)
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage(localizer.Get("Common.IdRequired"));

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
