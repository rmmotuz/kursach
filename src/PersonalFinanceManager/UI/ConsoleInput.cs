using System.Globalization;

namespace PersonalFinanceManager.UI;

public delegate bool InputParser<T>(string text, out T value);

public static class ConsoleInput
{
    public const string ClearValueMark = "-";

    public static string ReadRawLine()
    {
        string? line = Console.ReadLine();
        if (line == null)
        {
            throw new EndOfStreamException("Введення завершено.");
        }

        return line;
    }

    public static string ReadText(string prompt, string? defaultValue, bool required)
    {
        while (true)
        {
            Console.Write(BuildPrompt(prompt, defaultValue));
            string input = ReadRawLine().Trim();

            if (input == ClearValueMark && !required)
            {
                return string.Empty;
            }

            if (input.Length > 0)
            {
                return input;
            }

            if (defaultValue != null || !required)
            {
                return defaultValue ?? string.Empty;
            }

            ConsoleHelper.ShowError("значення не може бути порожнім.");
        }
    }

    public static int ReadNumber(string prompt, int min, int max)
    {
        InputParser<int> parser = (string text, out int value) =>
            int.TryParse(text, out value) && value >= min && value <= max;

        return ReadValue(prompt, parser, $"введіть ціле число від {min} до {max}.", null, null);
    }

    public static decimal ReadAmount(string prompt, decimal? defaultValue)
    {
        return ReadValue<decimal>(prompt, TryParseAmount, "введіть додатне число, наприклад 150 або 99,90.",
            defaultValue, defaultValue?.ToString("0.00"));
    }

    public static decimal? ReadOptionalAmount(string prompt)
    {
        return ReadOptionalValue<decimal>(prompt, TryParseAmount, "введіть додатне число або залиште порожнім.");
    }

    public static DateTime ReadDate(string prompt, string dateFormat, DateTime? defaultValue)
    {
        return ReadValue(prompt, CreateDateParser(dateFormat), $"введіть дату у форматі {dateFormat}.",
            defaultValue, defaultValue?.ToString(dateFormat));
    }

    public static DateTime? ReadOptionalDate(string prompt, string dateFormat)
    {
        return ReadOptionalValue(prompt, CreateDateParser(dateFormat),
            $"введіть дату у форматі {dateFormat} або залиште порожнім.");
    }

    public static TEnum ReadEnum<TEnum>(string prompt, Func<TEnum, string> getDisplayName, TEnum? defaultValue)
        where TEnum : struct, Enum
    {
        TEnum[] values = Enum.GetValues<TEnum>();
        for (int i = 0; i < values.Length; i++)
        {
            Console.WriteLine($"  {i + 1}. {getDisplayName(values[i])}");
        }

        InputParser<int> parser = (string text, out int value) =>
            int.TryParse(text, out value) && value >= 1 && value <= values.Length;

        int? defaultNumber = defaultValue.HasValue ? Array.IndexOf(values, defaultValue.Value) + 1 : null;
        string? defaultText = defaultValue.HasValue ? getDisplayName(defaultValue.Value) : null;

        int number = ReadValue(prompt, parser, $"введіть число від 1 до {values.Length}.", defaultNumber, defaultText);
        return values[number - 1];
    }

    public static string ReadCategory(List<string> categories, string? defaultValue)
    {
        Console.WriteLine("Стандартні категорії:");
        for (int i = 0; i < categories.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {categories[i]}");
        }

        string input = ReadText("Номер категорії або назва нової", defaultValue, required: true);

        bool isNumber = int.TryParse(input, out int number);
        if (isNumber && number >= 1 && number <= categories.Count)
        {
            return categories[number - 1];
        }

        return input;
    }

    public static bool Confirm(string prompt)
    {
        string answer = ReadText(prompt + " (т/н)", null, required: false).ToLower();
        return answer == "т" || answer == "так" || answer == "y" || answer == "yes";
    }

    private static T ReadValue<T>(string prompt, InputParser<T> parser, string errorMessage,
        T? defaultValue, string? defaultText) where T : struct
    {
        while (true)
        {
            Console.Write(BuildPrompt(prompt, defaultText));
            string input = ReadRawLine().Trim();

            if (input.Length == 0 && defaultValue.HasValue)
            {
                return defaultValue.Value;
            }

            if (parser(input, out T value))
            {
                return value;
            }

            ConsoleHelper.ShowError(errorMessage);
        }
    }

    private static T? ReadOptionalValue<T>(string prompt, InputParser<T> parser, string errorMessage)
        where T : struct
    {
        while (true)
        {
            Console.Write($"{prompt} [Enter = пропустити]: ");
            string input = ReadRawLine().Trim();

            if (input.Length == 0)
            {
                return null;
            }

            if (parser(input, out T value))
            {
                return value;
            }

            ConsoleHelper.ShowError(errorMessage);
        }
    }

    private static string BuildPrompt(string prompt, string? defaultText)
    {
        return defaultText == null ? $"{prompt}: " : $"{prompt} [Enter = {defaultText}]: ";
    }

    private static bool TryParseAmount(string text, out decimal value)
    {
        string normalized = text.Replace(',', '.');
        bool parsed = decimal.TryParse(normalized, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out value);
        return parsed && value > 0;
    }

    private static InputParser<DateTime> CreateDateParser(string dateFormat)
    {
        return (string text, out DateTime value) =>
            DateTime.TryParseExact(text, dateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out value);
    }
}
