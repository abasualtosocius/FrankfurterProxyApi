namespace FrankfurterProxyApi.Models.Dtos;

public record CreateRateDto(string BaseCurrency, string TargetCurrency, decimal Rate, DateTime Date);
public record UpdateRateDto(decimal Rate, DateTime Date);
public record UpdateBulkRatesDto(string TargetCurrency, decimal Rate, DateTime Date);
public record AverageRateResponseDto(string BaseCurrency, string TargetCurrency, DateTime StartDate, DateTime EndDate, decimal AverageRate);
public record MinMaxRateResponseDto(string BaseCurrency, string TargetCurrency, DateTime StartDate, DateTime EndDate, decimal MinRate, decimal MaxRate);