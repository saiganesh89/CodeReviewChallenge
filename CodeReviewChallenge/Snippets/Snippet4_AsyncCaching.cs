using CodeReviewChallenge.Models;

namespace CodeReviewChallenge.Snippets;

// ============================================================================
// SNIPPET 4: Async/Await and Caching
// ============================================================================
// Context: This caching service stores tenant configuration in memory.
// Support reports that the application hangs under heavy load and
// occasionally returns stale data even after cache invalidation is called.
//
// Task: Identify ALL deadlock risks, thread-safety issues, async anti-
//       patterns, and cache correctness problems.
// ============================================================================

public class TenantConfigCache
{
    private static Dictionary<string, CacheEntry> _cache = new Dictionary<string, CacheEntry>();
    private readonly IConfigRepository _repository;
    private readonly TimeSpan _cacheDuration = TimeSpan.FromMinutes(30);

    public TenantConfigCache(IConfigRepository repository)
    {
        _repository = repository;
    }

    public TenantConfig GetConfig(string tenantId)
    {
        if (_cache.ContainsKey(tenantId))
        {
            var entry = _cache[tenantId];
            if (entry.ExpiresAt > DateTime.Now)
            {
                return entry.Value;
            }
        }

        var config = _repository.GetConfigAsync(tenantId).Result;

        _cache[tenantId] = new CacheEntry
        {
            Value = config,
            ExpiresAt = DateTime.Now.Add(_cacheDuration)
        };

        return config;
    }

    public async Task RefreshConfigAsync(string tenantId)
    {
        var config = await _repository.GetConfigAsync(tenantId);
        _cache[tenantId] = new CacheEntry
        {
            Value = config,
            ExpiresAt = DateTime.Now.Add(_cacheDuration)
        };
    }

    public void InvalidateAll()
    {
        _cache = new Dictionary<string, CacheEntry>();
    }

    public async Task<List<TenantConfig>> GetAllConfigsAsync(List<string> tenantIds)
    {
        var results = new List<TenantConfig>();

        foreach (var tenantId in tenantIds)
        {
            var config = await _repository.GetConfigAsync(tenantId);
            results.Add(config);
        }

        return results;
    }

    private class CacheEntry
    {
        public TenantConfig Value { get; set; } = null!;
        public DateTime ExpiresAt { get; set; }
    }
}
