using PersonalFinanceManager.Enums;

namespace PersonalFinanceManager.UI;

public static class DisplayNames
{
    public static string Of(TransactionType type)
    {
        return type == TransactionType.Income ? "Дохід" : "Витрата";
    }

    public static string Of(PaymentMethod method)
    {
        return method switch
        {
            PaymentMethod.Cash => "Готівка",
            PaymentMethod.Card => "Картка",
            PaymentMethod.BankTransfer => "Переказ",
            _ => "Інше"
        };
    }

    public static string Of(SortField field)
    {
        return field switch
        {
            SortField.Amount => "Сума",
            SortField.Category => "Категорія",
            _ => "Дата"
        };
    }
}
