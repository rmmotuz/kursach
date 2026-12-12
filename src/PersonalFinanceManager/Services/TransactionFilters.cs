using PersonalFinanceManager.Enums;
using PersonalFinanceManager.Models;
using PersonalFinanceManager.Utilities;

namespace PersonalFinanceManager.Services;

public static class TransactionFilters
{
    public static Predicate<FinancialTransaction> ByType(TransactionType type)
    {
        return transaction => transaction.Type == type;
    }

    public static Predicate<FinancialTransaction> ByCategory(string category)
    {
        return transaction => string.Equals(transaction.Category, category, StringComparison.OrdinalIgnoreCase);
    }

    public static Predicate<FinancialTransaction> ByPeriod(DateRange period)
    {
        return transaction => period.Contains(transaction.Date);
    }

    public static Predicate<FinancialTransaction> ByAmount(decimal minAmount, decimal maxAmount)
    {
        if (minAmount > maxAmount)
        {
            throw new ArgumentException("Мінімальна сума не може бути більшою за максимальну.");
        }

        return transaction => transaction.Amount >= minAmount && transaction.Amount <= maxAmount;
    }
}
