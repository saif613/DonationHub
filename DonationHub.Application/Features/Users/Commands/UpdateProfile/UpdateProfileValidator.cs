using DonationHub.Application.Common.Localization;
using FluentValidation;

namespace DonationHub.Application.Features.Users.Commands.UpdateProfile;

public sealed class UpdateProfileValidator: AbstractValidator<UpdateProfileCommand>
{
    public UpdateProfileValidator(IAppLocalizer localizer)
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage(localizer.Get("Auth.EmailRequired"))
            .EmailAddress()
            .WithMessage(localizer.Get("Auth.InvalidEmailFormat"));

        RuleFor(x => x.FullName)
            .NotEmpty()
            .WithMessage(localizer.Get("Auth.FullNameRequired"))
            .MaximumLength(150)
            .WithMessage(localizer.Get("Auth.FullNameMaximumLength"))
            .MinimumLength(2)
            .WithMessage(localizer.Get("Auth.FullNameMinimumLength"));
    }
}
