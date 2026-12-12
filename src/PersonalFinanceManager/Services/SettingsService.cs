using PersonalFinanceManager.Enums;
using PersonalFinanceManager.Interfaces;
using PersonalFinanceManager.Models;

namespace PersonalFinanceManager.Services;

public class SettingsService
{
    public const int MaxCurrencyLength = 10;

    public static readonly string[] SupportedDateFormats = { "dd.MM.yyyy", "yyyy-MM-dd", "MM/dd/yyyy" };

    private readonly IDataStorage<AppSettings> _storage;

    public SettingsService(IDataStorage<AppSettings> storage)
    {
        _storage = storage;
        Settings = storage.Load();
        FixInvalidValues();
    }

    public AppSettings Settings { get; }

    public void SetCurrency(string currency)
    {
        if (string.IsNullOrWhiteSpace(currency) || currency.Trim().Length > MaxCurrencyLength)
        {
            throw new ArgumentException($"Валюта повинна містити від 1 до {MaxCurrencyLength} символів.");
        }

        Settings.Currency = currency.Trim();
        _storage.Save(Settings);
    }

    public void SetDateFormat(string dateFormat)
    {
        if (Array.IndexOf(SupportedDateFormats, dateFormat) < 0)
        {
            throw new ArgumentException("Такий формат дати не підтримується.");
        }

        Settings.DateFormat = dateFormat;
        _storage.Save(Settings);
    }

    public bool AddCategory(TransactionType type, string category)
    {
        if (string.IsNullOrWhiteSpace(category))
        {
            throw new ArgumentException("Назва категорії не може бути порожньою.");
        }

        List<string> categories = Settings.GetCategories(type);
        string name = category.Trim();

        if (ContainsIgnoreCase(categories, name))
        {
            return false;
        }

        categories.Add(name);
        _storage.Save(Settings);
        return true;
    }

    private static bool ContainsIgnoreCase(List<string> items, string value)
    {
        foreach (string item in items)
        {
            if (string.Equals(item, value, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }

    private void FixInvalidValues()
    {
        var defaults = new AppSettings();

        if (string.IsNullOrWhiteSpace(Settings.Currency))
        {
            Settings.Currency = defaults.Currency;
        }

        if (Array.IndexOf(SupportedDateFormats, Settings.DateFormat) < 0)
        {
            Settings.DateFormat = defaults.DateFormat;
        }

        Settings.IncomeCategories ??= defaults.IncomeCategories;
        Settings.ExpenseCategories ??= defaults.ExpenseCategories;
    }
}
