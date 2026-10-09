using FrankfurterProxyApi.Data;
using FrankfurterProxyApi.Models;
using FrankfurterProxyApi.Models.Dtos;
using FrankfurterProxyApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FrankfurterProxyApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RatesController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IFrankfurterService _frankfurterService;

    public RatesController(ApplicationDbContext context, IFrankfurterService frankfurterService)
    {
        _context = context;
        _frankfurterService = frankfurterService;
    }

    #region Frankfurter Proxy & Sincronización

    [HttpPost("sync/currencies")]
    [Authorize]
    public async Task<IActionResult> SyncCurrencies()
    {
        var currenciesMap = await _frankfurterService.GetCurrenciesAsync();
        if (currenciesMap == null) return BadRequest("No se pudieron obtener las monedas de Frankfurter.");

        foreach (var (symbol, name) in currenciesMap)
        {
            if (!await _context.Currencies.AnyAsync(c => c.Symbol == symbol))
            {
                _context.Currencies.Add(new Currency { Symbol = symbol, Name = name });
            }
        }

        await _context.SaveChangesAsync();
        return Ok(new { message = "Monedas sincronizadas correctamente." });
    }

    [HttpPost("sync/latest")]
    [Authorize]
    public async Task<IActionResult> SyncLatestRates([FromQuery] string baseCurrency = "EUR")
    {
        var data = await _frankfurterService.GetLatestRatesAsync(baseCurrency);
        if (data == null) return BadRequest("Error al consultar Frankfurter API.");

        await EnsureCurrenciesExistAsync(data.Base, data.Rates.Keys);
        var rateDate = DateTime.Parse(data.Date);

        foreach (var (target, rate) in data.Rates)
        {
            var exists = await _context.ExchangeRates.AnyAsync(r =>
                r.BaseCurrency == data.Base && r.TargetCurrency == target && r.Date == rateDate);

            if (!exists)
            {
                _context.ExchangeRates.Add(new ExchangeRate
                {
                    BaseCurrency = data.Base,
                    TargetCurrency = target,
                    Rate = rate,
                    Date = rateDate
                });
            }
        }

        await _context.SaveChangesAsync();
        return Ok(new { message = "Tasas recientes almacenadas exitosamente." });
    }

    [HttpPost("sync/historical")]
    [Authorize]
    public async Task<IActionResult> SyncHistoricalRates([FromQuery] DateTime date, [FromQuery] string baseCurrency = "EUR")
    {
        var data = await _frankfurterService.GetHistoricalRatesAsync(date, baseCurrency);
        if (data == null) return BadRequest("Error al consultar Frankfurter API histórica.");

        await EnsureCurrenciesExistAsync(data.Base, data.Rates.Keys);
        var rateDate = DateTime.Parse(data.Date);

        foreach (var (target, rate) in data.Rates)
        {
            var exists = await _context.ExchangeRates.AnyAsync(r =>
                r.BaseCurrency == data.Base && r.TargetCurrency == target && r.Date == rateDate);

            if (!exists)
            {
                _context.ExchangeRates.Add(new ExchangeRate
                {
                    BaseCurrency = data.Base,
                    TargetCurrency = target,
                    Rate = rate,
                    Date = rateDate
                });
            }
        }

        await _context.SaveChangesAsync();
        return Ok(new { message = $"Tasas históricas para {date:yyyy-MM-dd} almacenadas exitosamente." });
    }

    [HttpPost("sync/timeseries")]
    [Authorize]
    public async Task<IActionResult> SyncTimeSeriesRates(
        [FromQuery] DateTime startDate,
        [FromQuery] DateTime endDate,
        [FromQuery] string baseCurrency = "EUR")
    {
        var data = await _frankfurterService.GetTimeSeriesRatesAsync(startDate, endDate, baseCurrency);
        if (data == null) return BadRequest("Error al consultar la serie temporal de Frankfurter.");

        await EnsureCurrenciesExistAsync(data.Base, data.Rates.Values.SelectMany(rates => rates.Keys));

        foreach (var rateEntry in data.Rates)
        {
            var currentDate = DateTime.Parse(rateEntry.Key);
            foreach (var (target, rate) in rateEntry.Value)
            {
                var exists = await _context.ExchangeRates.AnyAsync(r =>
                    r.BaseCurrency == data.Base && r.TargetCurrency == target && r.Date == currentDate);

                if (!exists)
                {
                    _context.ExchangeRates.Add(new ExchangeRate
                    {
                        BaseCurrency = data.Base,
                        TargetCurrency = target,
                        Rate = rate,
                        Date = currentDate
                    });
                }
            }
        }

        await _context.SaveChangesAsync();
        return Ok(new { message = "Serie temporal almacenada exitosamente." });
    }

    [HttpGet("convert")]
    public async Task<IActionResult> ConvertRate(
        [FromQuery] string from,
        [FromQuery] string to,
        [FromQuery] decimal amount = 1m,
        [FromQuery] DateTime? date = null)
    {
        if (string.IsNullOrWhiteSpace(from) || string.IsNullOrWhiteSpace(to))
            return BadRequest("Los parámetros from y to son obligatorios.");

        var result = await _frankfurterService.GetConversionAsync(amount, from, to, date);
        if (result == null) return BadRequest("No se pudo realizar la conversión.");

        return Ok(new
        {
            amount,
            from,
            to,
            date = date ?? DateTime.Parse(result.Date),
            converted = result.Rates.FirstOrDefault().Value,
            rate = result.Rates.FirstOrDefault().Value / amount
        });
    }

    private async Task EnsureCurrenciesExistAsync(string baseCurrency, IEnumerable<string> targetCurrencies)
    {
        var symbols = targetCurrencies
            .Append(baseCurrency)
            .Select(symbol => symbol.ToUpperInvariant())
            .Distinct()
            .ToArray();

        var existingSymbols = await _context.Currencies
            .Where(currency => symbols.Contains(currency.Symbol))
            .Select(currency => currency.Symbol)
            .ToListAsync();
        var existingSet = existingSymbols.ToHashSet(StringComparer.OrdinalIgnoreCase);
        var currencyNames = await _frankfurterService.GetCurrenciesAsync() ?? new Dictionary<string, string>();

        foreach (var symbol in symbols)
        {
            if (existingSet.Contains(symbol))
            {
                continue;
            }

            var name = currencyNames.TryGetValue(symbol, out var currencyName) ? currencyName : symbol;
            _context.Currencies.Add(new Currency { Symbol = symbol, Name = name });
        }

        await _context.SaveChangesAsync();
    }

    #endregion

    #region CRUD Endpoints

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ExchangeRate>>> GetAll()
    {
        return await _context.ExchangeRates.AsNoTracking().ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ExchangeRate>> GetById(int id)
    {
        var rate = await _context.ExchangeRates.FindAsync(id);
        return rate == null ? NotFound() : rate;
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<ExchangeRate>> Create([FromBody] CreateRateDto dto)
    {
        await EnsureCurrenciesExistAsync(dto.BaseCurrency, new[] { dto.TargetCurrency });

        var rate = new ExchangeRate
        {
            BaseCurrency = dto.BaseCurrency,
            TargetCurrency = dto.TargetCurrency,
            Rate = dto.Rate,
            Date = dto.Date
        };

        _context.ExchangeRates.Add(rate);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = rate.Id }, rate);
    }

    [HttpPut("{id:int}")]
    [Authorize]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateRateDto dto)
    {
        var rate = await _context.ExchangeRates.FindAsync(id);
        if (rate == null) return NotFound();

        rate.Rate = dto.Rate;
        rate.Date = dto.Date;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize]
    public async Task<IActionResult> Delete(int id)
    {
        var rate = await _context.ExchangeRates.FindAsync(id);
        if (rate == null) return NotFound();

        _context.ExchangeRates.Remove(rate);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpGet("currency/{baseCurrency}")]
    public async Task<ActionResult<IEnumerable<ExchangeRate>>> GetByBaseCurrency(string baseCurrency)
    {
        var rates = await _context.ExchangeRates
            .Where(r => r.BaseCurrency.ToUpper() == baseCurrency.ToUpper())
            .AsNoTracking()
            .ToListAsync();

        return Ok(rates);
    }

    [HttpPut("currency/{baseCurrency}")]
    [Authorize]
    public async Task<IActionResult> UpdateByBaseCurrency(string baseCurrency, [FromBody] List<UpdateBulkRatesDto> dtos)
    {
        var existingRates = await _context.ExchangeRates
            .Where(r => r.BaseCurrency.ToUpper() == baseCurrency.ToUpper())
            .ToListAsync();

        foreach (var dto in dtos)
        {
            var match = existingRates.FirstOrDefault(r => r.TargetCurrency == dto.TargetCurrency && r.Date.Date == dto.Date.Date);
            if (match != null)
            {
                match.Rate = dto.Rate;
            }
        }

        await _context.SaveChangesAsync();
        return Ok(new { message = $"Tasas para base {baseCurrency} actualizadas." });
    }

    [HttpDelete("currency/{baseCurrency}")]
    [Authorize]
    public async Task<IActionResult> DeleteByBaseCurrency(string baseCurrency)
    {
        var rates = await _context.ExchangeRates
            .Where(r => r.BaseCurrency.ToUpper() == baseCurrency.ToUpper())
            .ToListAsync();

        if (!rates.Any()) return NotFound();

        _context.ExchangeRates.RemoveRange(rates);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    #endregion

    #region Transformaciones y Análisis de Datos

    [HttpGet("average")]
    public async Task<ActionResult<AverageRateResponseDto>> GetAverage(
        [FromQuery] string baseCurrency,
        [FromQuery] string targetCurrency,
        [FromQuery] DateTime start,
        [FromQuery] DateTime end)
    {
        var query = _context.ExchangeRates
            .Where(r => r.BaseCurrency.ToUpper() == baseCurrency.ToUpper() &&
                        r.TargetCurrency.ToUpper() == targetCurrency.ToUpper() &&
                        r.Date >= start && r.Date <= end);

        if (!await query.AnyAsync())
            return NotFound("No se encontraron tasas para el rango especificado.");

        var avg = await query.AverageAsync(r => r.Rate);

        return Ok(new AverageRateResponseDto(baseCurrency, targetCurrency, start, end, Math.Round(avg, 6)));
    }

    [HttpGet("minmax")]
    public async Task<ActionResult<MinMaxRateResponseDto>> GetMinMax(
        [FromQuery] string baseCurrency,
        [FromQuery] string targetCurrency,
        [FromQuery] DateTime start,
        [FromQuery] DateTime end)
    {
        var rates = await _context.ExchangeRates
            .Where(r => r.BaseCurrency.ToUpper() == baseCurrency.ToUpper() &&
                        r.TargetCurrency.ToUpper() == targetCurrency.ToUpper() &&
                        r.Date >= start && r.Date <= end)
            .Select(r => r.Rate)
            .ToListAsync();

        if (!rates.Any())
            return NotFound("No se encontraron tasas para el rango especificado.");

        return Ok(new MinMaxRateResponseDto(
            baseCurrency,
            targetCurrency,
            start,
            end,
            rates.Min(),
            rates.Max()
        ));
    }

    #endregion
}