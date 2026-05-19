namespace PurchaseTransactions.Api.DTOs;

public record CreateTransactionRequest(
    string Description,
    DateTime TransactionDate,
    decimal PurchaseAmountUsd
);

public record TransactionResponse(
    Guid Id,
    string Description,
    DateTime TransactionDate,
    decimal PurchaseAmountUsd
);

public record ConvertedTransactionResponse(
    Guid Id,
    string Description,
    DateTime TransactionDate,
    decimal PurchaseAmountUsd,
    decimal ExchangeRate,
    decimal ConvertedAmount,
    string TargetCurrency
);
