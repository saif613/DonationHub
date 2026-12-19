using DonationHub.Application.Features.Campaigns.DTOs.Response;
using DonationHub.Domain.Entities;
using DonationHub.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Interfaces.Repositories
{
    public interface ICampaignRepository: IGenericRepository<Campaign>
    {
        public Task<bool> ExistsByTitleArAsync(string titleAr, Guid? excludeId = null, CancellationToken ct = default);
        public Task<bool> ExistsByTitleEnAsync(string titleEn, Guid? excludeId = null, CancellationToken ct = default);
        public void SetOriginalRowVersion(Campaign campaign, byte[] rowVersion);
        Task<bool> IsCampaignActive(Guid id, CancellationToken ct = default);

        Task<(IReadOnlyList<MyCampaignResponseDto> Items, int TotalCount)> GetMyCampaignsPagedAsync(
            Guid userId,
            string? sortBy,
            bool descending,
            int page,
            int pageSize,
            CancellationToken ct = default);
        Task<(IReadOnlyList<CampaignListItemResponseDto> Items, int TotalCount)> GetCampaignsPagedAsync(
            string language,
            string? search,
            Guid? categoryId,
            CampaignStatus? status,
            string? sortBy,
            bool descending,
            int pageNumber,
            int pageSize,
            DateTime utcNow,
            CancellationToken ct = default);

        Task<(IReadOnlyList<CampaignListItemResponseDto> Items, int TotalCount)> GetSuccessStoriesPagedAsync(
            string language,
            int pageNumber,
            int pageSize,
            DateTime utcNow,
            string? sortBy,
            bool descending,
            CancellationToken ct = default);

        Task<CampaignDetailsResponseDto?> GetDetailsByIdAsync(Guid id, string language, DateTime utcNow, CancellationToken ct = default);

        Task<CampaignGoalReachedEmailDataDto?> GetGoalReachedEmailDataAsync(Guid campaignId, CancellationToken ct);
    }
}
