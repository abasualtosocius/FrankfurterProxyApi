using System.Globalization;
using System.Net.Http.Json;
using FrankfurterProxyApi.Models.Dtos;

namespace FrankfurterProxyApi.Services;

public class FrankfurterService : IFrankfurterService
{
    private readonly HttpClient _httpClient;

    public FrankfurterService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _httpClient.BaseAddress = new Uri("https://api.frankfurter.app/");
    }

    public async Task<FrankfurterResponseDto?> GetLatestRatesAsync(string baseCurrency = "EUR", string? symbols = null)
    {
        var url = $"latest?from={baseCurrency}" + (string.IsNullOrEmpty(symbols) ? "" : $"&to={symbols}");
        return await _httpClient.GetFromJsonAsync<FrankfurterResponseDto>(url);
    }

    public async Task<FrankfurterResponseDto?> GetHistoricalRatesAsync(DateTime date, string baseCurrency = "EUR", string? symbols = null)
    {
        var formattedDate = date.ToString("yyyy-MM-dd");
        var url = $"{formattedDate}?from={baseCurrency}" + (string.IsNullOrEmpty(symbols) ? "" : $"&to={symbols}");
        return await _httpClient.GetFromJsonAsync<FrankfurterResponseDto>(url);
    }

    public async Task<FrankfurterTimeSeriesResponseDto?> GetTimeSeriesRatesAsync(DateTime startDate, DateTime endDate, string baseCurrency = "EUR", string? symbols = null)
    {
        var start = startDate.ToString("yyyy-MM-dd");
        var end = endDate.ToString("yyyy-MM-dd");
        var url = $"{start}..{end}?from={baseCurrency}" + (string.IsNullOrEmpty(symbols) ? "" : $"&to={symbols}");
        return await _httpClient.GetFromJsonAsync<FrankfurterTimeSeriesResponseDto>(url);
    }

    public async Task<FrankfurterResponseDto?> GetConversionAsync(decimal amount, string fromCurrency, string toCurrency, DateTime? date = null)
    {
        var endpoint = date.HasValue ? date.Value.ToString("yyyy-MM-dd") : "latest";
        var amountText = amount.ToString(CultureInfo.InvariantCulture);
        var url = $"{endpoint}?from={fromCurrency}&to={toCurrency}&amount={amountText}";
        return await _httpClient.GetFromJsonAsync<FrankfurterResponseDto>(url);
    }

    public async Task<Dictionary<string, string>?> GetCurrenciesAsync()
    {
        return await _httpClient.GetFromJsonAsync<Dictionary<string, string>>("currencies");
    }
}