using SystemOneProductivityTracker.Domain.Enums;

namespace SystemOneProductivityTracker.Domain.Entities;

public sealed class BlockEvent
{
    public string BlockEventId { get; set; } = Guid.NewGuid().ToString();
    public required DateTime OccurredAt { get; set; }
    public required EnforcementMode ActionType { get; set; }
    public bool NotificationShown { get; set; }

    #region Relations
    public required string UserId { get; set; }
    public string? PlannedBlockId { get; set; }
    public PlannedBlock? PlannedBlock { get; set; }
    public required string TrackedAppId { get; set; }
    public TrackedApp TrackedApp { get; set; } = null!;
    #endregion
}