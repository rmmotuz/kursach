namespace PersonalFinanceManager.Models;

public class Budget
{
    public string Category { get; set; } = string.Empty;

    public decimal MonthlyLimit { get; set; }
}
