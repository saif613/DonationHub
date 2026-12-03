using DonationHub.Application.Interfaces.Services;
using DonationHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace DonationHub.Infrastructure.Implementaion.Services
{
    public class ReceiptNumberGenerator : IReceiptNumberGenerator
    {
        private readonly AppDbContext _context;
        private readonly TimeProvider _timeProvider;

        public ReceiptNumberGenerator(AppDbContext context, TimeProvider timeProvider)
        {
            _context = context;
            _timeProvider = timeProvider;
        }
        private DateTime GetUtcNow() => _timeProvider.GetUtcNow().UtcDateTime;
        public async Task<string> GenerateAsync(CancellationToken ct = default)
        {
            var year = GetUtcNow().Year;

            var connection = _context.Database.GetDbConnection();
            var shouldClose = connection.State != ConnectionState.Open;

            if (shouldClose)
                await connection.OpenAsync(ct);

            try
            {
                await using var command = connection.CreateCommand();
                command.CommandText = "SELECT NEXT VALUE FOR dbo.ReceiptNumberSequence";
                command.Transaction = _context.Database.CurrentTransaction?.GetDbTransaction();

                var result = await command.ExecuteScalarAsync(ct);
                var sequence = Convert.ToInt64(result);

                return $"DN-{year}-{sequence:D6}";
            }
            finally
            {
                if (shouldClose)
                    await connection.CloseAsync();
            }
        }       
            
    }

}

