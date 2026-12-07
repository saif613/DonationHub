using DonationHub.Application.Common.Localization;
using FluentValidation;

namespace DonationHub.Application.Features.Auth.Commands.RefreshToken;

public sealed class RefreshTokenValidator: AbstractValidator<RefreshTokenCommand>
{
    public RefreshTokenValidator(IAppLocalizer localizer)
    {
        RuleFor(x => x.RefreshToken)
            .NotEmpty()
            .WithMessage(localizer.Get("Auth.RefreshTokenRequired"));
    }
}
