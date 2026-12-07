using DonationHub.Application.Common.Localization;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Infrastructure.Localization
{
    public class AppLocalizer : IAppLocalizer
    {
        private readonly IStringLocalizer<SharedResource> _localizer;

        public AppLocalizer(IStringLocalizer<SharedResource> localizer)
        {
            _localizer = localizer;
        }

        public string Get(string key)
        {
            return _localizer[key].Value;
        }

        public string Get(string key, params object[] arguments)
        {
            return _localizer[key, arguments].Value;
        }
    }
}
