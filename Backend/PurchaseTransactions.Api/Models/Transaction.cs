using System.ComponentModel.DataAnnotations;

namespace PurchaseTransactions.Api.Models;

public class Transaction
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Description { get; set; } = string.Empty;

    [Required]
    public DateTime TransactionDate { get; set; }

    [Required]
    public decimal PurchaseAmountUsd { get; set; }
}
