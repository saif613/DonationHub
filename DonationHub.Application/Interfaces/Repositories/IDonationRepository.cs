using DonationHub.Application.Features.Donations.DTOs.Responses;
using DonationHub.Domain.Entities;
using DonationHub.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Interfaces.Repositories
{
    public interface IDonationRepository: IGenericRepository<Donation>
    {
        Task<(IReadOnlyList<MyDonationResponseDto> Items, int TotalCount)> GetMyDonationsAsync(Guid donorUserId, string? sortBy, bool descending, int pageNumber, int pageSize, CancellationToken ct = default);
        Task<(IReadOnlyList<AdminDonationResponseDto> Items, int TotalCount)> GetAdminDonationsAsync(
            DonationStatus? status,
            Guid? campaignId,
            Guid? donorId,
            DateTime? from,
            DateTime? to,
            int pageNumber,
            int pageSize,
            CancellationToken ct = default);
        Task<Donation?> GetByIdWithCampaignAsync(Guid id, CancellationToken ct = default);
    }
}
