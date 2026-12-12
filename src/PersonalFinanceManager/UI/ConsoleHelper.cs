using System.Globalization;
using PersonalFinanceManager.Data;

namespace PersonalFinanceManager.UI;

public static class ConsoleHelper
{
    public const string ExitKey = "0";
    private const int LineWidth = 40;

    private static readonly string Line = new('=', LineWidth);

    private static readonly NumberFormatInfo MoneyFormat = new()
    {
        NumberGroupSeparator = " ",
        NumberDecimalSeparator = ","
    };

    public static string FormatMoney(decimal amount, string currency)
    {
        return $"{amount.ToString("N2", MoneyFormat)} {currency}";
    }

    public static void PrintHeader(string title)
    {
        if (!Console.IsOutputRedirected)
        {
            Console.Clear();
        }

        int padding = Math.Max(0, (LineWidth - title.Length) / 2);
        Console.WriteLine(Line);
        Console.WriteLine(new string(' ', padding) + title);
        Console.WriteLine(Line);
        Console.WriteLine();
    }

    public static void ShowSuccess(string message)
    {
        WriteColored(message, ConsoleColor.Green);
    }

    public static void ShowWarning(string message)
    {
        WriteColored(message, ConsoleColor.Yellow);
    }

    public static void ShowError(string message)
    {
        WriteColored("Помилка: " + message, ConsoleColor.Red);
    }

    public static void Pause()
    {
        Console.WriteLine();
        Console.Write("Натисніть Enter, щоб продовжити...");
        ConsoleInput.ReadRawLine();
    }

    public static void RunMenu(string title, List<MenuItem> items, string exitTitle)
    {
        while (true)
        {
            PrintHeader(title);
            foreach (MenuItem item in items)
            {
                Console.WriteLine($"{item.Key}. {item.Title}");
            }

            Console.WriteLine($"{ExitKey}. {exitTitle}");
            Console.WriteLine();
            Console.WriteLine(Line);
            Console.Write("Ваш вибір: ");

            string choice = ConsoleInput.ReadRawLine().Trim();
            if (choice == ExitKey)
            {
                return;
            }

            ExecuteMenuItem(items, choice);
            Pause();
        }
    }

    private static void ExecuteMenuItem(List<MenuItem> items, string choice)
    {
        MenuItem? selected = items.Find(item => item.Key == choice);
        if (selected == null)
        {
            ShowError("такого пункту меню немає.");
            return;
        }

        try
        {
            selected.Action();
        }
        catch (ArgumentException ex)
        {
            ShowError(ex.Message);
        }
        catch (DataStorageException ex)
        {
            ShowError(ex.Message + " Зміни могли не зберегтися.");
        }
    }

    private static void WriteColored(string message, ConsoleColor color)
    {
        ConsoleColor previous = Console.ForegroundColor;
        Console.ForegroundColor = color;
        Console.WriteLine(message);
        Console.ForegroundColor = previous;
    }
}
