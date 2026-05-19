import React, { useState } from 'react';
import type { Transaction, ConvertedTransaction } from '../types';
import styles from './TransactionList.module.css';

interface Props {
    transactions: Transaction[];
    onConvert: (id: string, currency: string) => Promise<ConvertedTransaction>;
}

export const TransactionList: React.FC<Props> = ({ transactions, onConvert }) => {
    const [conversionResults, setConversionResults] = useState<{ [key: string]: ConvertedTransaction }>({});
    const [targetCurrencies, setTargetCurrencies] = useState<{ [key: string]: string }>({});
    const [loading, setLoading] = useState<{ [key: string]: boolean }>({});
    const [errors, setErrors] = useState<{ [key: string]: string }>({});

    const handleConvert = async (id: string) => {
        const currency = targetCurrencies[id];
        if (!currency) return;

        setLoading(prev => ({ ...prev, [id]: true }));
        setErrors(prev => ({ ...prev, [id]: '' }));

        try {
            const result = await onConvert(id, currency);
            setConversionResults(prev => ({ ...prev, [id]: result }));
        } catch (err: any) {
            const detail = err.response?.data?.detail;
            const msg = detail || err.response?.data || 'Failed to convert.';
            setErrors(prev => ({ ...prev, [id]: typeof msg === 'string' ? msg : 'An error occurred.' }));
        } finally {
            setLoading(prev => ({ ...prev, [id]: false }));
        }
    };

    return (
        <div className={styles.container}>
            <h3>Stored Transactions</h3>
            {transactions.length === 0 ? (
                <p>No transactions found.</p>
            ) : (
                <table className={styles.table}>
                    <thead>
                        <tr>
                            <th>ID</th>
                            <th>Description</th>
                            <th>Date</th>
                            <th>Amount (USD)</th>
                            <th>Conversion</th>
                        </tr>
                    </thead>
                    <tbody>
                        {transactions.map(t => (
                            <tr key={t.id}>
                                <td>{t.id.substring(0, 8)}...</td>
                                <td>{t.description}</td>
                                <td>{new Date(t.transactionDate).toLocaleDateString()}</td>
                                <td>${t.purchaseAmountUsd.toFixed(2)}</td>
                                <td>
                                    <div className={styles.convertBox}>
                                        <input
                                            type="text"
                                            placeholder="Currency (e.g. Euro)"
                                            value={targetCurrencies[t.id] || ''}
                                            onChange={(e) => setTargetCurrencies(prev => ({ ...prev, [t.id]: e.target.value }))}
                                        />
                                        <button 
                                            onClick={() => handleConvert(t.id)}
                                            disabled={loading[t.id] || !targetCurrencies[t.id]}
                                        >
                                            {loading[t.id] ? '...' : 'Convert'}
                                        </button>
                                    </div>
                                    {errors[t.id] && <div className={styles.rowError}>{errors[t.id]}</div>}
                                    {conversionResults[t.id] && (
                                        <div className={styles.result}>
                                            <strong>Rate:</strong> {conversionResults[t.id].exchangeRate.toFixed(4)}<br/>
                                            <strong>Amount:</strong> {conversionResults[t.id].convertedAmount.toFixed(2)} {conversionResults[t.id].targetCurrency}
                                        </div>
                                    )}
                                </td>
                            </tr>
                        ))}
                    </tbody>
                </table>
            )}
        </div>
    );
};
