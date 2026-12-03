using DonationHub.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Donations.DTOs.Responses
{
    public record DonationDetailsResponseDto(
        Guid Id,
        Guid CampaignId,
        Guid DonorUserId,
        decimal Amount,
        string Currency,
        DonationStatus Status,
        DateTime CreatedAt,
        DateTime? CompletedAt,
        string? ReceiptNumber,
        string? ReceiptFileName);    
}
