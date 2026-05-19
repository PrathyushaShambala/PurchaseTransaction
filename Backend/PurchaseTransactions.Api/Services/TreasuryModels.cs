using System.Text.Json.Serialization;

namespace PurchaseTransactions.Api.Services;

public class TreasuryRate
{
    [JsonPropertyName("record_date")]
    public string RecordDate { get; set; } = string.Empty;

    [JsonPropertyName("country_currency_desc")]
    public string CountryCurrencyDesc { get; set; } = string.Empty;

    [JsonPropertyName("currency")]
    public string Currency { get; set; } = string.Empty;

    [JsonPropertyName("exchange_rate")]
    public string ExchangeRate { get; set; } = string.Empty;

    [JsonPropertyName("effective_date")]
    public string EffectiveDate { get; set; } = string.Empty;

    public decimal GetExchangeRate() => decimal.Parse(ExchangeRate);
    public DateTime GetEffectiveDate() => DateTime.Parse(EffectiveDate);
}

public class TreasuryRateResponse
{
    [JsonPropertyName("data")]
    public List<TreasuryRate> Data { get; set; } = new();
}
