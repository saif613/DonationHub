using DonationHub.Application.Features.Donations.DTOs.Responses;
using DonationHub.Application.Interfaces.Repositories;
using DonationHub.Domain.Entities;
using DonationHub.Domain.Enums;
using DonationHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace DonationHub.Infrastructure.Implementaion.Repositories
{
    public class DonationRepository: GenericRepository<Donation>, IDonationRepository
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
    }
}
