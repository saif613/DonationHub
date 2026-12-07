using DonationHub.Application.Common.Localization;
using FluentValidation;

namespace DonationHub.Application.Features.Auth.Commands.Register;

public sealed class RegisterValidator: AbstractValidator<RegisterCommand>
{
    public RegisterValidator(IAppLocalizer localizer)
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

        RuleFor(x => x.Password)
            .NotEmpty()
            .WithMessage(localizer.Get("Auth.PasswordRequired"))
            .MinimumLength(8)
            .WithMessage(localizer.Get("Auth.PasswordMinimumLength"))
            .Matches("[A-Z]")
            .WithMessage(localizer.Get("Auth.PasswordUppercaseRequired"))
            .Matches("[a-z]")
            .WithMessage(localizer.Get("Auth.PasswordLowercaseRequired"))
            .Matches("[0-9]")
            .WithMessage(localizer.Get("Auth.PasswordDigitRequired"));
    }
}
