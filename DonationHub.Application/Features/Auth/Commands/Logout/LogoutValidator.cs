using DonationHub.Application.Common.Localization;
using FluentValidation;

namespace DonationHub.Application.Features.Auth.Commands.Logout;

public sealed class LogoutValidator: AbstractValidator<LogoutCommand>
{
    public LogoutValidator(IAppLocalizer localizer)
    {
        RuleFor(x => x.RefreshToken)
            .NotEmpty()
            .WithMessage(localizer.Get("Auth.RefreshTokenRequired"));
    }
}

