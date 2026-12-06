using DonationHub.Application.Constants.Caching;
using DonationHub.Application.Interfaces.Services.Caching;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Infrastructure.Implementaion.Services.Caching
{
    public class CacheInvalidationService : ICacheInvalidationService
    {
        private readonly ICacheService _cacheService;

        public CacheInvalidationService(ICacheService cacheService)
        {
            _cacheService = cacheService;
        }

        public Task InvalidateCategoriesAsync(CancellationToken ct = default) => _cacheService.RemoveGroupAsync(CacheGroups.Categories, ct);
        public Task InvalidateCampaignListsAsync(CancellationToken ct = default) => _cacheService.RemoveGroupAsync(CacheGroups.CampaignLists, ct);
        public Task InvalidateCampaignDetailsAsync(Guid campaignId, CancellationToken ct = default) => _cacheService.RemoveGroupAsync(CacheGroups.CampaignDetails(campaignId), ct);
        public Task InvalidateSuccessStoriesAsync(CancellationToken ct = default) => _cacheService.RemoveGroupAsync(CacheGroups.SuccessStories, ct);
    }
}
