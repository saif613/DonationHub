using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Interfaces.Services.Caching
{
    public interface ICacheInvalidationService
    {
        Task InvalidateCategoriesAsync(CancellationToken ct = default);
        Task InvalidateCampaignListsAsync(CancellationToken ct = default);
        Task InvalidateCampaignDetailsAsync(Guid campaignId, CancellationToken ct = default);
        Task InvalidateSuccessStoriesAsync(CancellationToken ct = default);
    }
}
