namespace DonationHub.Infrastructure.Implementaion.Services.EmailTemplates
{
    public interface IEmailTemplateService
    {
        EmailTemplate BuildDonationReceipt(
            string donorName,
            string campaignTitle,
            string receiptNumber,
            decimal amount,
            string currency,
            DateTime donationDate,
            string preferredLanguage);

        EmailTemplate BuildCampaignGoalReached(
            string creatorName,
            string campaignTitle,
            decimal goalAmount,
            string currency,
            string preferredLanguage);
    }
}
