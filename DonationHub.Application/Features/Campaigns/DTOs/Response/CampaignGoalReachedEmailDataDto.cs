using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.DTOs.Response
{
    public record CampaignGoalReachedEmailDataDto(
        string OwnerEmail,
        string OwnerName,
        string CampaignTitle,
        decimal GoalAmount,
        decimal RaisedAmount,
        string Currency,
        string PreferredLanguage);   
}
