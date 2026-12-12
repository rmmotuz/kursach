using PersonalFinanceManager.Enums;
using PersonalFinanceManager.Models;
using PersonalFinanceManager.Services;
using PersonalFinanceManager.Utilities;

namespace PersonalFinanceManager.Tests;

[TestFixture]
public class TransactionServiceTests
{
    private InMemoryStorage<List<FinancialTransaction>> _storage = null!;
    private TransactionService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _storage = new InMemoryStorage<List<FinancialTransaction>>();
        _service = new TransactionService(_storage);
    }

    [Test]
    public void Add_ValidTransaction_AddsAndSaves()
    {
        FinancialTransaction added = _service.Add(TestData.Expense(100m, "Їжа", new DateTime(2026, 12, 1)));

        Assert.That(added.Id, Is.EqualTo(1));
        Assert.That(_service.GetAll(), Has.Count.EqualTo(1));
        Assert.That(_storage.SaveCount, Is.EqualTo(1));
    }

    [Test]
    public void Add_SeveralTransactions_AssignsUniqueIds()
    {
        FinancialTransaction first = _service.Add(TestData.Expense(10m, "Їжа", DateTime.Today));
        FinancialTransaction second = _service.Add(TestData.Income(20m, "Зарплата", DateTime.Today));

        Assert.That(second.Id, Is.EqualTo(first.Id + 1));
    }

    [Test]
    public void Add_TrimsCategoryAndComment()
    {
        FinancialTransaction transaction = TestData.Expense(10m, "  Їжа  ", DateTime.Today);
        transaction.Comment = "  кава  ";

        _service.Add(transaction);

        Assert.That(transaction.Category, Is.EqualTo("Їжа"));
        Assert.That(transaction.Comment, Is.EqualTo("кава"));
    }

    [TestCase(0)]
    [TestCase(-50)]
    public void Add_NotPositiveAmount_ThrowsArgumentException(decimal amount)
    {
        FinancialTransaction transaction = TestData.Expense(amount, "Їжа", DateTime.Today);

        Assert.Throws<ArgumentException>(() => _service.Add(transaction));
        Assert.That(_service.GetAll(), Is.Empty);
    }

    [Test]
    public void Add_AmountAboveMaximum_ThrowsArgumentException()
    {
        FinancialTransaction transaction = TestData.Expense(TransactionService.MaxAmount + 1, "Їжа", DateTime.Today);

        Assert.Throws<ArgumentException>(() => _service.Add(transaction));
    }

    [TestCase("")]
    [TestCase("   ")]
    public void Add_EmptyCategory_ThrowsArgumentException(string category)
    {
        FinancialTransaction transaction = TestData.Expense(100m, category, DateTime.Today);

        Assert.Throws<ArgumentException>(() => _service.Add(transaction));
    }

    [Test]
    public void GetBalance_IncomeMinusExpense()
    {
        _service.Add(TestData.Income(1000m, "Зарплата", DateTime.Today));
        _service.Add(TestData.Income(500m, "Подарунки", DateTime.Today));
        _service.Add(TestData.Expense(300.50m, "Їжа", DateTime.Today));

        Assert.That(_service.GetTotal(TransactionType.Income), Is.EqualTo(1500m));
        Assert.That(_service.GetTotal(TransactionType.Expense), Is.EqualTo(300.50m));
        Assert.That(_service.GetBalance(), Is.EqualTo(1199.50m));
    }

    [Test]
    public void GetBalance_NoTransactions_IsZero()
    {
        Assert.That(_service.GetBalance(), Is.EqualTo(0m));
    }

    [Test]
    public void GetBalance_ExpensesGreaterThanIncome_IsNegative()
    {
        _service.Add(TestData.Income(100m, "Зарплата", DateTime.Today));
        _service.Add(TestData.Expense(250m, "Житло", DateTime.Today));

        Assert.That(_service.GetBalance(), Is.EqualTo(-150m));
    }

    [Test]
    public void Update_ExistingTransaction_ChangesValues()
    {
        FinancialTransaction added = _service.Add(TestData.Expense(100m, "Їжа", DateTime.Today));

        bool updated = _service.Update(added.Id, TestData.Income(200m, "Зарплата", DateTime.Today));

        FinancialTransaction? result = _service.GetById(added.Id);
        Assert.That(updated, Is.True);
        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Type, Is.EqualTo(TransactionType.Income));
        Assert.That(result.Amount, Is.EqualTo(200m));
        Assert.That(result.Category, Is.EqualTo("Зарплата"));
    }

    [Test]
    public void Update_NotExistingId_ReturnsFalse()
    {
        bool updated = _service.Update(99, TestData.Expense(10m, "Їжа", DateTime.Today));

        Assert.That(updated, Is.False);
    }

    [Test]
    public void Update_InvalidAmount_ThrowsAndKeepsOldValue()
    {
        FinancialTransaction added = _service.Add(TestData.Expense(100m, "Їжа", DateTime.Today));

        Assert.Throws<ArgumentException>(() =>
            _service.Update(added.Id, TestData.Expense(-1m, "Їжа", DateTime.Today)));
        Assert.That(_service.GetById(added.Id)!.Amount, Is.EqualTo(100m));
    }

    [Test]
    public void Delete_ExistingTransaction_RemovesIt()
    {
        FinancialTransaction added = _service.Add(TestData.Expense(100m, "Їжа", DateTime.Today));

        bool deleted = _service.Delete(added.Id);

        Assert.That(deleted, Is.True);
        Assert.That(_service.GetById(added.Id), Is.Null);
    }

    [Test]
    public void Delete_NotExistingId_ReturnsFalse()
    {
        Assert.That(_service.Delete(42), Is.False);
    }

    [Test]
    public void Filter_ByType_ReturnsOnlyExpenses()
    {
        AddSampleTransactions();
        var conditions = new List<Predicate<FinancialTransaction>> { TransactionFilters.ByType(TransactionType.Expense) };

        List<FinancialTransaction> result = _service.Filter(conditions);

        Assert.That(result, Has.Count.EqualTo(3));
        Assert.That(result.TrueForAll(t => t.Type == TransactionType.Expense), Is.True);
    }

    [Test]
    public void Filter_ByCategory_IgnoresCase()
    {
        AddSampleTransactions();
        var conditions = new List<Predicate<FinancialTransaction>> { TransactionFilters.ByCategory("їжа") };

        List<FinancialTransaction> result = _service.Filter(conditions);

        Assert.That(result, Has.Count.EqualTo(2));
    }

    [Test]
    public void Filter_ByPeriod_IncludesBoundaryDates()
    {
        AddSampleTransactions();
        var period = new DateRange(new DateTime(2026, 12, 1), new DateTime(2026, 12, 10));
        var conditions = new List<Predicate<FinancialTransaction>> { TransactionFilters.ByPeriod(period) };

        List<FinancialTransaction> result = _service.Filter(conditions);

        Assert.That(result, Has.Count.EqualTo(2));
    }

    [Test]
    public void Filter_SeveralConditions_AllMustMatch()
    {
        AddSampleTransactions();
        var conditions = new List<Predicate<FinancialTransaction>>
        {
            TransactionFilters.ByType(TransactionType.Expense),
            TransactionFilters.ByAmount(100m, 500m)
        };

        List<FinancialTransaction> result = _service.Filter(conditions);

        Assert.That(result, Has.Count.EqualTo(2));
    }

    [Test]
    public void Filter_NoConditions_ReturnsAll()
    {
        AddSampleTransactions();

        List<FinancialTransaction> result = _service.Filter(new List<Predicate<FinancialTransaction>>());

        Assert.That(result, Has.Count.EqualTo(4));
    }

    [Test]
    public void ByAmount_MinGreaterThanMax_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => TransactionFilters.ByAmount(500m, 100m));
    }

    [Test]
    public void Sort_ByAmountDescending_LargestFirst()
    {
        AddSampleTransactions();
        List<FinancialTransaction> list = _service.GetAll();

        TransactionService.Sort(list, SortField.Amount, descending: true);

        Assert.That(list[0].Amount, Is.EqualTo(5000m));
        Assert.That(list[list.Count - 1].Amount, Is.EqualTo(50m));
    }

    [Test]
    public void Sort_ByDateAscending_OldestFirst()
    {
        AddSampleTransactions();
        List<FinancialTransaction> list = _service.GetAll();

        TransactionService.Sort(list, SortField.Date, descending: false);

        Assert.That(list[0].Date, Is.EqualTo(new DateTime(2026, 11, 15)));
        Assert.That(list[list.Count - 1].Date, Is.EqualTo(new DateTime(2026, 12, 20)));
    }

    [Test]
    public void GetAll_ReturnsCopy_ChangingItDoesNotAffectService()
    {
        _service.Add(TestData.Expense(10m, "Їжа", DateTime.Today));

        _service.GetAll().Clear();

        Assert.That(_service.GetAll(), Has.Count.EqualTo(1));
    }

    private void AddSampleTransactions()
    {
        _service.Add(TestData.Income(5000m, "Зарплата", new DateTime(2026, 12, 1)));
        _service.Add(TestData.Expense(300m, "Їжа", new DateTime(2026, 12, 10)));
        _service.Add(TestData.Expense(50m, "ЇЖА", new DateTime(2026, 11, 15)));
        _service.Add(TestData.Expense(150m, "Транспорт", new DateTime(2026, 12, 20)));
    }
}
