using DonationHub.Application.Common.Localization;
using FluentValidation;

namespace DonationHub.Application.Features.Auth.Commands.Login;

public sealed class LoginValidator: AbstractValidator<LoginCommand>
{
    public LoginValidator(IAppLocalizer localizer)
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage(localizer.Get("Auth.EmailRequired"))
            .EmailAddress()
            .WithMessage(localizer.Get("Auth.InvalidEmailFormat"));

        RuleFor(x => x.Password)
            .NotEmpty()
            .WithMessage(localizer.Get("Auth.PasswordRequired"));
    }
}
