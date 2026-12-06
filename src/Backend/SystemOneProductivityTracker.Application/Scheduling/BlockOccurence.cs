using SystemOneProductivityTracker.Application.Interfaces;
using SystemOneProductivityTracker.Domain.Entities;
using SystemOneProductivityTracker.Domain.Enums;

public static class BlockOccurrences
{
    public static BlockOccurrence? ForDate(PlannedBlock b, DateOnly date)
    {
        if (date < b.StartDate)
        {
            return null;
        }

        if (b.RepeatUntil is { } until && date > until)
        {
            return null;
        }

        var occurs = b.RecurrenceType switch
        {
            RecurrenceType.None => date == b.StartDate,
            RecurrenceType.Daily => true,
            RecurrenceType.Weekly => b.Days.Any(d => d.DayOfWeek == date.DayOfWeek),
            _ => false
        };
        if (!occurs)
        {
            return null;
        }

        var start = date.ToDateTime(b.StartTime);
        var end = date.ToDateTime(b.EndTime);
        if (b.EndTime < b.StartTime)
        {
            end = end.AddDays(1);
        }

        return new BlockOccurrence(b, start, end);
    }

    public static IEnumerable<BlockOccurrence> InRange(PlannedBlock b, DateOnly from, DateOnly to)
    {
        for (var d = from; d <= to; d = d.AddDays(1))
        {
            if (ForDate(b, d) is { } o)
            {
                yield return o;
            }
        }
    }
}