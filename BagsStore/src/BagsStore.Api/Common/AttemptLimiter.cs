using Microsoft.Extensions.Caching.Memory;
namespace BagsStore.Api.Common;

/// <summary>
/// Per-key attempt counter (e.g. per tracking code) to complement the per-IP rate limiter.
/// In-memory: fine for one instance. Move to Redis/Postgres when you run several.
/// </summary>

public sealed class AttemptLimiter(IMemoryCache cache)
{
    private sealed class Counter { public int Count; }

    public bool TryAcquire(string key, int limit, TimeSpan window)
    {
        var counter = cache.GetOrCreate(key, entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = window;
            return new Counter();
        })!;
        return Interlocked.Increment(ref counter.Count) <= limit;
    }
}