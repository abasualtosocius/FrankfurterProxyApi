using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FrankfurterProxyApi.Models;

public class ExchangeRate
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(3)]
    public string BaseCurrency { get; set; } = string.Empty;

    [ForeignKey(nameof(BaseCurrency))]
    public Currency? BaseCurrencyNavigation { get; set; }

    [Required]
    [StringLength(3)]
    public string TargetCurrency { get; set; } = string.Empty;

    [ForeignKey(nameof(TargetCurrency))]
    public Currency? TargetCurrencyNavigation { get; set; }

    [Column(TypeName = "decimal(18, 6)")]
    public decimal Rate { get; set; }

    public DateTime Date { get; set; }
}