using PersonalFinanceManager.Enums;

namespace PersonalFinanceManager.Models;

public class FinancialTransaction
{
    public int Id { get; set; }

    public TransactionType Type { get; set; }

    public decimal Amount { get; set; }

    public string Category { get; set; } = string.Empty;

    public string Subcategory { get; set; } = string.Empty;

    public DateTime Date { get; set; }

    public PaymentMethod PaymentMethod { get; set; }

    public string Comment { get; set; } = string.Empty;
}
