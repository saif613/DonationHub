using DonationHub.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.DTOs.Response
{
    public record MyCampaignResponseDto(Guid Id,
    string TitleAr,
    string TitleEn,
    string DescriptionAr,
    string DescriptionEn,
    decimal GoalAmount,
    string Currency,
    decimal RaisedAmount,
    DateTime EndDate,
    Guid CategoryId,
    string? BannerFileName,
    CampaignStatus Status);

}
