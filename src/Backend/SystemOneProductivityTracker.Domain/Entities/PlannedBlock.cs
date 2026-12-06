using SystemOneProductivityTracker.Domain.Enums;

namespace SystemOneProductivityTracker.Domain.Entities;

public sealed class PlannedBlock
{
    public string PlannedBlockId { get; set; } = Guid.NewGuid().ToString();
    public required string Title { get; set; }
    public required DateOnly StartDate { get; set; }
    public required TimeOnly StartTime { get; set; }
    public required TimeOnly EndTime { get; set; }
    public RecurrenceType RecurrenceType { get; set; } = RecurrenceType.None;
    public DateOnly? RepeatUntil { get; set; }
    public required EnforcementMode StrictMode { get; set; }

    #region Relations
    public required string UserId { get; set; }
    public ICollection<AppCategory> AllowedCategories { get; set; } = new List<AppCategory>();
    public ICollection<TrackedApp> AllowedApps { get; set; } = new List<TrackedApp>();
    public ICollection<PlannedBlockDay> Days { get; set; } = new List<PlannedBlockDay>();
    public ICollection<BlockEvent> BlockEvents { get; set; } = new List<BlockEvent>();
    #endregion
}