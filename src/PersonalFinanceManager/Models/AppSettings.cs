using PersonalFinanceManager.Enums;

namespace PersonalFinanceManager.Models;

public class AppSettings
{
    public const string DefaultCurrency = "грн";
    public const string DefaultDateFormat = "dd.MM.yyyy";

    public string Currency { get; set; } = DefaultCurrency;

    public string DateFormat { get; set; } = DefaultDateFormat;

    public List<string> IncomeCategories { get; set; } = new() { "Зарплата", "Подарунки", "Інше" };

    public List<string> ExpenseCategories { get; set; } =
        new() { "Їжа", "Транспорт", "Житло", "Розваги", "Здоров'я", "Інше" };

    public List<string> GetCategories(TransactionType type)
    {
        return type == TransactionType.Income ? IncomeCategories : ExpenseCategories;
    }
}
