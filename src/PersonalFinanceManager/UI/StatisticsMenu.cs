using PersonalFinanceManager.Models;
using PersonalFinanceManager.Services;
using PersonalFinanceManager.Utilities;

namespace PersonalFinanceManager.UI;

public class StatisticsMenu
{
    private const int Today = 1;
    private const int ThisWeek = 2;
    private const int ThisMonth = 3;
    private const int CustomPeriod = 4;
    private const decimal PercentMultiplier = 100m;

    private readonly StatisticsService _statisticsService;
    private readonly AppSettings _settings;

    public StatisticsMenu(StatisticsService statisticsService, AppSettings settings)
    {
        _statisticsService = statisticsService;
        _settings = settings;
    }

    public void Show()
    {
        ConsoleHelper.PrintHeader("ФІНАНСОВА СТАТИСТИКА");

        DateRange period = ReadPeriod();
        StatisticsSummary summary = _statisticsService.Calculate(period);

        Console.WriteLine();
        PrintSummary(summary);
    }

    private DateRange ReadPeriod()
    {
        Console.WriteLine($"{Today}. Сьогодні");
        Console.WriteLine($"{ThisWeek}. Поточний тиждень");
        Console.WriteLine($"{ThisMonth}. Поточний місяць");
        Console.WriteLine($"{CustomPeriod}. Довільний період");

        int choice = ConsoleInput.ReadNumber("Виберіть період", Today, CustomPeriod);

        return choice switch
        {
            Today => DateRange.ForDay(DateTime.Today),
            ThisWeek => DateRange.ForWeek(DateTime.Today),
            ThisMonth => DateRange.ForMonth(DateTime.Today),
            _ => ReadCustomPeriod()
        };
    }

    private DateRange ReadCustomPeriod()
    {
        string format = _settings.DateFormat;
        DateTime start = ConsoleInput.ReadDate($"Дата початку ({format})", format, null);
        DateTime end = ConsoleInput.ReadDate($"Дата кінця ({format})", format, null);

        return new DateRange(start, end);
    }

    private void PrintSummary(StatisticsSummary summary)
    {
        string currency = _settings.Currency;

        Console.WriteLine($"Період: {summary.Period.ToString(_settings.DateFormat)}");
        Console.WriteLine($"Кількість операцій: {summary.TransactionCount}");
        Console.WriteLine($"Доходи:  {ConsoleHelper.FormatMoney(summary.TotalIncome, currency)}");
        Console.WriteLine($"Витрати: {ConsoleHelper.FormatMoney(summary.TotalExpense, currency)}");
        Console.WriteLine($"Різниця: {ConsoleHelper.FormatMoney(summary.Balance, currency)}");

        PrintByCategory("Доходи за категоріями:", summary.IncomeByCategory, summary.TotalIncome);
        PrintByCategory("Витрати за категоріями:", summary.ExpenseByCategory, summary.TotalExpense);
    }

    private void PrintByCategory(string title, Dictionary<string, decimal> totals, decimal grandTotal)
    {
        if (totals.Count == 0)
        {
            return;
        }

        Console.WriteLine();
        Console.WriteLine(title);

        var items = new List<KeyValuePair<string, decimal>>(totals);
        items.Sort((a, b) => b.Value.CompareTo(a.Value));

        foreach (KeyValuePair<string, decimal> item in items)
        {
            decimal percent = item.Value / grandTotal * PercentMultiplier;
            Console.WriteLine($"  {item.Key,-20} {ConsoleHelper.FormatMoney(item.Value, _settings.Currency),16}  ({percent:0.0}%)");
        }
    }
}
