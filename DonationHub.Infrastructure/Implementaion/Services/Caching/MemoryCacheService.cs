using DonationHub.Application.Interfaces.Services.Caching;
using Microsoft.Extensions.Caching.Memory;
using System.Collections.Concurrent;

// Not currently used.
// RedisCacheService is the active caching implementation.

namespace DonationHub.Infrastructure.Implementaion.Services.Caching
{
    public class MemoryCacheService : ICacheService
    {
        private readonly IMemoryCache _cache;
        private readonly ConcurrentDictionary<string, ConcurrentDictionary<string, byte>> _groups = new();
        public MemoryCacheService(IMemoryCache cache)
        {
            _cache = cache;
        }
        public Task<T?> GetAsync<T>(string key, CancellationToken ct = default)
        {
            _cache.TryGetValue(key, out T? value);
            return Task.FromResult(value);
        }

        public Task RemoveAsync(string key, CancellationToken ct = default)
        {
            _cache.Remove(key);

            foreach (var group in _groups.Values)
                group.TryRemove(key, out _);

            return Task.CompletedTask;
        }

        public Task RemoveGroupAsync(string cacheGroup, CancellationToken ct = default)
        {
            if (_groups.TryRemove(cacheGroup, out var keys))
            {
                foreach (var key in keys.Keys)
                    _cache.Remove(key);
            }
            return Task.CompletedTask;
        }

        public Task SetAsync<T>(string key, T value, TimeSpan? absoluteExpiration = null, TimeSpan? slidingExpiration = null, string? cacheGroup = null, CancellationToken ct = default)
        {
            var options = new MemoryCacheEntryOptions();

            if(absoluteExpiration.HasValue)
                options.AbsoluteExpirationRelativeToNow = absoluteExpiration;

            if(slidingExpiration.HasValue)
                options.SlidingExpiration = slidingExpiration.Value;

            _cache.Set(key, value, options);

            if (cacheGroup is not null)
            {
                var keys = _groups.GetOrAdd(cacheGroup, _ => new ConcurrentDictionary<string, byte>());

                keys.TryAdd(key, 0);
            }
            return Task.CompletedTask;
        }
    }
}
