using PersonalFinanceManager.Utilities;

namespace PersonalFinanceManager.Models;

public class StatisticsSummary
{
    public DateRange Period { get; set; }

    public decimal TotalIncome { get; set; }

    public decimal TotalExpense { get; set; }

    public decimal Balance => TotalIncome - TotalExpense;

    public int TransactionCount { get; set; }

    public Dictionary<string, decimal> IncomeByCategory { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    public Dictionary<string, decimal> ExpenseByCategory { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}
