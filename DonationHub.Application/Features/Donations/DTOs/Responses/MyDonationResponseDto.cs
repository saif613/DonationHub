using DonationHub.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Donations.DTOs.Responses
{
    public record MyDonationResponseDto(
        decimal Amount,
        DateTime CreatedAt,
        DonationStatus Status,        
        string CampaignTitle);    
}
