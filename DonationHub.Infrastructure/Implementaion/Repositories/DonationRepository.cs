using DonationHub.Application.Features.Donations.DTOs.Responses;
using DonationHub.Application.Interfaces.Repositories;
using DonationHub.Domain.Common.Results;
using DonationHub.Domain.Entities;
using DonationHub.Domain.Enums;
using DonationHub.Infrastructure.Identity;
using DonationHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace DonationHub.Infrastructure.Implementaion.Repositories
{
    public class DonationRepository : GenericRepository<Donation>, IDonationRepository
    {
        public DonationRepository(AppDbContext context) : base(context) { }

        public async Task<(IReadOnlyList<AdminDonationResponseDto> Items, int TotalCount)> GetAdminDonationsAsync(DonationStatus? status, Guid? campaignId, Guid? donorId, DateTime? from, DateTime? to, int pageNumber, int pageSize, CancellationToken ct = default)
        {
            var query = _dbSet.AsNoTracking();

            if (status.HasValue)
                query = query.Where(d => d.Status == status.Value);

            if (campaignId.HasValue)
                query = query.Where(d => d.CampaignId == campaignId.Value);

            if (donorId.HasValue)
                query = query.Where(d => d.DonorUserId == donorId.Value);

            if (from.HasValue)
                query = query.Where(d => d.CreatedAt >= from.Value);

            if (to.HasValue)
                query = query.Where(d => d.CreatedAt <= to.Value);

            var totalCount = await query.CountAsync(ct);

            var items = await query
                .OrderByDescending(d => d.CreatedAt)
                .ThenBy(d => d.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(d => new AdminDonationResponseDto(
                    d.Id,
                    d.CampaignId,
                    d.DonorUserId,
                    d.Amount.Amount,
                    d.Amount.Currency,
                    d.Status,
                    d.CreatedAt,
                    d.CompletedAt,
                    d.Campaign.TitleEn
                )).ToListAsync(ct);

            return (items, totalCount);
        }

        public async Task<Donation?> GetByIdWithCampaignAsync(Guid id, CancellationToken ct = default) => await _context.Donations
            .Include(d => d.Campaign)
            .FirstOrDefaultAsync(d => d.Id == id, ct);

        public async Task<DonationReceiptEmailDataDto?> GetDonationReceiptEmailDataAsync(Guid donationId, CancellationToken ct = default)
        {
            var emailData = await _dbSet
                .AsNoTracking()
                .Where(d =>
                d.Id == donationId &&
                d.Status == DonationStatus.Succeeded &&
                d.ReceiptFileName != null &&
                d.ReceiptNumber != null)
                .Join(
                _context.Set<ApplicationUser>(),
                donation => donation.DonorUserId,
                appUser => appUser.Id,
                (donation, appUser) => new { donation, appUser })
                .Join(
                _context.Set<User>(),
                x => x.donation.DonorUserId,
                user => user.Id,
                (x, user) => new { x.donation, x.appUser, user })
                .Join(
                _context.Campaigns,
                x => x.donation.CampaignId,
                campaign => campaign.Id,
                (x, campaign) => new DonationReceiptEmailDataDto(
                    x.appUser.Email!,
                    x.user.FullName,
                    x.user.PreferredLanguage == "ar"
                    ? campaign.TitleAr
                    : campaign.TitleEn,
                    x.donation.ReceiptNumber!,
                    x.donation.Amount.Amount,
                    x.donation.Amount.Currency,
                    x.donation.CompletedAt!.Value,
                    x.user.PreferredLanguage,
                    x.donation.ReceiptFileName!
                    ))
                .FirstOrDefaultAsync(ct);
            
            return emailData;
        }

        public async Task<(IReadOnlyList<MyDonationResponseDto> Items, int TotalCount)> GetMyDonationsAsync(Guid donorUserId, string? sortBy, bool descending, int pageNumber, int pageSize, CancellationToken ct = default)
        {
            var query = _dbSet
                .AsNoTracking()
                .Where(d => d.DonorUserId == donorUserId);

            var totalCount = await query.CountAsync(ct);

            IOrderedQueryable<Donation> orderedQuery = sortBy?.Trim().ToLowerInvariant() switch
            {
                "amount" => descending
                    ? query.OrderByDescending(c => c.Amount.Amount)
                    : query.OrderBy(c => c.Amount.Amount),

                "createdat" => descending
                    ? query.OrderByDescending(c => c.CreatedAt)
                    : query.OrderBy(c => c.CreatedAt),

                _ => query.OrderByDescending(c => c.CreatedAt)
            };

            var items = await orderedQuery
                .ThenBy(d => d.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(d => new MyDonationResponseDto(
                    d.Amount.Amount,
                    d.CreatedAt,
                    d.Status,
                    d.Campaign.TitleEn
                    )).ToListAsync(ct);

            return (items, totalCount);
        }

        public async Task<ReceiptDataResponseDto?> GetReceiptDataAsync(Guid donationId, CancellationToken ct = default)
        {
            var receiptData = await _dbSet
                .AsNoTracking()
                .Where(d =>
                d.Id == donationId &&
                d.Status == DonationStatus.Succeeded)
                .Join(
                _context.Campaigns,
                donation => donation.CampaignId,
                campaign => campaign.Id,
                (donation, campaign) => new { donation, campaign })
                .Join(
                _context.Categories,
                x => x.campaign.CategoryId,
                category => category.Id,
                (x, category) => new
                {
                    x.donation,
                    x.campaign,
                    category
                })
                .Join(
                _context.Set<User>(),
                x => x.donation.DonorUserId,
                donor => donor.Id,
                (x, donor) => new ReceiptDataResponseDto(
                    x.donation.ReceiptNumber!,
                    x.donation.CompletedAt!.Value,

                    donor.PreferredLanguage == "ar"
                    ? x.campaign.TitleAr
                    : x.campaign.TitleEn,

                    donor.PreferredLanguage == "ar"
                    ? x.category.NameAr
                    : x.category.NameEn,

                    donor.FullName,
                    x.donation.Amount.Amount,
                    x.donation.Amount.Currency,
                    donor.PreferredLanguage
                    ))
                .FirstOrDefaultAsync(ct);

            return receiptData;
        }

        public async Task<Result> SetReceiptFileNameAsync(Guid donationId, string fileKey, DateTime utcNow, CancellationToken ct = default)
        {
            var donation = await _dbSet.FirstOrDefaultAsync(d => d.Id == donationId, ct);

            if (donation is null)
                return Errors.Donation.NotFound;

            if (string.IsNullOrWhiteSpace(fileKey))
                return Errors.File.InvalidName;

            var result = donation.SetReceiptFileName(fileKey, utcNow);

            if (result.IsFailure)
                return result.Error;

            await _context.SaveChangesAsync(ct);

            return Result.Success();
        }
    }
}
