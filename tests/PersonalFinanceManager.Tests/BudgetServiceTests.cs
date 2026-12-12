using PersonalFinanceManager.Models;
using PersonalFinanceManager.Services;

namespace PersonalFinanceManager.Tests;

[TestFixture]
public class BudgetServiceTests
{
    private static readonly DateTime December = new(2026, 12, 15);

    private InMemoryStorage<List<Budget>> _budgetStorage = null!;
    private TransactionService _transactionService = null!;
    private BudgetService _budgetService = null!;

    [SetUp]
    public void SetUp()
    {
        _budgetStorage = new InMemoryStorage<List<Budget>>();
        _transactionService = new TransactionService(new InMemoryStorage<List<FinancialTransaction>>());
        _budgetService = new BudgetService(_budgetStorage, _transactionService);
    }

    [Test]
    public void SetBudget_NewCategory_CreatesBudget()
    {
        _budgetService.SetBudget("Їжа", 3000m);

        Budget? budget = _budgetService.FindBudget("Їжа");
        Assert.That(budget, Is.Not.Null);
        Assert.That(budget!.MonthlyLimit, Is.EqualTo(3000m));
        Assert.That(_budgetStorage.SaveCount, Is.EqualTo(1));
    }

    [Test]
    public void SetBudget_ExistingCategory_UpdatesLimitWithoutDuplicate()
    {
        _budgetService.SetBudget("Їжа", 3000m);
        _budgetService.SetBudget("їжа", 4500m);

        Assert.That(_budgetService.GetAll(), Has.Count.EqualTo(1));
        Assert.That(_budgetService.FindBudget("Їжа")!.MonthlyLimit, Is.EqualTo(4500m));
    }

    [TestCase(0)]
    [TestCase(-100)]
    public void SetBudget_NotPositiveLimit_ThrowsArgumentException(decimal limit)
    {
        Assert.Throws<ArgumentException>(() => _budgetService.SetBudget("Їжа", limit));
    }

    [Test]
    public void SetBudget_EmptyCategory_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => _budgetService.SetBudget(" ", 100m));
    }

    [Test]
    public void RemoveBudget_Existing_ReturnsTrue()
    {
        _budgetService.SetBudget("Їжа", 3000m);

        Assert.That(_budgetService.RemoveBudget("Їжа"), Is.True);
        Assert.That(_budgetService.FindBudget("Їжа"), Is.Null);
    }

    [Test]
    public void RemoveBudget_NotExisting_ReturnsFalse()
    {
        Assert.That(_budgetService.RemoveBudget("Розваги"), Is.False);
    }

    [Test]
    public void GetStatus_CountsOnlyExpensesOfCategoryInSameMonth()
    {
        Budget budget = _budgetService.SetBudget("Їжа", 1000m);
        _transactionService.Add(TestData.Expense(300m, "Їжа", new DateTime(2026, 12, 1)));
        _transactionService.Add(TestData.Expense(200m, "Їжа", new DateTime(2026, 12, 31)));
        _transactionService.Add(TestData.Expense(999m, "Їжа", new DateTime(2026, 11, 30)));
        _transactionService.Add(TestData.Expense(999m, "Транспорт", new DateTime(2026, 12, 5)));
        _transactionService.Add(TestData.Income(999m, "Їжа", new DateTime(2026, 12, 5)));

        BudgetStatus status = _budgetService.GetStatus(budget, December);

        Assert.That(status.Spent, Is.EqualTo(500m));
        Assert.That(status.Remaining, Is.EqualTo(500m));
        Assert.That(status.IsExceeded, Is.False);
    }

    [Test]
    public void CheckExceeded_SpentMoreThanLimit_ReturnsStatus()
    {
        _budgetService.SetBudget("Розваги", 1500m);
        _transactionService.Add(TestData.Expense(1200m, "Розваги", December));
        _transactionService.Add(TestData.Expense(650m, "Розваги", December));

        BudgetStatus? status = _budgetService.CheckExceeded("Розваги", December);

        Assert.That(status, Is.Not.Null);
        Assert.That(status!.IsExceeded, Is.True);
        Assert.That(status.Spent, Is.EqualTo(1850m));
    }

    [Test]
    public void CheckExceeded_SpentExactlyLimit_IsNotExceeded()
    {
        _budgetService.SetBudget("Розваги", 1500m);
        _transactionService.Add(TestData.Expense(1500m, "Розваги", December));

        Assert.That(_budgetService.CheckExceeded("Розваги", December), Is.Null);
    }

    [Test]
    public void CheckExceeded_NoBudgetForCategory_ReturnsNull()
    {
        _transactionService.Add(TestData.Expense(10000m, "Житло", December));

        Assert.That(_budgetService.CheckExceeded("Житло", December), Is.Null);
    }

    [Test]
    public void GetAllStatuses_ReturnsStatusForEveryBudget()
    {
        _budgetService.SetBudget("Їжа", 1000m);
        _budgetService.SetBudget("Розваги", 500m);

        List<BudgetStatus> statuses = _budgetService.GetAllStatuses(December);

        Assert.That(statuses, Has.Count.EqualTo(2));
    }
}
