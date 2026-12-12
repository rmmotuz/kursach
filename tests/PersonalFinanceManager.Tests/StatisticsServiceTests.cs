using PersonalFinanceManager.Models;
using PersonalFinanceManager.Services;
using PersonalFinanceManager.Utilities;

namespace PersonalFinanceManager.Tests;

[TestFixture]
public class StatisticsServiceTests
{
    private TransactionService _transactionService = null!;
    private StatisticsService _statisticsService = null!;

    [SetUp]
    public void SetUp()
    {
        _transactionService = new TransactionService(new InMemoryStorage<List<FinancialTransaction>>());
        _statisticsService = new StatisticsService(_transactionService);
    }

    [Test]
    public void Calculate_CountsOnlyTransactionsInPeriod()
    {
        _transactionService.Add(TestData.Income(10000m, "Зарплата", new DateTime(2026, 12, 5)));
        _transactionService.Add(TestData.Expense(2000m, "Їжа", new DateTime(2026, 12, 10)));
        _transactionService.Add(TestData.Expense(500m, "Їжа", new DateTime(2026, 11, 30)));

        StatisticsSummary summary = _statisticsService.Calculate(DateRange.ForMonth(new DateTime(2026, 12, 1)));

        Assert.That(summary.TransactionCount, Is.EqualTo(2));
        Assert.That(summary.TotalIncome, Is.EqualTo(10000m));
        Assert.That(summary.TotalExpense, Is.EqualTo(2000m));
        Assert.That(summary.Balance, Is.EqualTo(8000m));
    }

    [Test]
    public void Calculate_GroupsExpensesByCategory()
    {
        DateTime day = new(2026, 12, 10);
        _transactionService.Add(TestData.Expense(100m, "Їжа", day));
        _transactionService.Add(TestData.Expense(50m, "їжа", day));
        _transactionService.Add(TestData.Expense(400m, "Транспорт", day));

        StatisticsSummary summary = _statisticsService.Calculate(DateRange.ForDay(day));

        Assert.That(summary.ExpenseByCategory, Has.Count.EqualTo(2));
        Assert.That(summary.ExpenseByCategory["Їжа"], Is.EqualTo(150m));
        Assert.That(summary.ExpenseByCategory["Транспорт"], Is.EqualTo(400m));
        Assert.That(summary.IncomeByCategory, Is.Empty);
    }

    [Test]
    public void Calculate_EmptyPeriod_ReturnsZeros()
    {
        StatisticsSummary summary = _statisticsService.Calculate(DateRange.ForDay(new DateTime(2026, 1, 1)));

        Assert.That(summary.TransactionCount, Is.EqualTo(0));
        Assert.That(summary.TotalIncome, Is.EqualTo(0m));
        Assert.That(summary.TotalExpense, Is.EqualTo(0m));
    }
}
