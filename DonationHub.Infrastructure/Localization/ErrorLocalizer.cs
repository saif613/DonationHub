using DonationHub.Application.Common.Localization;
using DonationHub.Domain.Common.Results;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Infrastructure.Localization
{
    public class ErrorLocalizer : IErrorLocalizer
    {
        private readonly IStringLocalizer<SharedResource> _localizer;

        public ErrorLocalizer(IStringLocalizer<SharedResource> localizer)
        {
            _localizer = localizer;
        }
        public string Localize(Error error)
        {
            ArgumentNullException.ThrowIfNull(error);

            var localizedMessage = _localizer[error.Code];

            return localizedMessage.ResourceNotFound ? error.Message : localizedMessage.Value;
        }
    }
}
