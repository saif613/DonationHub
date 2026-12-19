using DonationHub.Application.Features.Campaigns.DTOs.Response;
using DonationHub.Application.Interfaces.Repositories;
using DonationHub.Domain.Entities;
using DonationHub.Domain.Enums;
using DonationHub.Infrastructure.Identity;
using DonationHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Infrastructure.Implementaion.Repositories
{
    public class CampaignRepository : GenericRepository<Campaign>, ICampaignRepository
    {
        public CampaignRepository(AppDbContext context) : base(context) { }

        public Task<bool> ExistsByTitleArAsync(string titleAr, Guid? excludeId = null, CancellationToken ct = default) => _dbSet.AsNoTracking().AnyAsync(c => c.TitleAr == titleAr && (!excludeId.HasValue || c.Id != excludeId.Value), ct);

        public Task<bool> ExistsByTitleEnAsync(string titleEn, Guid? excludeId = null, CancellationToken ct = default) => _dbSet.AsNoTracking().AnyAsync(c => c.TitleEn == titleEn && (!excludeId.HasValue || c.Id != excludeId.Value), ct);

        public void SetOriginalRowVersion(Campaign campaign, byte[] rowVersion) 
        {
            _context.Entry(campaign).Property(x => x.RowVersion).OriginalValue = rowVersion;
        }

        public async Task<bool> IsCampaignActive(Guid id, CancellationToken ct = default) => await _dbSet.AnyAsync(c => c.Id == id && c.Status == CampaignStatus.Active, ct);


        public async Task<(IReadOnlyList<MyCampaignResponseDto> Items, int TotalCount)> GetMyCampaignsPagedAsync(
            Guid userId,
            string? sortBy,
            bool descending,
            int page,
            int pageSize,
            CancellationToken ct = default)
        {
            var query = _dbSet
                .AsNoTracking()
                .Where(c => c.CreatedBy == userId);

            var total = await query.CountAsync(ct);

            IOrderedQueryable<Campaign> orderedQuery =
                sortBy?.Trim().ToLowerInvariant() switch
                {
                    "enddate" => descending
                        ? query.OrderByDescending(c => c.EndDate)
                        : query.OrderBy(c => c.EndDate),

                    "raisedamount" => descending
                        ? query.OrderByDescending(c => c.RaisedAmount)
                        : query.OrderBy(c => c.RaisedAmount),

                    "createdat" => descending
                        ? query.OrderByDescending(c => c.CreatedAt)
                        : query.OrderBy(c => c.CreatedAt),

                    _ => query.OrderByDescending(c => c.CreatedAt)
                };

            var items = await orderedQuery
                .ThenBy(c => c.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(c => new MyCampaignResponseDto(
                    c.Id,
                    c.TitleAr,
                    c.TitleEn,
                    c.DescriptionAr,
                    c.DescriptionEn,
                    c.GoalAmount.Amount,
                    c.GoalAmount.Currency,
                    c.RaisedAmount,
                    c.EndDate,
                    c.CategoryId,
                    c.BannerFileName,
                    c.Status
                ))
                .ToListAsync(ct);

            return (items, total);
        }



        public async Task<(IReadOnlyList<CampaignListItemResponseDto> Items, int TotalCount)> GetCampaignsPagedAsync(
            string language,
            string? search,
            Guid? categoryId,
            CampaignStatus? status,
            string? sortBy,
            bool descending,
            int pageNumber,
            int pageSize,
            DateTime utcNow,
            CancellationToken ct = default)
        {
            var query = _dbSet.AsNoTracking();

            query = query.Where(c => c.Status == (status ?? CampaignStatus.Active));

            if (categoryId.HasValue)
                query = query.Where(c => c.CategoryId == categoryId.Value);

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                if (language == "ar")
                    query = query.Where(c => c.TitleAr.Contains(search));
                else
                    query = query.Where(c => c.TitleEn.Contains(search));
            }

            var totalCount = await query.CountAsync(ct);

            IOrderedQueryable<Campaign> orderedQuery = sortBy?.Trim().ToLowerInvariant() switch
            {
                "enddate" => descending
                ? query.OrderByDescending(c => c.EndDate)
                : query.OrderBy(c => c.EndDate),

                "raisedamount" => descending
                ? query.OrderByDescending(c => c.RaisedAmount)
                : query.OrderBy(c => c.RaisedAmount),
                
                "createdat" => descending
                ? query.OrderByDescending(c => c.CreatedAt)
                : query.OrderBy(c => c.CreatedAt),
                
                _ => query.OrderByDescending(c => c.CreatedAt)
            };

            var isArabic = language == "ar";

            var items = await orderedQuery
                .ThenBy(c => c.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(c => new CampaignListItemResponseDto(
                    c.Id,
                    isArabic ? c.TitleAr : c.TitleEn,
                    isArabic ? c.DescriptionAr : c.DescriptionEn,
                    c.GoalAmount.Amount,
                    c.GoalAmount.Currency,
                    c.RaisedAmount,
                    c.EndDate,
                    c.CategoryId,
                    c.Status,
                    c.BannerFileName,
                    Math.Min(100m, (c.RaisedAmount / c.GoalAmount.Amount) * 100m),
                    Math.Max(0, EF.Functions.DateDiffDay(utcNow.Date, c.EndDate.Date)
                    )
                    )).ToListAsync(ct);

            return (items, totalCount);
        }



        public async Task<(IReadOnlyList<CampaignListItemResponseDto> Items, int TotalCount)> GetSuccessStoriesPagedAsync(
            string language,
            int pageNumber,
            int pageSize,
            DateTime utcNow,
            string? sortBy,
            bool descending,
            CancellationToken ct = default)
        {
            var query = _dbSet
                .AsNoTracking()
                .Where(c => c.Status == CampaignStatus.Completed);
            
            var totalCount = await query.CountAsync(ct);

            IOrderedQueryable<Campaign> orderedQuery = sortBy?.Trim().ToLowerInvariant() switch
            {
                "enddate" => descending
                ? query.OrderByDescending(c => c.EndDate)
                : query.OrderBy(c => c.EndDate),
                
                "raisedamount" => descending
                ? query.OrderByDescending(c => c.RaisedAmount)
                : query.OrderBy(c => c.RaisedAmount),
                
                "createdat" => descending
                ? query.OrderByDescending(c => c.CreatedAt)
                : query.OrderBy(c => c.CreatedAt),
                
                _ => query.OrderByDescending(c => c.CreatedAt)
            };

            var isArabic = language == "ar";

            var items = await orderedQuery
                .ThenBy(c => c.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(c => new CampaignListItemResponseDto(
                    c.Id,
                    isArabic ? c.TitleAr : c.TitleEn,
                    isArabic ? c.DescriptionAr : c.DescriptionEn,
                    c.GoalAmount.Amount,
                    c.GoalAmount.Currency,
                    c.RaisedAmount,
                    c.EndDate,
                    c.CategoryId,
                    c.Status,
                    c.BannerFileName,
                    Math.Min(100m, (c.RaisedAmount / c.GoalAmount.Amount) * 100m),
                    Math.Max(0, EF.Functions.DateDiffDay(utcNow.Date, c.EndDate.Date)
                    )
                    )).ToListAsync(ct);
            
            return (items, totalCount);
        }

        public async Task<CampaignDetailsResponseDto?> GetDetailsByIdAsync(Guid id, string language, DateTime utcNow, CancellationToken ct = default)
        {
            var isArabic = language == "ar";

            return await _dbSet
                .AsNoTracking()
                .Where(c => c.Id == id)
                .Select(c => new CampaignDetailsResponseDto(
                    c.Id,
                    isArabic ? c.TitleAr : c.TitleEn,
                    isArabic ? c.DescriptionAr : c.DescriptionEn,
                    c.GoalAmount.Amount,
                    c.GoalAmount.Currency,
                    c.RaisedAmount,
                    c.EndDate,
                    c.CategoryId,
                    c.Status,
                    c.BannerFileName,
                    Math.Min(100m, (c.RaisedAmount / c.GoalAmount.Amount) * 100m),
                    Math.Max(0, EF.Functions.DateDiffDay(utcNow.Date, c.EndDate.Date)),
                    c.RowVersion
                )).FirstOrDefaultAsync(ct);
        }

        public async Task<CampaignGoalReachedEmailDataDto?> GetGoalReachedEmailDataAsync(Guid campaignId, CancellationToken ct)
        {
            var emailData = await _dbSet
                .AsNoTracking()
                .Where(c => c.Id == campaignId && c.Status == CampaignStatus.Completed)
                .Join(
                _context.Set<User>(),
                campaign => campaign.CreatedBy,
                user => (Guid?)user.Id,
                (campaign, user) => new { campaign, user })
                .Join(
                _context.Set<ApplicationUser>(),
                x => x.user.Id,
                appUser => appUser.Id,
                (x, appUser) => new CampaignGoalReachedEmailDataDto(
                    appUser.Email!,
                    x.user.FullName,
                    x.user.PreferredLanguage == "ar"
                    ? x.campaign.TitleAr
                    : x.campaign.TitleEn,
                    x.campaign.GoalAmount.Amount,
                    x.campaign.RaisedAmount,
                    x.campaign.GoalAmount.Currency,
                    x.user.PreferredLanguage
                    ))
                .FirstOrDefaultAsync(ct);
            
            return emailData;
        }
    }
}
