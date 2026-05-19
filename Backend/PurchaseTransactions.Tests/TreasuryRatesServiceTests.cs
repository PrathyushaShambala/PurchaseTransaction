using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using Moq.Protected;
using PurchaseTransactions.Api.Exceptions;
using PurchaseTransactions.Api.Services;

namespace PurchaseTransactions.Tests;

public class TreasuryRatesServiceTests
{
    private readonly Mock<ILogger<TreasuryRatesService>> _mockLogger = new();
    private readonly Mock<IMemoryCache> _mockCache = new();

    [Fact]
    public async Task GetExchangeRateAsync_ReturnsRate_WhenApiResponseIsValid()
    {
        // Arrange
        var mockHttpMessageHandler = new Mock<HttpMessageHandler>();
        var response = new TreasuryRateResponse
        {
            Data = new List<TreasuryRate>
            {
                new TreasuryRate { EffectiveDate = "2026-05-01", ExchangeRate = "0.92", Currency = "Euro" }
            }
        };

        mockHttpMessageHandler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = JsonContent.Create(response)
            });

        var httpClient = new HttpClient(mockHttpMessageHandler.Object);
        
        // Mock IConfiguration
        var mockConfig = new Mock<IConfiguration>();
        mockConfig.Setup(c => c["TreasuryApi:BaseUrl"]).Returns("https://api.test.gov");

        // Setup cache to return false for TryGetValue (simulate cache miss)
        object? outValue = null;
        _mockCache.Setup(m => m.TryGetValue(It.IsAny<object>(), out outValue)).Returns(false);
        _mockCache.Setup(m => m.CreateEntry(It.IsAny<object>())).Returns(Mock.Of<ICacheEntry>());

        var service = new TreasuryRatesService(httpClient, _mockLogger.Object, _mockCache.Object, mockConfig.Object);

        // Act
        var result = await service.GetExchangeRateAsync("Euro", new DateTime(2026, 5, 18));

        // Assert
        Assert.NotNull(result);
        Assert.Equal("0.92", result.ExchangeRate);
        Assert.Equal("2026-05-01", result.EffectiveDate);
    }

    [Fact]
    public async Task GetExchangeRateAsync_ThrowsExchangeRateNotFoundException_WhenNoDataFound()
    {
        // Arrange
        var mockHttpMessageHandler = new Mock<HttpMessageHandler>();
        var response = new TreasuryRateResponse { Data = new List<TreasuryRate>() };

        mockHttpMessageHandler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = JsonContent.Create(response)
            });

        var httpClient = new HttpClient(mockHttpMessageHandler.Object);

        // Mock IConfiguration
        var mockConfig = new Mock<IConfiguration>();
        mockConfig.Setup(c => c["TreasuryApi:BaseUrl"]).Returns("https://api.test.gov");

        // Setup cache to return false for TryGetValue (simulate cache miss)
        object? outValue = null;
        _mockCache.Setup(m => m.TryGetValue(It.IsAny<object>(), out outValue)).Returns(false);

        var service = new TreasuryRatesService(httpClient, _mockLogger.Object, _mockCache.Object, mockConfig.Object);

        // Act & Assert
        await Assert.ThrowsAsync<ExchangeRateNotFoundException>(() => 
            service.GetExchangeRateAsync("Euro", new DateTime(2026, 5, 18)));
    }
}
