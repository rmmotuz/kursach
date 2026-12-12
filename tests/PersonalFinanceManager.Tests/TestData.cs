using PersonalFinanceManager.Enums;
using PersonalFinanceManager.Models;

namespace PersonalFinanceManager.Tests;

public static class TestData
{
    public static FinancialTransaction Income(decimal amount, string category, DateTime date)
    {
        return Create(TransactionType.Income, amount, category, date);
    }

    public static FinancialTransaction Expense(decimal amount, string category, DateTime date)
    {
        return Create(TransactionType.Expense, amount, category, date);
    }

    private static FinancialTransaction Create(TransactionType type, decimal amount, string category, DateTime date)
    {
        return new FinancialTransaction
        {
            Type = type,
            Amount = amount,
            Category = category,
            Date = date,
            PaymentMethod = PaymentMethod.Card
        };
    }
}
