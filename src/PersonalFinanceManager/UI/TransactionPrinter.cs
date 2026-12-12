using PersonalFinanceManager.Models;

namespace PersonalFinanceManager.UI;

public static class TransactionPrinter
{
    private const int TableWidth = 100;
    private const int CategoryWidth = 22;
    private const int CommentWidth = 25;
    private const string RowFormat = "{0,-4} {1,-10} {2,-8} {3,14} {4,-22} {5,-9} {6}";

    public static void PrintTable(List<FinancialTransaction> transactions, AppSettings settings)
    {
        if (transactions.Count == 0)
        {
            Console.WriteLine("Операцій не знайдено.");
            return;
        }

        Console.WriteLine(RowFormat, "ID", "Дата", "Тип", "Сума", "Категорія", "Оплата", "Коментар");
        Console.WriteLine(new string('-', TableWidth));

        foreach (FinancialTransaction transaction in transactions)
        {
            Console.WriteLine(RowFormat,
                transaction.Id,
                transaction.Date.ToString(settings.DateFormat),
                DisplayNames.Of(transaction.Type),
                ConsoleHelper.FormatMoney(transaction.Amount, settings.Currency),
                Shorten(GetFullCategory(transaction), CategoryWidth),
                DisplayNames.Of(transaction.PaymentMethod),
                Shorten(transaction.Comment, CommentWidth));
        }

        Console.WriteLine();
        Console.WriteLine($"Усього операцій: {transactions.Count}");
    }

    public static void PrintDetails(FinancialTransaction transaction, AppSettings settings)
    {
        Console.WriteLine($"ID:           {transaction.Id}");
        Console.WriteLine($"Тип:          {DisplayNames.Of(transaction.Type)}");
        Console.WriteLine($"Сума:         {ConsoleHelper.FormatMoney(transaction.Amount, settings.Currency)}");
        Console.WriteLine($"Категорія:    {GetFullCategory(transaction)}");
        Console.WriteLine($"Дата:         {transaction.Date.ToString(settings.DateFormat)}");
        Console.WriteLine($"Спосіб оплати: {DisplayNames.Of(transaction.PaymentMethod)}");
        Console.WriteLine($"Коментар:     {transaction.Comment}");
        Console.WriteLine();
    }

    private static string GetFullCategory(FinancialTransaction transaction)
    {
        return string.IsNullOrEmpty(transaction.Subcategory)
            ? transaction.Category
            : $"{transaction.Category} / {transaction.Subcategory}";
    }

    private static string Shorten(string text, int maxLength)
    {
        return text.Length <= maxLength ? text : text.Substring(0, maxLength - 3) + "...";
    }
}
