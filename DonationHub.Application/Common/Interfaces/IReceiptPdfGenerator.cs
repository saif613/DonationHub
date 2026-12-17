using DonationHub.Application.Features.Donations.DTOs.Responses;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Common.Interfaces
{
    public interface IReceiptPdfGenerator
    {
        Task<Stream> GenerateAsync(ReceiptDataResponseDto receiptData,  CancellationToken ct = default);
    }
}
