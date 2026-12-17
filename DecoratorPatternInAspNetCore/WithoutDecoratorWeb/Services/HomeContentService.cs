using Data;
using Microsoft.Extensions.Caching.Memory;

namespace WithoutDecoratorWeb.Services;

public class HomeContentService : IHomeContentService
{
    private readonly IDataProvider _dataProvider;
    private readonly IMemoryCache _memoryCache;

    public HomeContentService(IDataProvider dataProvider, IMemoryCache memoryCache)
    {
        _dataProvider = dataProvider;
        _memoryCache = memoryCache;
    }

    public async Task<string> GetContentAsync()
    {
        string cacheKey = "HomeContentService:GetContentAsync";

        if (!_memoryCache.TryGetValue(cacheKey, out string content))
        {
            content = await _dataProvider.GetDataAsync(); 

            var cacheEntryOptions = new MemoryCacheEntryOptions()
                .SetSlidingExpiration(TimeSpan.FromSeconds(5));

            _memoryCache.Set(cacheKey, content + " [From cache]", cacheEntryOptions);
        }

        return content;
    }
}
