using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Caching.Memory;

namespace PurchaseTransactions.Api.Filters;

public class IdempotencyFilter : IAsyncActionFilter
{
    private readonly IMemoryCache _cache;
    private const string IdempotencyHeaderName = "Idempotency-Key";

    public IdempotencyFilter(IMemoryCache cache)
    {
        _cache = cache;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        if (!context.HttpContext.Request.Headers.TryGetValue(IdempotencyHeaderName, out var idempotencyKey) || 
            string.IsNullOrEmpty(idempotencyKey))
        {
            await next();
            return;
        }

        var cacheKey = $"Idempotency_{idempotencyKey}";

        if (_cache.TryGetValue(cacheKey, out IActionResult? cachedResult))
        {
            context.Result = cachedResult;
            return;
        }

        var executedContext = await next();

        if (executedContext.Result != null && (executedContext.HttpContext.Response.StatusCode >= 200 && executedContext.HttpContext.Response.StatusCode < 300))
        {
            _cache.Set(cacheKey, executedContext.Result, TimeSpan.FromHours(24));
        }
    }
}
