using PersonalFinanceManager.Data;
using PersonalFinanceManager.Enums;
using PersonalFinanceManager.Models;

namespace PersonalFinanceManager.Tests;

[TestFixture]
public class JsonFileStorageTests
{
    private string _tempFolder = null!;

    [SetUp]
    public void SetUp()
    {
        _tempFolder = Path.Combine(Path.GetTempPath(), "pfm-tests-" + Guid.NewGuid());
    }

    [TearDown]
    public void TearDown()
    {
        if (Directory.Exists(_tempFolder))
        {
            Directory.Delete(_tempFolder, recursive: true);
        }
    }

    [Test]
    public void SaveAndLoad_ReturnsSameData()
    {
        var storage = new JsonFileStorage<List<FinancialTransaction>>(Path.Combine(_tempFolder, "transactions.json"));
        var original = new List<FinancialTransaction> { TestData.Expense(99.90m, "Їжа", new DateTime(2026, 12, 1)) };
        original[0].PaymentMethod = PaymentMethod.Cash;

        storage.Save(original);
        List<FinancialTransaction> loaded = storage.Load();

        Assert.That(loaded, Has.Count.EqualTo(1));
        Assert.That(loaded[0].Amount, Is.EqualTo(99.90m));
        Assert.That(loaded[0].Category, Is.EqualTo("Їжа"));
        Assert.That(loaded[0].Type, Is.EqualTo(TransactionType.Expense));
        Assert.That(loaded[0].PaymentMethod, Is.EqualTo(PaymentMethod.Cash));
    }

    [Test]
    public void Load_FileDoesNotExist_ReturnsEmptyList()
    {
        var storage = new JsonFileStorage<List<Budget>>(Path.Combine(_tempFolder, "missing.json"));

        Assert.That(storage.Load(), Is.Empty);
    }

    [Test]
    public void Load_SettingsFileDoesNotExist_ReturnsDefaults()
    {
        var storage = new JsonFileStorage<AppSettings>(Path.Combine(_tempFolder, "settings.json"));

        AppSettings settings = storage.Load();

        Assert.That(settings.Currency, Is.EqualTo(AppSettings.DefaultCurrency));
    }

    [Test]
    public void Load_CorruptedFile_ThrowsDataStorageException()
    {
        Directory.CreateDirectory(_tempFolder);
        string path = Path.Combine(_tempFolder, "broken.json");
        File.WriteAllText(path, "{ це не JSON ");
        var storage = new JsonFileStorage<List<FinancialTransaction>>(path);

        Assert.Throws<DataStorageException>(() => storage.Load());
    }

    [Test]
    public void Save_StoresEnumsAsText()
    {
        string path = Path.Combine(_tempFolder, "transactions.json");
        var storage = new JsonFileStorage<List<FinancialTransaction>>(path);

        storage.Save(new List<FinancialTransaction> { TestData.Income(1m, "Зарплата", DateTime.Today) });

        Assert.That(File.ReadAllText(path).Contains("\"Income\""), Is.True);
    }
}
