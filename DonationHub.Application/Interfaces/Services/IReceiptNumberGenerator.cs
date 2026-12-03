using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Interfaces.Services
{
    public interface IReceiptNumberGenerator
    {
        Task<string> GenerateAsync(CancellationToken ct = default);
    }
}
