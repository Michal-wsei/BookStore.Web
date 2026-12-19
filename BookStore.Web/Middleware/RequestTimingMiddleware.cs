using System.Collections.Concurrent;
using System.Diagnostics;

namespace BookStore.Web.Middleware;

public class RequestStats
{
    private long _total;
    private readonly ConcurrentDictionary<string, long> _byPath = new();

    public long Total => Interlocked.Read(ref _total);

    public long Hit(string path)
    {
        _byPath.AddOrUpdate(path, 1, (_, count) => count + 1);
        return Interlocked.Increment(ref _total);
    }

    public IEnumerable<KeyValuePair<string, long>> TopPaths(int count) =>
        _byPath.OrderByDescending(x => x.Value).Take(count);
}

public class RequestTimingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestTimingMiddleware> _log;

    public RequestTimingMiddleware(RequestDelegate next, ILogger<RequestTimingMiddleware> log)
    {
        _next = next;
        _log = log;
    }

    public async Task InvokeAsync(HttpContext ctx, RequestStats stats)
    {
        // Short-circuit: blokuje /blokada bez wywołania dalszego potoku
        if (ctx.Request.Path.StartsWithSegments("/blokada"))
        {
            ctx.Response.StatusCode = 403;
            return;
        }

        var sw = Stopwatch.StartNew();
        var n = stats.Hit(ctx.Request.Path.ToString());

        ctx.Response.OnStarting(() =>
        {
            ctx.Response.Headers["X-Elapsed-Ms"] = sw.ElapsedMilliseconds.ToString();
            ctx.Response.Headers["X-Request-Count"] = n.ToString();
            return Task.CompletedTask;
        });

        await _next(ctx);

        _log.LogInformation("{Method} {Path} -> {Status} w {Ms} ms",
            ctx.Request.Method, ctx.Request.Path, ctx.Response.StatusCode, sw.ElapsedMilliseconds);
    }
}