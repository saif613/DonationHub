using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DonationHub.Application.Options
{
    public class CacheOptions
    {
        public const string SectionName = "CacheOptions";
        [Range(1, 1440)]
        public int CategoriesExpirationMinutes { get; set; } = 10;
        [Range(1, 1440)]
        public int CampaignsExpirationMinutes { get; set; } = 5;
        [Range(1, 1440)]
        public int SuccessStoriesExpirationMinutes { get; set; } = 10;
        [Range(1, 1440)]
        public int CampaignDetailsAbsoluteExpirationMinutes { get; set; } = 60;
        [Range(1, 1440)]
        public int CampaignDetailsSlidingExpirationMinutes { get; set; } = 10;
    }
}
