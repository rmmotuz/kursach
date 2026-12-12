using PersonalFinanceManager.Enums;
using PersonalFinanceManager.Models;
using PersonalFinanceManager.Services;

namespace PersonalFinanceManager.Tests;

[TestFixture]
public class SettingsServiceTests
{
    private InMemoryStorage<AppSettings> _storage = null!;
    private SettingsService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _storage = new InMemoryStorage<AppSettings>();
        _service = new SettingsService(_storage);
    }

    [Test]
    public void SetCurrency_Valid_ChangesAndSaves()
    {
        _service.SetCurrency(" USD ");

        Assert.That(_service.Settings.Currency, Is.EqualTo("USD"));
        Assert.That(_storage.SaveCount, Is.EqualTo(1));
    }

    [TestCase("")]
    [TestCase("дуже довга валюта")]
    public void SetCurrency_Invalid_ThrowsArgumentException(string currency)
    {
        Assert.Throws<ArgumentException>(() => _service.SetCurrency(currency));
    }

    [Test]
    public void SetDateFormat_Unsupported_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => _service.SetDateFormat("dd/yyyy"));
    }

    [Test]
    public void AddCategory_Duplicate_ReturnsFalse()
    {
        Assert.That(_service.AddCategory(TransactionType.Expense, "Спорт"), Is.True);
        Assert.That(_service.AddCategory(TransactionType.Expense, "спорт"), Is.False);
    }

    [Test]
    public void Constructor_InvalidDateFormatInFile_ResetsToDefault()
    {
        var broken = new AppSettings { DateFormat = "abc", Currency = "" };

        var service = new SettingsService(new InMemoryStorage<AppSettings>(broken));

        Assert.That(service.Settings.DateFormat, Is.EqualTo(AppSettings.DefaultDateFormat));
        Assert.That(service.Settings.Currency, Is.EqualTo(AppSettings.DefaultCurrency));
    }
}
