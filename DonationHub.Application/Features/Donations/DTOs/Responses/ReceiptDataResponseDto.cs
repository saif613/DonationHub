namespace DonationHub.Application.Features.Donations.DTOs.Responses
{
    public record ReceiptDataResponseDto(
        string ReceiptNumber,
        DateTime TransactionDate,
        string CampaignTitle,
        string CategoryName,
        string DonorName,
        decimal Amount,
        string Currency,
        string PreferredLanguage);    
}
