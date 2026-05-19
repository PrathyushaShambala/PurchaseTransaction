import React, { useState } from 'react';
import type { CreateTransactionRequest } from '../types';
import styles from './TransactionForm.module.css';

interface Props {
    onSuccess: () => void;
    onSave: (transaction: CreateTransactionRequest) => Promise<void>;
}

export const TransactionForm: React.FC<Props> = ({ onSuccess, onSave }) => {
    const [description, setDescription] = useState('');
    const [date, setDate] = useState(new Date().toISOString().split('T')[0]);
    const [amount, setAmount] = useState('');
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState<string | null>(null);

    const handleSubmit = async (e: React.FormEvent) => {
        e.preventDefault();
        setLoading(true);
        setError(null);

        try {
            const numAmount = parseFloat(amount);
            if (isNaN(numAmount) || numAmount <= 0) {
                throw new Error('Please enter a valid positive amount.');
            }

            if (description.length > 50) {
                throw new Error('Description must not exceed 50 characters.');
            }

            await onSave({
                description,
                transactionDate: date,
                purchaseAmountUsd: numAmount
            });

            setDescription('');
            setAmount('');
            onSuccess();
        } catch (err: any) {
            setError(err.message || 'An error occurred while saving the transaction.');
        } finally {
            setLoading(false);
        }
    };

    return (
        <form className={styles.form} onSubmit={handleSubmit}>
            <h3>Add New Transaction</h3>
            <div className={styles.field}>
                <label htmlFor="description">Description (Max 50 chars)</label>
                <input
                    id="description"
                    type="text"
                    value={description}
                    onChange={(e) => setDescription(e.target.value)}
                    maxLength={50}
                    required
                />
            </div>
            <div className={styles.field}>
                <label htmlFor="date">Date</label>
                <input
                    id="date"
                    type="date"
                    value={date}
                    onChange={(e) => setDate(e.target.value)}
                    required
                />
            </div>
            <div className={styles.field}>
                <label htmlFor="amount">Amount (USD)</label>
                <input
                    id="amount"
                    type="number"
                    step="0.01"
                    value={amount}
                    onChange={(e) => setAmount(e.target.value)}
                    required
                />
            </div>
            {error && <div className={styles.error}>{error}</div>}
            <button type="submit" disabled={loading}>
                {loading ? 'Saving...' : 'Save Transaction'}
            </button>
        </form>
    );
};
