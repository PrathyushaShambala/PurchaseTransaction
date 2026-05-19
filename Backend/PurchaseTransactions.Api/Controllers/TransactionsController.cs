using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PurchaseTransactions.Api.Data;
using PurchaseTransactions.Api.DTOs;
using PurchaseTransactions.Api.Filters;
using PurchaseTransactions.Api.Models;
using PurchaseTransactions.Api.Services;

namespace PurchaseTransactions.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TransactionsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ITreasuryRatesService _ratesService;
    private readonly ILogger<TransactionsController> _logger;

    public TransactionsController(AppDbContext context, ITreasuryRatesService ratesService, ILogger<TransactionsController> logger)
    {
        _context = context;
        _ratesService = ratesService;
        _logger = logger;
    }

    [HttpPost]
    [ServiceFilter(typeof(IdempotencyFilter))]
    public async Task<ActionResult<TransactionResponse>> CreateTransaction(CreateTransactionRequest request)
    {
        _logger.LogInformation("Creating transaction: {Description}, Amount: {Amount}", request.Description, request.PurchaseAmountUsd);

        var transaction = new Transaction
        {
            Id = Guid.NewGuid(),
            Description = request.Description,
            TransactionDate = request.TransactionDate,
            PurchaseAmountUsd = Math.Round(request.PurchaseAmountUsd, 2)
        };

        _context.Transactions.Add(transaction);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Successfully created transaction {TransactionId}", transaction.Id);

        return CreatedAtAction(nameof(GetTransaction), new { id = transaction.Id }, new TransactionResponse(
            transaction.Id,
            transaction.Description,
            transaction.TransactionDate,
            transaction.PurchaseAmountUsd
        ));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TransactionResponse>> GetTransaction(Guid id)
    {
        var transaction = await _context.Transactions.FindAsync(id);

        if (transaction == null)
        {
            return NotFound();
        }

        return new TransactionResponse(
            transaction.Id,
            transaction.Description,
            transaction.TransactionDate,
            transaction.PurchaseAmountUsd
        );
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TransactionResponse>>> GetTransactions()
    {
        var transactions = await _context.Transactions
            .OrderByDescending(t => t.TransactionDate)
            .Select(t => new TransactionResponse(
                t.Id,
                t.Description,
                t.TransactionDate,
                t.PurchaseAmountUsd
            ))
            .ToListAsync();

        return transactions;
    }

    [HttpGet("{id}/convert")]
    public async Task<ActionResult<ConvertedTransactionResponse>> GetConvertedTransaction(Guid id, [FromQuery] string currency)
    {
        using var _ = _logger.BeginScope(new Dictionary<string, object> { ["TransactionId"] = id });

        var transaction = await _context.Transactions.FindAsync(id);

        if (transaction == null)
        {
            _logger.LogWarning("Transaction {TransactionId} not found for conversion", id);
            return NotFound();
        }

        _logger.LogInformation("Converting transaction {TransactionId} to {Currency}", id, currency);

        var rateInfo = await _ratesService.GetExchangeRateAsync(currency, transaction.TransactionDate);

        // rateInfo will not be null here because GetExchangeRateAsync throws if not found
        var exchangeRate = rateInfo!.GetExchangeRate();
        var convertedAmount = Math.Round(transaction.PurchaseAmountUsd * exchangeRate, 2);

        return new ConvertedTransactionResponse(
            transaction.Id,
            transaction.Description,
            transaction.TransactionDate,
            transaction.PurchaseAmountUsd,
            exchangeRate,
            convertedAmount,
            currency
        );
    }
}
