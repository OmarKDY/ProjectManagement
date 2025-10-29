using Microsoft.Extensions.Caching.Memory;
using ProjectManagement.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectManagement.Infrastructure.Services
{
    public class CachingService : ICachingService
    {
        private readonly IMemoryCache _cache;
        private readonly MemoryCacheEntryOptions _defaultCacheOptions;

        public CachingService(IMemoryCache cache)
        {
            _cache = cache;
            _defaultCacheOptions = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30),
                SlidingExpiration = TimeSpan.FromMinutes(10)
            };
        }

        public async Task<T> GetOrCreateAsync<T>(string cacheKey, Func<Task<T>> createItem, TimeSpan? expiration = null)
        {
            if (_cache.TryGetValue(cacheKey, out T cacheEntry))
                return cacheEntry;

            cacheEntry = await createItem();

            var options = expiration.HasValue
                ? new MemoryCacheEntryOptions().SetAbsoluteExpiration(expiration.Value)
                : _defaultCacheOptions;

            _cache.Set(cacheKey, cacheEntry, options);

            return cacheEntry;
        }

        public void Remove(string cacheKey)
        {
            _cache.Remove(cacheKey);
        }

        public bool TryGetValue<T>(string cacheKey, out T value)
        {
            return _cache.TryGetValue(cacheKey, out value);
        }

        public void Set<T>(string cacheKey, T value, TimeSpan? expiration = null)
        {
            var options = expiration.HasValue
                ? new MemoryCacheEntryOptions().SetAbsoluteExpiration(expiration.Value)
                : _defaultCacheOptions;

            _cache.Set(cacheKey, value, options);
        }
    }
}
