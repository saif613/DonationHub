using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Common.Localization
{
    public interface IAppLocalizer
    {
        string Get(string key);
        string Get(string key, params object[] arguments);
    }
}
