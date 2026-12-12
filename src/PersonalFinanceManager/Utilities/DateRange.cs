namespace PersonalFinanceManager.Utilities;

public readonly struct DateRange
{
    private const int DaysInWeek = 7;

    public DateTime Start { get; }

    public DateTime End { get; }

    public DateRange(DateTime start, DateTime end)
    {
        if (end.Date < start.Date)
        {
            throw new ArgumentException("Дата кінця періоду не може бути раніше за дату початку.");
        }

        Start = start.Date;
        End = end.Date;
    }

    public bool Contains(DateTime date)
    {
        return date.Date >= Start && date.Date <= End;
    }

    public static DateRange ForDay(DateTime day)
    {
        return new DateRange(day, day);
    }

    public static DateRange ForWeek(DateTime day)
    {
        int daysFromMonday = (DaysInWeek + (day.DayOfWeek - DayOfWeek.Monday)) % DaysInWeek;
        DateTime monday = day.Date.AddDays(-daysFromMonday);
        return new DateRange(monday, monday.AddDays(DaysInWeek - 1));
    }

    public static DateRange ForMonth(DateTime day)
    {
        var firstDay = new DateTime(day.Year, day.Month, 1);
        return new DateRange(firstDay, firstDay.AddMonths(1).AddDays(-1));
    }

    public string ToString(string dateFormat)
    {
        return $"{Start.ToString(dateFormat)} – {End.ToString(dateFormat)}";
    }
}
