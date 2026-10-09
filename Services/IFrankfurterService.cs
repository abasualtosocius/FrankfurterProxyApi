using FrankfurterProxyApi.Models.Dtos;

namespace FrankfurterProxyApi.Services;

public interface IFrankfurterService
{
    Task<FrankfurterResponseDto?> GetLatestRatesAsync(string baseCurrency = "EUR", string? symbols = null);
    Task<FrankfurterResponseDto?> GetHistoricalRatesAsync(DateTime date, string baseCurrency = "EUR", string? symbols = null);
    Task<FrankfurterTimeSeriesResponseDto?> GetTimeSeriesRatesAsync(DateTime startDate, DateTime endDate, string baseCurrency = "EUR", string? symbols = null);
    Task<FrankfurterResponseDto?> GetConversionAsync(decimal amount, string fromCurrency, string toCurrency, DateTime? date = null);
    Task<Dictionary<string, string>?> GetCurrenciesAsync();
}