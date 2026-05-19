using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using PurchaseTransactions.Api.Controllers;
using PurchaseTransactions.Api.Data;
using PurchaseTransactions.Api.DTOs;
using PurchaseTransactions.Api.Exceptions;
using PurchaseTransactions.Api.Models;
using PurchaseTransactions.Api.Services;

namespace PurchaseTransactions.Tests;

public class TransactionsControllerTests
{
    private readonly DbContextOptions<AppDbContext> _dbOptions;
    private readonly Mock<ILogger<TransactionsController>> _mockLogger = new();

    public TransactionsControllerTests()
    {
        _dbOptions = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
    }

    [Fact]
    public async Task CreateTransaction_SavesToDatabase()
    {
        // Arrange
        using var context = new AppDbContext(_dbOptions);
        var mockRatesService = new Mock<ITreasuryRatesService>();
        var controller = new TransactionsController(context, mockRatesService.Object, _mockLogger.Object);
        var request = new CreateTransactionRequest("Test Purchase", DateTime.UtcNow, 100.50m);

        // Act
        var result = await controller.CreateTransaction(request);

        // Assert
        var createdAtActionResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        var response = Assert.IsType<TransactionResponse>(createdAtActionResult.Value);
        Assert.Equal("Test Purchase", response.Description);
        Assert.Equal(100.50m, response.PurchaseAmountUsd);
        Assert.Equal(1, await context.Transactions.CountAsync());
    }

    [Fact]
    public async Task GetConvertedTransaction_ReturnsCorrectAmount()
    {
        // Arrange
        var transactionId = Guid.NewGuid();
        var purchaseDate = new DateTime(2026, 5, 1);
        var transaction = new Transaction
        {
            Id = transactionId,
            Description = "Test Purchase",
            TransactionDate = purchaseDate,
            PurchaseAmountUsd = 100.00m
        };

        using var context = new AppDbContext(_dbOptions);
        context.Transactions.Add(transaction);
        await context.SaveChangesAsync();

        var mockRatesService = new Mock<ITreasuryRatesService>();
        mockRatesService.Setup(s => s.GetExchangeRateAsync("Euro", purchaseDate))
            .ReturnsAsync(new TreasuryRate { ExchangeRate = "0.9255", EffectiveDate = "2026-05-01", Currency = "Euro" });

        var controller = new TransactionsController(context, mockRatesService.Object, _mockLogger.Object);

        // Act
        var result = await controller.GetConvertedTransaction(transactionId, "Euro");

        // Assert
        var response = Assert.IsType<ConvertedTransactionResponse>(result.Value);
        Assert.Equal(0.9255m, response.ExchangeRate);
        Assert.Equal(92.55m, response.ConvertedAmount); // 100 * 0.9255 = 92.55
        Assert.Equal("Euro", response.TargetCurrency);
    }

    [Fact]
    public async Task GetConvertedTransaction_ThrowsExchangeRateNotFoundException_WhenNoRateFound()
    {
        // Arrange
        var transactionId = Guid.NewGuid();
        var purchaseDate = new DateTime(2026, 5, 1);
        var transaction = new Transaction
        {
            Id = transactionId,
            Description = "Test Purchase",
            TransactionDate = purchaseDate,
            PurchaseAmountUsd = 100.00m
        };

        using var context = new AppDbContext(_dbOptions);
        context.Transactions.Add(transaction);
        await context.SaveChangesAsync();

        var mockRatesService = new Mock<ITreasuryRatesService>();
        mockRatesService.Setup(s => s.GetExchangeRateAsync("Euro", purchaseDate))
            .ThrowsAsync(new ExchangeRateNotFoundException("Euro", purchaseDate));

        var controller = new TransactionsController(context, mockRatesService.Object, _mockLogger.Object);

        // Act & Assert
        await Assert.ThrowsAsync<ExchangeRateNotFoundException>(() => 
            controller.GetConvertedTransaction(transactionId, "Euro"));
    }
}
