using DonationHub.Application.Common.Localization;
using FluentValidation;

namespace DonationHub.Application.Features.Auth.Commands.ChangePassword;

public sealed class ChangePasswordValidator: AbstractValidator<ChangePasswordCommand>
{
    public ChangePasswordValidator(IAppLocalizer localizer)
    {
        RuleFor(x => x.CurrentPassword)
            .NotEmpty()
            .WithMessage(localizer.Get("Auth.CurrentPasswordRequired"));

        RuleFor(x => x.NewPassword)
            .NotEmpty()
            .WithMessage(localizer.Get("Auth.NewPasswordRequired"))
            .MinimumLength(8)
            .WithMessage(localizer.Get("Auth.PasswordMinimumLength"));

        RuleFor(x => x.ConfirmNewPassword)
            .NotEmpty()
            .WithMessage(localizer.Get("Auth.PasswordConfirmationRequired"))
            .Equal(x => x.NewPassword)
            .WithMessage(localizer.Get("Auth.PasswordConfirmationMismatch"));
    }
}
