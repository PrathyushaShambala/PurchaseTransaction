using Microsoft.Extensions.Caching.Memory;
using PurchaseTransactions.Api.Exceptions;

namespace PurchaseTransactions.Api.Services;

public interface ITreasuryRatesService
{
    Task<TreasuryRate?> GetExchangeRateAsync(string currency, DateTime purchaseDate);
}

public class TreasuryRatesService : ITreasuryRatesService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<TreasuryRatesService> _logger;
    private readonly IMemoryCache _cache;
    private readonly string _baseUrl;

    public TreasuryRatesService(HttpClient httpClient, ILogger<TreasuryRatesService> logger, IMemoryCache cache, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _logger = logger;
        _cache = cache;
        _baseUrl = configuration["TreasuryApi:BaseUrl"] 
            ?? throw new InvalidOperationException("TreasuryApi:BaseUrl is not configured.");
    }

    public async Task<TreasuryRate?> GetExchangeRateAsync(string currency, DateTime purchaseDate)
    {
        var cacheKey = $"Rate_{currency}_{purchaseDate:yyyyMMdd}";

        if (_cache.TryGetValue(cacheKey, out TreasuryRate? cachedRate))
        {
            _logger.LogInformation("Returning cached exchange rate for {Currency}", currency);
            return cachedRate;
        }

        // Business Logic: The US Treasury API does not always have an exact rate for every specific date. 
        // To comply with reporting requirements, if an exact date is missing, we must find the closest 
        // available rate within the preceding 6 months.
        var sixMonthsAgo = purchaseDate.AddMonths(-6).ToString("yyyy-MM-dd");
        var targetDate = purchaseDate.ToString("yyyy-MM-dd");

        // The query searches between the 6-month window and the purchase date, sorting by date descending 
        // (latest first) to grab the rate closest to the purchase date.
        var url = $"{_baseUrl}?filter=currency:eq:{currency},effective_date:gte:{sixMonthsAgo},effective_date:lte:{targetDate}&sort=-effective_date";

        try
        {
            _logger.LogInformation("Fetching exchange rate for {Currency} on {PurchaseDate}", currency, purchaseDate);
            
            var response = await _httpClient.GetFromJsonAsync<TreasuryRateResponse>(url);

            if (response == null || response.Data.Count == 0)
            {
                _logger.LogWarning("Exchange rate not found for {Currency} within 6 months of {PurchaseDate}", currency, purchaseDate);
                throw new ExchangeRateNotFoundException(currency, purchaseDate);
            }

            var rate = response.Data.First();
            
            // Cache the result with size limit and 24h expiration
            var cacheEntryOptions = new MemoryCacheEntryOptions()
                .SetSize(1) // Each entry takes 1 unit of capacity
                .SetAbsoluteExpiration(TimeSpan.FromHours(24));

            _cache.Set(cacheKey, rate, cacheEntryOptions);

            _logger.LogInformation("Found and cached exchange rate {Rate} for {Currency}", 
                rate.GetExchangeRate(), currency);

            return rate;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Error calling Treasury API for {Currency}", currency);
            throw new ExternalServiceException("Treasury API", "Failed to retrieve exchange rates from the external service.", ex);
        }
    }
}
