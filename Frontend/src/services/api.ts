import axios from 'axios';
import type { Transaction, CreateTransactionRequest, ConvertedTransaction } from '../types';

const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || 'https://localhost:7257/api';

const api = axios.create({
    baseURL: API_BASE_URL,
});

export const transactionService = {
    getAll: async () => {
        const response = await api.get<Transaction[]>('/transactions');
        return response.data;
    },
    getById: async (id: string) => {
        const response = await api.get<Transaction>(`/transactions/${id}`);
        return response.data;
    },
    create: async (transaction: CreateTransactionRequest) => {
        const response = await api.post<Transaction>('/transactions', transaction);
        return response.data;
    },
    convert: async (id: string, currency: string) => {
        const response = await api.get<ConvertedTransaction>(`/transactions/${id}/convert?currency=${currency}`);
        return response.data;
    }
};
