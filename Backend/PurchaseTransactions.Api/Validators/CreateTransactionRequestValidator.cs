using FluentValidation;
using PurchaseTransactions.Api.DTOs;

namespace PurchaseTransactions.Api.Validators;

public class CreateTransactionRequestValidator : AbstractValidator<CreateTransactionRequest>
{
    public CreateTransactionRequestValidator()
    {
        RuleFor(x => x.Description)
            .NotEmpty()
            .MaximumLength(50);

        RuleFor(x => x.TransactionDate)
            .NotEmpty()
            .Must(date => date <= DateTime.UtcNow)
            .WithMessage("Transaction date cannot be in the future.");

        RuleFor(x => x.PurchaseAmountUsd)
            .GreaterThan(0)
            .Must(amount => amount == Math.Round(amount, 2))
            .WithMessage("Purchase amount must be a positive amount rounded to the nearest cent.");
    }
}
