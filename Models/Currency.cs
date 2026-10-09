using System.ComponentModel.DataAnnotations;

namespace FrankfurterProxyApi.Models;

public class Currency
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(3)]
    public string Symbol { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    public ICollection<ExchangeRate> BaseRates { get; set; } = new List<ExchangeRate>();
    public ICollection<ExchangeRate> TargetRates { get; set; } = new List<ExchangeRate>();
}