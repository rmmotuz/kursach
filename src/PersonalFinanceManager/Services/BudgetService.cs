using PersonalFinanceManager.Enums;
using PersonalFinanceManager.Interfaces;
using PersonalFinanceManager.Models;
using PersonalFinanceManager.Utilities;

namespace PersonalFinanceManager.Services;

public class BudgetService
{
    private readonly IDataStorage<List<Budget>> _storage;
    private readonly TransactionService _transactionService;
    private readonly List<Budget> _budgets;

    public BudgetService(IDataStorage<List<Budget>> storage, TransactionService transactionService)
    {
        _storage = storage;
        _transactionService = transactionService;
        _budgets = storage.Load();
    }

    public List<Budget> GetAll()
    {
        return new List<Budget>(_budgets);
    }

    public Budget? FindBudget(string category)
    {
        return _budgets.Find(budget =>
            string.Equals(budget.Category, category.Trim(), StringComparison.OrdinalIgnoreCase));
    }

    public Budget SetBudget(string category, decimal monthlyLimit)
    {
        if (string.IsNullOrWhiteSpace(category))
        {
            throw new ArgumentException("Категорія бюджету не може бути порожньою.");
        }

        if (monthlyLimit <= 0)
        {
            throw new ArgumentException("Ліміт бюджету повинен бути більшим за нуль.");
        }

        Budget? budget = FindBudget(category);
        if (budget == null)
        {
            budget = new Budget { Category = category.Trim() };
            _budgets.Add(budget);
        }

        budget.MonthlyLimit = monthlyLimit;
        _storage.Save(_budgets);
        return budget;
    }

    public bool RemoveBudget(string category)
    {
        Budget? budget = FindBudget(category);
        if (budget == null)
        {
            return false;
        }

        _budgets.Remove(budget);
        _storage.Save(_budgets);
        return true;
    }

    public BudgetStatus GetStatus(Budget budget, DateTime month)
    {
        var conditions = new List<Predicate<FinancialTransaction>>
        {
            TransactionFilters.ByType(TransactionType.Expense),
            TransactionFilters.ByCategory(budget.Category),
            TransactionFilters.ByPeriod(DateRange.ForMonth(month))
        };

        List<FinancialTransaction> expenses = _transactionService.Filter(conditions);

        return new BudgetStatus
        {
            Category = budget.Category,
            Limit = budget.MonthlyLimit,
            Spent = TransactionService.SumByType(expenses, TransactionType.Expense)
        };
    }

    public List<BudgetStatus> GetAllStatuses(DateTime month)
    {
        var statuses = new List<BudgetStatus>();

        foreach (Budget budget in _budgets)
        {
            statuses.Add(GetStatus(budget, month));
        }

        return statuses;
    }

    public BudgetStatus? CheckExceeded(string category, DateTime date)
    {
        Budget? budget = FindBudget(category);
        if (budget == null)
        {
            return null;
        }

        BudgetStatus status = GetStatus(budget, date);
        return status.IsExceeded ? status : null;
    }
}
