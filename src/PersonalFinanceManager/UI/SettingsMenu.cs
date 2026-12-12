using PersonalFinanceManager.Enums;
using PersonalFinanceManager.Services;

namespace PersonalFinanceManager.UI;

public class SettingsMenu
{
    private readonly SettingsService _settingsService;

    public SettingsMenu(SettingsService settingsService)
    {
        _settingsService = settingsService;
    }

    public void Run()
    {
        var items = new List<MenuItem>
        {
            new("1", "Змінити валюту", ChangeCurrency),
            new("2", "Змінити формат дати", ChangeDateFormat),
            new("3", "Переглянути стандартні категорії", ShowCategories),
            new("4", "Додати стандартну категорію", AddCategory)
        };

        ConsoleHelper.RunMenu("НАЛАШТУВАННЯ", items, "Назад");
    }

    private void ChangeCurrency()
    {
        string current = _settingsService.Settings.Currency;
        string currency = ConsoleInput.ReadText("Нова валюта (наприклад грн, USD, EUR)", current, required: true);

        _settingsService.SetCurrency(currency);
        ConsoleHelper.ShowSuccess("Валюту змінено.");
    }

    private void ChangeDateFormat()
    {
        string[] formats = SettingsService.SupportedDateFormats;
        for (int i = 0; i < formats.Length; i++)
        {
            Console.WriteLine($"  {i + 1}. {formats[i]}  (приклад: {DateTime.Today.ToString(formats[i])})");
        }

        int choice = ConsoleInput.ReadNumber("Виберіть формат", 1, formats.Length);
        _settingsService.SetDateFormat(formats[choice - 1]);
        ConsoleHelper.ShowSuccess("Формат дати змінено.");
    }

    private void ShowCategories()
    {
        Console.WriteLine("Категорії доходів: " + string.Join(", ", _settingsService.Settings.IncomeCategories));
        Console.WriteLine("Категорії витрат:  " + string.Join(", ", _settingsService.Settings.ExpenseCategories));
    }

    private void AddCategory()
    {
        Console.WriteLine("Для якого типу операцій?");
        TransactionType type = ConsoleInput.ReadEnum<TransactionType>("Тип", DisplayNames.Of, null);
        string name = ConsoleInput.ReadText("Назва категорії", null, required: true);

        if (_settingsService.AddCategory(type, name))
        {
            ConsoleHelper.ShowSuccess("Категорію додано.");
        }
        else
        {
            ConsoleHelper.ShowWarning("Така категорія вже існує.");
        }
    }
}
