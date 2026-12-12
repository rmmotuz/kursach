using PersonalFinanceManager.Models;
using PersonalFinanceManager.Services;

namespace PersonalFinanceManager.UI;

public class BudgetMenu
{
    private readonly BudgetService _budgetService;
    private readonly AppSettings _settings;

    public BudgetMenu(BudgetService budgetService, AppSettings settings)
    {
        _budgetService = budgetService;
        _settings = settings;
    }

    public void Run()
    {
        var items = new List<MenuItem>
        {
            new("1", "Переглянути бюджети за поточний місяць", ShowBudgets),
            new("2", "Створити або змінити бюджет", SetBudget),
            new("3", "Видалити бюджет", RemoveBudget)
        };

        ConsoleHelper.RunMenu("КЕРУВАННЯ БЮДЖЕТАМИ", items, "Назад");
    }

    private void ShowBudgets()
    {
        ConsoleHelper.PrintHeader("БЮДЖЕТИ НА ПОТОЧНИЙ МІСЯЦЬ");

        List<BudgetStatus> statuses = _budgetService.GetAllStatuses(DateTime.Today);
        if (statuses.Count == 0)
        {
            Console.WriteLine("Бюджетів ще немає.");
            return;
        }

        Console.WriteLine($"{"Категорія",-20} {"Ліміт",16} {"Витрачено",16} {"Залишок",16}");
        foreach (BudgetStatus status in statuses)
        {
            PrintStatus(status);
        }
    }

    private void PrintStatus(BudgetStatus status)
    {
        string currency = _settings.Currency;
        string line = $"{status.Category,-20} " +
                      $"{ConsoleHelper.FormatMoney(status.Limit, currency),16} " +
                      $"{ConsoleHelper.FormatMoney(status.Spent, currency),16} " +
                      $"{ConsoleHelper.FormatMoney(status.Remaining, currency),16}";

        if (status.IsExceeded)
        {
            ConsoleHelper.ShowWarning(line + "  ПЕРЕВИЩЕНО!");
        }
        else
        {
            Console.WriteLine(line);
        }
    }

    private void SetBudget()
    {
        ConsoleHelper.PrintHeader("НОВИЙ БЮДЖЕТ");

        string category = ConsoleInput.ReadCategory(_settings.ExpenseCategories, null);
        Budget? existing = _budgetService.FindBudget(category);

        decimal limit = ConsoleInput.ReadAmount("Місячний ліміт", existing?.MonthlyLimit);
        _budgetService.SetBudget(category, limit);

        ConsoleHelper.ShowSuccess($"Бюджет для категорії \"{category}\" збережено.");
    }

    private void RemoveBudget()
    {
        ConsoleHelper.PrintHeader("ВИДАЛЕННЯ БЮДЖЕТУ");

        string category = ConsoleInput.ReadText("Категорія", null, required: true);
        if (_budgetService.RemoveBudget(category))
        {
            ConsoleHelper.ShowSuccess("Бюджет видалено.");
        }
        else
        {
            ConsoleHelper.ShowError($"бюджет для категорії \"{category}\" не знайдено.");
        }
    }
}
