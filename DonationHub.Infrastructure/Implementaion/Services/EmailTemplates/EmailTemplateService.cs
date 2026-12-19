using DonationHub.Infrastructure.Implementaion.Services.EmailTemplates;
using System.Globalization;
using System.Net;

namespace DonationHub.Infrastructure.Services.EmailTemplates
{
    public class EmailTemplateService : IEmailTemplateService
    {
        public EmailTemplate BuildCampaignGoalReached(string creatorName, string campaignTitle, decimal goalAmount, string currency, string preferredLanguage)
        {
            var isArabic = IsArabic(preferredLanguage);

            var safeCreatorName = WebUtility.HtmlEncode(creatorName);
            var safeCampaignTitle = WebUtility.HtmlEncode(campaignTitle);
            var safeCurrency = WebUtility.HtmlEncode(currency);

            var culture = isArabic
                ? CultureInfo.GetCultureInfo("ar-EG")
                : CultureInfo.GetCultureInfo("en-US");

            var goalAmountText = $"{goalAmount.ToString("N2", culture)} {safeCurrency}";

            var subject = isArabic
                ? "تهانينا! حملتك حققت هدفها - DonationHub"
                : "Congratulations! Your Campaign Reached Its Goal - DonationHub";

            var htmlBody = isArabic
                ? $$"""
                <!DOCTYPE html>
                <html lang="ar" dir="rtl">
                <head>
                    <meta charset="UTF-8">
                </head>
                <body style="font-family: Arial, sans-serif; background-color: #f4f4f4; padding: 20px;">
                    <div style="max-width: 600px; margin: auto; background: white; padding: 30px; border-radius: 10px;">
                        <h1 style="color: #16a34a; text-align: center;">DonationHub</h1>
                        <h2>تهانينا يا {{safeCreatorName}}! 🎉</h2>
                        <p>يسعدنا إخبارك أن حملتك وصلت إلى هدفها بنجاح!</p>
                        <hr>
                        <p><strong>اسم الحملة:</strong> {{safeCampaignTitle}}</p>
                        <p><strong>الهدف المالي:</strong> {{goalAmountText}}</p>
                        <p>شكراً لثقتك في DonationHub، ومبروك تحقيق هدف حملتك!</p>
                    </div>
                </body>
                </html>
                """
                : $$"""
                <!DOCTYPE html>
                <html lang="en" dir="ltr">
                <head>
                    <meta charset="UTF-8">
                </head>
                <body style="font-family: Arial, sans-serif; background-color: #f4f4f4; padding: 20px;">
                    <div style="max-width: 600px; margin: auto; background: white; padding: 30px; border-radius: 10px;">
                        <h1 style="color: #16a34a; text-align: center;">DonationHub</h1>
                        <h2>Congratulations, {{safeCreatorName}}! 🎉</h2>
                        <p>We're happy to inform you that your campaign has successfully reached its goal!</p>
                        <hr>
                        <p><strong>Campaign:</strong> {{safeCampaignTitle}}</p>
                        <p><strong>Goal Amount:</strong> {{goalAmountText}}</p>
                        <p>Thank you for trusting DonationHub. Congratulations on reaching your campaign goal!</p>
                    </div>
                </body>
                </html>
                """;

            return new EmailTemplate(subject, htmlBody);
        }

        public EmailTemplate BuildDonationReceipt(string donorName, string campaignTitle, string receiptNumber, decimal amount, string currency, DateTime donationDate, string preferredLanguage)
        {
            var isArabic = IsArabic(preferredLanguage);

            var safeDonorName = WebUtility.HtmlEncode(donorName);
            var safeCampaignTitle = WebUtility.HtmlEncode(campaignTitle);
            var safeReceiptNumber = WebUtility.HtmlEncode(receiptNumber);
            var safeCurrency = WebUtility.HtmlEncode(currency);

            var culture = isArabic
                ? CultureInfo.GetCultureInfo("ar-EG")
                : CultureInfo.GetCultureInfo("en-US");

            var amountText = $"{amount.ToString("N2", culture)} {safeCurrency}";
            var dateText = donationDate.ToString("dd MMM yyyy", culture);

            var subject = isArabic
                ? "إيصال تبرعك - DonationHub"
                : "Your Donation Receipt - DonationHub";

            var htmlBody = isArabic
                ? $$"""
                <!DOCTYPE html>
                <html lang="ar" dir="rtl">
                <head>
                    <meta charset="UTF-8">
                </head>
                <body style="font-family: Arial, sans-serif; background-color: #f4f4f4; padding: 20px;">
                    <div style="max-width: 600px; margin: auto; background: white; padding: 30px; border-radius: 10px;">
                        <h1 style="color: #2563eb; text-align: center;">DonationHub</h1>
                        <h2>شكراً لتبرعك يا {{safeDonorName}} ❤️</h2>
                        <p>يسعدنا إخبارك بأن تبرعك قد تم بنجاح.</p>
                        <hr>
                        <p><strong>رقم الإيصال:</strong> {{safeReceiptNumber}}</p>
                        <p><strong>الحملة:</strong> {{safeCampaignTitle}}</p>
                        <p><strong>المبلغ:</strong> {{amountText}}</p>
                        <p><strong>تاريخ التبرع:</strong> {{dateText}}</p>
                        <p>مرفق مع هذا البريد إيصال التبرع بصيغة PDF.</p>
                        <p>شكراً لمساهمتك في صنع فرق ❤️</p>
                    </div>
                </body>
                </html>
                """
                : $$"""
                <!DOCTYPE html>
                <html lang="en" dir="ltr">
                <head>
                    <meta charset="UTF-8">
                </head>
                <body style="font-family: Arial, sans-serif; background-color: #f4f4f4; padding: 20px;">
                    <div style="max-width: 600px; margin: auto; background: white; padding: 30px; border-radius: 10px;">
                        <h1 style="color: #2563eb; text-align: center;">DonationHub</h1>
                        <h2>Thank you for your donation, {{safeDonorName}}! ❤️</h2>
                        <p>We're happy to confirm that your donation was successful.</p>
                        <hr>
                        <p><strong>Receipt Number:</strong> {{safeReceiptNumber}}</p>
                        <p><strong>Campaign:</strong> {{safeCampaignTitle}}</p>
                        <p><strong>Amount:</strong> {{amountText}}</p>
                        <p><strong>Donation Date:</strong> {{dateText}}</p>
                        <p>Your donation receipt is attached to this email as a PDF.</p>
                        <p>Thank you for making a difference! ❤️</p>
                    </div>
                </body>
                </html>
                """;

            return new EmailTemplate(subject, htmlBody);
        }

        private static bool IsArabic(string preferredLanguage) => string.Equals(preferredLanguage, "ar", StringComparison.OrdinalIgnoreCase);
    }
}
