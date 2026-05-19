namespace PurchaseTransactions.Api.Exceptions;

public class ExchangeRateNotFoundException : Exception
{
    public ExchangeRateNotFoundException(string currency, DateTime date)
        : base($"Exchange rate not found for currency '{currency}' on or within 6 months prior to {date:yyyy-MM-dd}.")
    {
    }
}
