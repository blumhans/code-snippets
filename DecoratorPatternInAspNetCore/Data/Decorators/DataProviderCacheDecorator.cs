using Microsoft.Extensions.Caching.Memory;

namespace Data.Decorators;

public class DataProviderCacheDecorator : IDataProvider
{
    private readonly IDataProvider _decoratee;
    private readonly IMemoryCache _memoryCache;

    public DataProviderCacheDecorator(IDataProvider decoratee, IMemoryCache memoryCache)
    {
        _decoratee = decoratee;
        _memoryCache = memoryCache;
    }


    public async Task<string> GetDataAsync()
    {
        string cacheKey = "DataProviderCacheDecorator:GetDataAsync";

        if (!_memoryCache.TryGetValue(cacheKey, out string content))
        {
            content = await _decoratee.GetDataAsync();

            var cacheEntryOptions = new MemoryCacheEntryOptions()
                .SetSlidingExpiration(TimeSpan.FromSeconds(10));

            _memoryCache.Set(cacheKey, content + " [From cache]", cacheEntryOptions);
        }

        return content;
    }
}
