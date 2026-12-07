using DonationHub.Application.Common.Localization;
using FluentValidation;

namespace DonationHub.Application.Features.Users.Commands.ChangeLanguage;

public sealed class ChangeLanguageValidator: AbstractValidator<ChangeLanguageCommand>
{
    public ChangeLanguageValidator(IAppLocalizer localizer)
    {
        RuleFor(x => x.Language)
            .NotEmpty()
            .WithMessage(localizer.Get("User.LanguageRequired"))
            .Must(language =>
                string.Equals(language, "ar", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(language, "en", StringComparison.OrdinalIgnoreCase))
            .WithMessage(localizer.Get("User.InvalidLanguage"));
    }
}
