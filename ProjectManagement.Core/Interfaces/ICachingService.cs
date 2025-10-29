using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectManagement.Core.Interfaces
{
    public interface ICachingService
    {
        Task<T> GetOrCreateAsync<T>(string cacheKey, Func<Task<T>> createItem, TimeSpan? expiration = null);
        void Remove(string cacheKey);
        bool TryGetValue<T>(string cacheKey, out T value);
        void Set<T>(string cacheKey, T value, TimeSpan? expiration = null);
    }
}
