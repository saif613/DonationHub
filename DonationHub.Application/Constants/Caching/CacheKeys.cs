using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Constants.Caching
{
    public static class CacheKeys
    {
        public static string Categories(string language) => $"categories:list:{language}";
        public static string CampaignDetails(Guid campaignId, string language) => $"campaigns:details:{campaignId}:{language}";
        public static string Campaigns(string language, int pageNumber, int pageSize, Guid? categoryId, string? status, string? search, string? sortBy, bool descending)
            => $"campaigns:list:{language}" +
            $":page:{pageNumber}" +
            $":size:{pageSize}" +
            $":cat:{categoryId?.ToString() ?? "all"}" +
            $":status:{status ?? "all"}" +
            $":search:{search?.Trim().ToLowerInvariant() ?? "none"}" +
            $":sort:{sortBy?.ToLowerInvariant() ?? "default"}" +
            $":desc:{descending}";
        public static string SuccessStories(string language, int pageNumber, int pageSize, string? sortBy, bool descending)
            => $"campaigns:success-stories:{language}" +
            $":page:{pageNumber}" +
            $":size:{pageSize}" +
            $":sort:{sortBy?.ToLowerInvariant() ?? "default"}" +
            $":desc:{descending}";
    }
}
