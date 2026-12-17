using DonationHub.Domain.Common.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Common.Interfaces
{
    public interface IFileStorage
    {
        Task<Result<string>> SaveFileAsync(Stream content, string fileName, CancellationToken ct = default);
        Task<Result> DeleteFileAsync(string fileKey, CancellationToken ct = default);
        Task<Result<Stream>> OpenReadAsync(string fileKey, CancellationToken ct = default);
    }
}
