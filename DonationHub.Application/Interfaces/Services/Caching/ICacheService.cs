using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Interfaces.Services.Caching
{
    public interface ICacheService
    {
        Task<T?> GetAsync<T>(string key, CancellationToken ct = default);
        Task SetAsync<T>(string key, T value, TimeSpan? absoluteExpiration = null, TimeSpan? slidingExpiration = null, string? cacheGroup = null, CancellationToken ct = default);
        Task RemoveAsync(string key, CancellationToken ct = default);
        Task RemoveGroupAsync(string cacheGroup, CancellationToken ct = default);
    }
}
