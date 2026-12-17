using DonationHub.Application.Common.Interfaces;
using DonationHub.Application.Interfaces.Repositories;
using DonationHub.Domain.Common.Results;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Donations.Commands.GenerateDonationReceipt
{
    public sealed class GenerateDonationReceiptCommandHandler : IRequestHandler<GenerateDonationReceiptCommand, Result>
    {
        private readonly IDonationRepository _donationRepository;
        private readonly IReceiptPdfGenerator _receiptPdfGenerator;
        private readonly IFileStorage _fileStorage;
        private readonly TimeProvider _timeProvider;
        private readonly ILogger<GenerateDonationReceiptCommandHandler> _logger;

        public GenerateDonationReceiptCommandHandler(IDonationRepository donationRepository, IReceiptPdfGenerator receiptPdfGenerator, IFileStorage fileStorage, TimeProvider timeProvider, ILogger<GenerateDonationReceiptCommandHandler> logger)
        {
            _donationRepository = donationRepository;
            _receiptPdfGenerator = receiptPdfGenerator;
            _fileStorage = fileStorage;
            _timeProvider = timeProvider;
            _logger = logger;
        }

        private DateTime GetUtcNow() => _timeProvider.GetUtcNow().UtcDateTime;
        public async Task<Result> Handle(GenerateDonationReceiptCommand request, CancellationToken ct)
        {
            var receiptData = await _donationRepository.GetReceiptDataAsync(request.DonationId,  ct);

            if (receiptData is null)
                return Errors.Donation.NotFound;

            await using var pdfStream = await _receiptPdfGenerator.GenerateAsync(receiptData, ct);

            
            var fileResult = await _fileStorage.SaveFileAsync(pdfStream, $"receipt-{request.DonationId:N}.pdf", ct);

            if (fileResult.IsFailure)
                return fileResult.Error;

            var updateResult = await _donationRepository.SetReceiptFileNameAsync(request.DonationId, fileResult.Value, GetUtcNow(), ct);

            if (updateResult.IsFailure)
            {
                await _fileStorage.DeleteFileAsync(fileResult.Value, ct);

                return updateResult.Error;
            }

            _logger.LogInformation("Receipt generated successfully for Donation {DonationId}", request.DonationId);

            return Result.Success();

        }
    }
}
