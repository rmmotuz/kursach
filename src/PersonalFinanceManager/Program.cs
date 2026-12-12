using System.Text;
using PersonalFinanceManager.Data;
using PersonalFinanceManager.Models;
using PersonalFinanceManager.Services;
using PersonalFinanceManager.UI;
using PersonalFinanceManager.Utilities;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

try
{
    var transactionService = new TransactionService(
        new JsonFileStorage<List<FinancialTransaction>>(AppPaths.TransactionsFile));
    var budgetService = new BudgetService(
        new JsonFileStorage<List<Budget>>(AppPaths.BudgetsFile), transactionService);
    var settingsService = new SettingsService(
        new JsonFileStorage<AppSettings>(AppPaths.SettingsFile));
    var statisticsService = new StatisticsService(transactionService);

    var menu = new ConsoleMenu(transactionService, budgetService, statisticsService, settingsService);
    menu.Run();

    Console.WriteLine("Дані збережено. До побачення!");
}
catch (DataStorageException ex)
{
    Console.WriteLine($"Не вдалося завантажити дані: {ex.Message}");
    Console.WriteLine($"Перевірте або видаліть файли в папці: {AppPaths.GetDataFolder()}");
}
catch (EndOfStreamException)
{
    Console.WriteLine();
    Console.WriteLine("Введення завершено. Програму закрито.");
}
