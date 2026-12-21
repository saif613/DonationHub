

using DonationHub.Application.Interfaces.Services.Caching;
using Microsoft.Extensions.Caching.Distributed;
using StackExchange.Redis;
using System.Text.Json;

namespace DonationHub.Infrastructure.Implementaion.Services.Caching
{
    public class RedisCacheService : ICacheService
    {
        private readonly IDistributedCache _cache;
        private readonly IDatabase _database;

        private const string CacheGroupKeyPrefix = "DonationHub:cache-group:";
        private const string KeyGroupsHash = "DonationHub:cache-key-groups";

        public RedisCacheService(IDistributedCache cache, IConnectionMultiplexer redis)
        {
            _cache = cache;
            _database = redis.GetDatabase();
        }
        public async Task<T?> GetAsync<T>(string key, CancellationToken ct = default)
        {
            var json = await _cache.GetStringAsync(key, ct);

            if(json is null)
                return default;

            return JsonSerializer.Deserialize<T>(json);
        }

        public async Task RemoveAsync(string key, CancellationToken ct = default)
        {
            await _cache.RemoveAsync(key, ct);

            var cacheGroup = await _database.HashGetAsync(KeyGroupsHash, key);

            if (!cacheGroup.IsNull)
            {
                await _database.SetRemoveAsync($"{CacheGroupKeyPrefix}{cacheGroup}", key);
                await _database.HashDeleteAsync(KeyGroupsHash, key);
            }
        }

        public async Task RemoveGroupAsync(string cacheGroup, CancellationToken ct = default)
        {
            var groupKey = $"{CacheGroupKeyPrefix}{cacheGroup}";

            var keys = await _database.SetMembersAsync(groupKey);

            foreach (var key in keys)
            {
                ct.ThrowIfCancellationRequested();

                await _cache.RemoveAsync(key.ToString(), ct);
            }

            if (keys.Length > 0)
                await _database.HashDeleteAsync(KeyGroupsHash, keys);

            await _database.KeyDeleteAsync(groupKey);
        }

        public async Task SetAsync<T>(string key, T value, TimeSpan? absoluteExpiration = null, TimeSpan? slidingExpiration = null, string? cacheGroup = null, CancellationToken ct = default)
        {
            var json = JsonSerializer.Serialize(value);

            var options = new DistributedCacheEntryOptions();

            if (absoluteExpiration.HasValue)
                options.AbsoluteExpirationRelativeToNow = absoluteExpiration;

            if (slidingExpiration.HasValue)
                options.SlidingExpiration = slidingExpiration;

            await _cache.SetStringAsync(key, json, options, ct);

            if (cacheGroup is not null)
            {
                var previousGroup = await _database.HashGetAsync(KeyGroupsHash, key);

                if (!previousGroup.IsNull && previousGroup != cacheGroup)
                {
                    await _database.SetRemoveAsync($"{CacheGroupKeyPrefix}{previousGroup}", key);
                }
                await _database.SetAddAsync($"{CacheGroupKeyPrefix}{cacheGroup}", key);

                await _database.HashSetAsync(KeyGroupsHash, key, cacheGroup);
            }
        }
    }
}
