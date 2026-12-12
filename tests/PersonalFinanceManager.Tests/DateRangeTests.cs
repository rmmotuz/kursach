using PersonalFinanceManager.Utilities;

namespace PersonalFinanceManager.Tests;

[TestFixture]
public class DateRangeTests
{
    [Test]
    public void Constructor_EndBeforeStart_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new DateRange(new DateTime(2026, 12, 10), new DateTime(2026, 12, 1)));
    }

    [Test]
    public void Contains_IgnoresTimeOfDay()
    {
        DateRange range = DateRange.ForDay(new DateTime(2026, 12, 12));

        Assert.That(range.Contains(new DateTime(2026, 12, 12, 23, 59, 0)), Is.True);
        Assert.That(range.Contains(new DateTime(2026, 12, 13)), Is.False);
    }

    [Test]
    public void ForWeek_StartsOnMondayEndsOnSunday()
    {
        DateRange week = DateRange.ForWeek(new DateTime(2026, 12, 12));

        Assert.That(week.Start, Is.EqualTo(new DateTime(2026, 12, 7)));
        Assert.That(week.End, Is.EqualTo(new DateTime(2026, 12, 13)));
    }

    [Test]
    public void ForWeek_SundayBelongsToPreviousMonday()
    {
        DateRange week = DateRange.ForWeek(new DateTime(2026, 12, 13));

        Assert.That(week.Start, Is.EqualTo(new DateTime(2026, 12, 7)));
    }

    [Test]
    public void ForMonth_February_HasCorrectLastDay()
    {
        DateRange month = DateRange.ForMonth(new DateTime(2028, 2, 10));

        Assert.That(month.Start, Is.EqualTo(new DateTime(2028, 2, 1)));
        Assert.That(month.End, Is.EqualTo(new DateTime(2028, 2, 29)));
    }
}
