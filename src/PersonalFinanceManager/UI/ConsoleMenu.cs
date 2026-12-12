using PersonalFinanceManager.Enums;
using PersonalFinanceManager.Models;
using PersonalFinanceManager.Services;
using PersonalFinanceManager.Utilities;

namespace PersonalFinanceManager.UI;

public class ConsoleMenu
{
    private readonly TransactionService _transactionService;
    private readonly BudgetService _budgetService;
    private readonly AppSettings _settings;
    private readonly StatisticsMenu _statisticsMenu;
    private readonly BudgetMenu _budgetMenu;
    private readonly SettingsMenu _settingsMenu;

    public ConsoleMenu(TransactionService transactionService, BudgetService budgetService,
        StatisticsService statisticsService, SettingsService settingsService)
    {
        _transactionService = transactionService;
        _budgetService = budgetService;
        _settings = settingsService.Settings;
        _statisticsMenu = new StatisticsMenu(statisticsService, _settings);
        _budgetMenu = new BudgetMenu(budgetService, _settings);
        _settingsMenu = new SettingsMenu(settingsService);
    }

    public void Run()
    {
        var items = new List<MenuItem>
        {
            new("1", "Додати операцію", AddTransaction),
            new("2", "Переглянути всі операції", ShowAllTransactions),
            new("3", "Редагувати операцію", EditTransaction),
            new("4", "Видалити операцію", DeleteTransaction),
            new("5", "Фільтрація та сортування", FilterAndSort),
            new("6", "Фінансова статистика", _statisticsMenu.Show),
            new("7", "Керування бюджетами", _budgetMenu.Run),
            new("8", "Переглянути баланс", ShowBalance),
            new("9", "Налаштування", _settingsMenu.Run)
        };

        ConsoleHelper.RunMenu("МЕНЕДЖЕР ОСОБИСТИХ ФІНАНСІВ", items, "Вийти");
    }

    private void AddTransaction()
    {
        ConsoleHelper.PrintHeader("НОВА ОПЕРАЦІЯ");

        FinancialTransaction transaction = ReadTransaction(null);
        _transactionService.Add(transaction);

        ConsoleHelper.ShowSuccess($"Операцію додано (ID {transaction.Id}).");
        ShowBudgetWarning(transaction);
    }

    private void ShowAllTransactions()
    {
        ConsoleHelper.PrintHeader("УСІ ОПЕРАЦІЇ");

        List<FinancialTransaction> transactions = _transactionService.GetAll();
        TransactionService.Sort(transactions, SortField.Date, descending: false);
        TransactionPrinter.PrintTable(transactions, _settings);
    }

    private void EditTransaction()
    {
        ConsoleHelper.PrintHeader("РЕДАГУВАННЯ ОПЕРАЦІЇ");

        FinancialTransaction? existing = AskForTransaction();
        if (existing == null)
        {
            return;
        }

        Console.WriteLine("Введіть нові значення. Enter — залишити поточне значення.");
        FinancialTransaction updated = ReadTransaction(existing);
        _transactionService.Update(existing.Id, updated);

        ConsoleHelper.ShowSuccess("Операцію змінено.");
        ShowBudgetWarning(existing);
    }

    private void DeleteTransaction()
    {
        ConsoleHelper.PrintHeader("ВИДАЛЕННЯ ОПЕРАЦІЇ");

        FinancialTransaction? existing = AskForTransaction();
        if (existing == null)
        {
            return;
        }

        if (!ConsoleInput.Confirm("Видалити цю операцію?"))
        {
            Console.WriteLine("Видалення скасовано.");
            return;
        }

        _transactionService.Delete(existing.Id);
        ConsoleHelper.ShowSuccess("Операцію видалено.");
    }

    private void FilterAndSort()
    {
        ConsoleHelper.PrintHeader("ФІЛЬТРАЦІЯ ТА СОРТУВАННЯ");

        List<Predicate<FinancialTransaction>> conditions = ReadFilterConditions();

        Console.WriteLine("Сортувати за:");
        SortField sortField = ConsoleInput.ReadEnum<SortField>("Поле сортування", DisplayNames.Of, SortField.Date);
        bool descending = ConsoleInput.Confirm("Сортувати за спаданням?");

        List<FinancialTransaction> result = _transactionService.Filter(conditions);
        TransactionService.Sort(result, sortField, descending);

        Console.WriteLine();
        TransactionPrinter.PrintTable(result, _settings);
        PrintTotals(result);
    }

    private void ShowBalance()
    {
        ConsoleHelper.PrintHeader("БАЛАНС");

        decimal income = _transactionService.GetTotal(TransactionType.Income);
        decimal expense = _transactionService.GetTotal(TransactionType.Expense);
        decimal balance = _transactionService.GetBalance();

        Console.WriteLine($"Усього доходів:  {ConsoleHelper.FormatMoney(income, _settings.Currency)}");
        Console.WriteLine($"Усього витрат:   {ConsoleHelper.FormatMoney(expense, _settings.Currency)}");
        Console.WriteLine($"Загальний баланс: {ConsoleHelper.FormatMoney(balance, _settings.Currency)}");

        if (balance < 0)
        {
            ConsoleHelper.ShowWarning("Увага: витрати перевищують доходи!");
        }
    }

    private FinancialTransaction ReadTransaction(FinancialTransaction? current)
    {
        Console.WriteLine("Тип операції:");
        TransactionType type = ConsoleInput.ReadEnum<TransactionType>("Тип", DisplayNames.Of, current?.Type);

        decimal amount = ConsoleInput.ReadAmount("Сума", current?.Amount);
        string category = ConsoleInput.ReadCategory(_settings.GetCategories(type), current?.Category);
        string subcategory = ConsoleInput.ReadText("Підкатегорія ('-' — очистити)", NullIfEmpty(current?.Subcategory), required: false);
        DateTime date = ConsoleInput.ReadDate($"Дата ({_settings.DateFormat})", _settings.DateFormat, current?.Date ?? DateTime.Today);

        Console.WriteLine("Спосіб оплати:");
        PaymentMethod method = ConsoleInput.ReadEnum<PaymentMethod>("Спосіб оплати", DisplayNames.Of, current?.PaymentMethod);
        string comment = ConsoleInput.ReadText("Коментар ('-' — очистити)", NullIfEmpty(current?.Comment), required: false);

        return new FinancialTransaction
        {
            Type = type,
            Amount = amount,
            Category = category,
            Subcategory = subcategory,
            Date = date,
            PaymentMethod = method,
            Comment = comment
        };
    }

    private FinancialTransaction? AskForTransaction()
    {
        int id = ConsoleInput.ReadNumber("ID операції", 1, int.MaxValue);
        FinancialTransaction? transaction = _transactionService.GetById(id);

        if (transaction == null)
        {
            ConsoleHelper.ShowError($"операцію з ID {id} не знайдено.");
            return null;
        }

        TransactionPrinter.PrintDetails(transaction, _settings);
        return transaction;
    }

    private List<Predicate<FinancialTransaction>> ReadFilterConditions()
    {
        var conditions = new List<Predicate<FinancialTransaction>>();
        Console.WriteLine("Залиште поле порожнім, якщо фільтр за ним не потрібен.");
        Console.WriteLine();

        AddTypeCondition(conditions);
        AddCategoryCondition(conditions);
        AddPeriodCondition(conditions);
        AddAmountCondition(conditions);

        return conditions;
    }

    private static void AddTypeCondition(List<Predicate<FinancialTransaction>> conditions)
    {
        const int AnyType = 0;
        const int IncomeOnly = 1;
        const int ExpenseOnly = 2;

        int choice = ConsoleInput.ReadNumber("Тип (0 — усі, 1 — доходи, 2 — витрати)", AnyType, ExpenseOnly);
        if (choice != AnyType)
        {
            TransactionType type = choice == IncomeOnly ? TransactionType.Income : TransactionType.Expense;
            conditions.Add(TransactionFilters.ByType(type));
        }
    }

    private static void AddCategoryCondition(List<Predicate<FinancialTransaction>> conditions)
    {
        string category = ConsoleInput.ReadText("Категорія", null, required: false);
        if (category.Length > 0)
        {
            conditions.Add(TransactionFilters.ByCategory(category));
        }
    }

    private void AddPeriodCondition(List<Predicate<FinancialTransaction>> conditions)
    {
        DateTime? from = ConsoleInput.ReadOptionalDate($"Дата від ({_settings.DateFormat})", _settings.DateFormat);
        DateTime? to = ConsoleInput.ReadOptionalDate($"Дата до ({_settings.DateFormat})", _settings.DateFormat);

        if (from.HasValue || to.HasValue)
        {
            var period = new DateRange(from ?? DateTime.MinValue, to ?? DateTime.MaxValue);
            conditions.Add(TransactionFilters.ByPeriod(period));
        }
    }

    private static void AddAmountCondition(List<Predicate<FinancialTransaction>> conditions)
    {
        decimal? min = ConsoleInput.ReadOptionalAmount("Мінімальна сума");
        decimal? max = ConsoleInput.ReadOptionalAmount("Максимальна сума");

        if (min.HasValue || max.HasValue)
        {
            conditions.Add(TransactionFilters.ByAmount(min ?? 0, max ?? decimal.MaxValue));
        }
    }

    private void PrintTotals(List<FinancialTransaction> transactions)
    {
        if (transactions.Count == 0)
        {
            return;
        }

        decimal income = TransactionService.SumByType(transactions, TransactionType.Income);
        decimal expense = TransactionService.SumByType(transactions, TransactionType.Expense);

        Console.WriteLine($"Доходи у вибірці: {ConsoleHelper.FormatMoney(income, _settings.Currency)}");
        Console.WriteLine($"Витрати у вибірці: {ConsoleHelper.FormatMoney(expense, _settings.Currency)}");
    }

    private void ShowBudgetWarning(FinancialTransaction transaction)
    {
        if (transaction.Type != TransactionType.Expense)
        {
            return;
        }

        BudgetStatus? status = _budgetService.CheckExceeded(transaction.Category, transaction.Date);
        if (status == null)
        {
            return;
        }

        decimal overspent = status.Spent - status.Limit;
        ConsoleHelper.ShowWarning(
            $"УВАГА! Бюджет категорії \"{status.Category}\" за {transaction.Date:MM.yyyy} перевищено: " +
            $"витрачено {ConsoleHelper.FormatMoney(status.Spent, _settings.Currency)} " +
            $"з {ConsoleHelper.FormatMoney(status.Limit, _settings.Currency)} " +
            $"(понад ліміт {ConsoleHelper.FormatMoney(overspent, _settings.Currency)}).");
    }

    private static string? NullIfEmpty(string? text)
    {
        return string.IsNullOrEmpty(text) ? null : text;
    }
}
