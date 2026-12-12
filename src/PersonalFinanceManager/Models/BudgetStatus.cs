namespace PersonalFinanceManager.Models;

public class BudgetStatus
{
    public string Category { get; set; } = string.Empty;

    public decimal Limit { get; set; }

    public decimal Spent { get; set; }

    public decimal Remaining => Limit - Spent;

    public bool IsExceeded => Spent > Limit;
}
