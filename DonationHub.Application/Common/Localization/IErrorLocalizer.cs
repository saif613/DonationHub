using DonationHub.Domain.Common.Results;

namespace DonationHub.Application.Common.Localization
{
    public interface IErrorLocalizer
    {
        string Localize(Error error);
    }
}
