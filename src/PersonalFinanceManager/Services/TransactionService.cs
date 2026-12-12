using PersonalFinanceManager.Enums;
using PersonalFinanceManager.Interfaces;
using PersonalFinanceManager.Models;

namespace PersonalFinanceManager.Services;

public class TransactionService
{
    public const decimal MaxAmount = 1_000_000_000m;

    private readonly IDataStorage<List<FinancialTransaction>> _storage;
    private readonly List<FinancialTransaction> _transactions;

    public TransactionService(IDataStorage<List<FinancialTransaction>> storage)
    {
        _storage = storage;
        _transactions = storage.Load();
    }

    public List<FinancialTransaction> GetAll()
    {
        return new List<FinancialTransaction>(_transactions);
    }

    public FinancialTransaction? GetById(int id)
    {
        return _transactions.Find(transaction => transaction.Id == id);
    }

    public FinancialTransaction Add(FinancialTransaction transaction)
    {
        Validate(transaction);
        Normalize(transaction);

        transaction.Id = GetNextId();
        _transactions.Add(transaction);
        _storage.Save(_transactions);

        return transaction;
    }

    public bool Update(int id, FinancialTransaction updated)
    {
        FinancialTransaction? existing = GetById(id);
        if (existing == null)
        {
            return false;
        }

        Validate(updated);
        Normalize(updated);

        existing.Type = updated.Type;
        existing.Amount = updated.Amount;
        existing.Category = updated.Category;
        existing.Subcategory = updated.Subcategory;
        existing.Date = updated.Date;
        existing.PaymentMethod = updated.PaymentMethod;
        existing.Comment = updated.Comment;

        _storage.Save(_transactions);
        return true;
    }

    public bool Delete(int id)
    {
        FinancialTransaction? existing = GetById(id);
        if (existing == null)
        {
            return false;
        }

        _transactions.Remove(existing);
        _storage.Save(_transactions);
        return true;
    }

    public decimal GetTotal(TransactionType type)
    {
        return SumByType(_transactions, type);
    }

    public decimal GetBalance()
    {
        return GetTotal(TransactionType.Income) - GetTotal(TransactionType.Expense);
    }

    public List<FinancialTransaction> Filter(List<Predicate<FinancialTransaction>> conditions)
    {
        var result = new List<FinancialTransaction>();

        foreach (FinancialTransaction transaction in _transactions)
        {
            if (MatchesAll(transaction, conditions))
            {
                result.Add(transaction);
            }
        }

        return result;
    }

    public static void Sort(List<FinancialTransaction> transactions, SortField field, bool descending)
    {
        Comparison<FinancialTransaction> comparison = GetComparison(field);
        transactions.Sort(comparison);

        if (descending)
        {
            transactions.Reverse();
        }
    }

    public static decimal SumByType(List<FinancialTransaction> transactions, TransactionType type)
    {
        decimal sum = 0;

        foreach (FinancialTransaction transaction in transactions)
        {
            if (transaction.Type == type)
            {
                sum += transaction.Amount;
            }
        }

        return sum;
    }

    private static Comparison<FinancialTransaction> GetComparison(SortField field)
    {
        return field switch
        {
            SortField.Amount => (a, b) => a.Amount.CompareTo(b.Amount),
            SortField.Category => (a, b) => string.Compare(a.Category, b.Category, StringComparison.CurrentCultureIgnoreCase),
            _ => (a, b) => a.Date.CompareTo(b.Date)
        };
    }

    private static bool MatchesAll(FinancialTransaction transaction, List<Predicate<FinancialTransaction>> conditions)
    {
        foreach (Predicate<FinancialTransaction> condition in conditions)
        {
            if (!condition(transaction))
            {
                return false;
            }
        }

        return true;
    }

    private static void Validate(FinancialTransaction transaction)
    {
        if (transaction.Amount <= 0)
        {
            throw new ArgumentException("Сума операції повинна бути більшою за нуль.");
        }

        if (transaction.Amount > MaxAmount)
        {
            throw new ArgumentException($"Сума операції не може перевищувати {MaxAmount}.");
        }

        if (string.IsNullOrWhiteSpace(transaction.Category))
        {
            throw new ArgumentException("Категорія операції не може бути порожньою.");
        }
    }

    private static void Normalize(FinancialTransaction transaction)
    {
        transaction.Category = transaction.Category.Trim();
        transaction.Subcategory = transaction.Subcategory?.Trim() ?? string.Empty;
        transaction.Comment = transaction.Comment?.Trim() ?? string.Empty;
    }

    private int GetNextId()
    {
        int maxId = 0;

        foreach (FinancialTransaction transaction in _transactions)
        {
            maxId = Math.Max(maxId, transaction.Id);
        }

        return maxId + 1;
    }
}
