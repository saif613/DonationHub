using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Constants.Caching
{
    public static class CacheGroups
    {
        public const string Categories = "categories";
        public const string CampaignLists = "campaign-lists";
        public const string SuccessStories = "success-stories";
        public static string CampaignDetails(Guid campaignId) => $"campaign-details:{campaignId}";
    }
}
