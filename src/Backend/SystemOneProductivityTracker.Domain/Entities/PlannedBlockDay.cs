namespace SystemOneProductivityTracker.Domain.Entities;

public sealed class PlannedBlockDay
{
    public required string PlannedBlockId { get; set; }
    public required DayOfWeek DayOfWeek { get; set; }

    public PlannedBlock? PlannedBlock { get; set; }
}