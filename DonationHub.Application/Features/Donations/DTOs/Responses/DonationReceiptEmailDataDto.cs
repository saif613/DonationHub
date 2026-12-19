using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Donations.DTOs.Responses
{
    public record DonationReceiptEmailDataDto(
        string DonorEmail,
        string DonorName,
        string CampaignTitle,
        string ReceiptNumber,
        decimal Amount,
        string Currency,
        DateTime DonationDate,
        string PreferredLanguage,
        string ReceiptFileName);
}
