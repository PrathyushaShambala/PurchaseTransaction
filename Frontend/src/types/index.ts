export interface Transaction {
    id: string;
    description: string;
    transactionDate: string;
    purchaseAmountUsd: number;
}

export interface CreateTransactionRequest {
    description: string;
    transactionDate: string;
    purchaseAmountUsd: number;
}

export interface ConvertedTransaction extends Transaction {
    exchangeRate: number;
    convertedAmount: number;
    targetCurrency: string;
}
