import { render, screen, fireEvent } from '@testing-library/react';
import { TransactionForm } from '../components/TransactionForm';
import { describe, it, expect, vi } from 'vitest';

describe('TransactionForm', () => {
    it('calls onSave with correct data when submitted', async () => {
        const onSave = vi.fn().mockResolvedValue(undefined);
        const onSuccess = vi.fn();

        render(<TransactionForm onSave={onSave} onSuccess={onSuccess} />);

        fireEvent.change(screen.getByLabelText(/Description/i), { target: { value: 'Coffee' } });
        fireEvent.change(screen.getByLabelText(/Amount/i), { target: { value: '5.50' } });

        fireEvent.click(screen.getByText(/Save Transaction/i));

        expect(onSave).toHaveBeenCalledWith(expect.objectContaining({
            description: 'Coffee',
            purchaseAmountUsd: 5.50
        }));
    });

    it('shows error when amount is negative', async () => {
        const onSave = vi.fn();
        const onSuccess = vi.fn();

        render(<TransactionForm onSave={onSave} onSuccess={onSuccess} />);

        fireEvent.change(screen.getByLabelText(/Description/i), { target: { value: 'Coffee' } });
        fireEvent.change(screen.getByLabelText(/Amount/i), { target: { value: '-1.00' } });

        fireEvent.click(screen.getByText(/Save Transaction/i));

        expect(await screen.findByText(/Please enter a valid positive amount/i)).toBeInTheDocument();
        expect(onSave).not.toHaveBeenCalled();
    });
});
