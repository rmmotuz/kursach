using PersonalFinanceManager.Enums;
using PersonalFinanceManager.Models;
using PersonalFinanceManager.Utilities;

namespace PersonalFinanceManager.Services;

public class StatisticsService
{
    private readonly TransactionService _transactionService;

    public StatisticsService(TransactionService transactionService)
    {
        _transactionService = transactionService;
    }

    public StatisticsSummary Calculate(DateRange period)
    {
        var conditions = new List<Predicate<FinancialTransaction>> { TransactionFilters.ByPeriod(period) };
        List<FinancialTransaction> transactions = _transactionService.Filter(conditions);

        var summary = new StatisticsSummary
        {
            Period = period,
            TransactionCount = transactions.Count
        };

        foreach (FinancialTransaction transaction in transactions)
        {
            if (transaction.Type == TransactionType.Income)
            {
                summary.TotalIncome += transaction.Amount;
                AddToCategory(summary.IncomeByCategory, transaction);
            }
            else
            {
                summary.TotalExpense += transaction.Amount;
                AddToCategory(summary.ExpenseByCategory, transaction);
            }
        }

        return summary;
    }

    private static void AddToCategory(Dictionary<string, decimal> totals, FinancialTransaction transaction)
    {
        totals.TryGetValue(transaction.Category, out decimal current);
        totals[transaction.Category] = current + transaction.Amount;
    }
}
