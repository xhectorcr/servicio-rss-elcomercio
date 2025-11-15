using CodeHollow.FeedReader;
using Microsoft.Extensions.Caching.Memory;

public class RssService
{
    private readonly string _rssUrl;
    private readonly int _cacheSeconds;
    private readonly IMemoryCache _cache;

    public RssService(IConfiguration config, IMemoryCache cache)
    {
        _rssUrl = config["RssUrl"]!;
        _cacheSeconds = int.Parse(config["CacheSeconds"]!);
        _cache = cache;
    }

    public async Task<List<object>> GetFeedAsync()
    {
        if (_cache.TryGetValue("feed", out List<object>? cached))
            return cached!;

        var feed = await FeedReader.ReadAsync(_rssUrl);

        var items = feed.Items.Select(item => new
        {
            title = item.Title,
            link = item.Link,
            published = item.PublishingDate,
            summary = item.Description
        }).ToList<object>();

        _cache.Set("feed", items, TimeSpan.FromSeconds(_cacheSeconds));

        return items;
    }
}
