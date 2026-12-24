using SystemOneProductivityTracker.Domain.Entities;

namespace SystemOneProductivityTracker.Application.Interfaces
{
    public record BlockOccurrence(PlannedBlock Block, DateTime Start, DateTime End);
    public interface IBlockScheduleService
    {
        BlockOccurrence? currentBlock { get; }
        List<AppCategory>? allowedCategories { get; }
        List<TrackedApp>? alwaysAllowedApps { get; }
        Task<BlockOccurrence?> RefreshActiveAsync(DateTime localNow, CancellationToken cancellationToken);
        Task<bool> CanModifyAsync(PlannedBlock block, DateTime localNow, CancellationToken cancellationToken);
        Task<List<PlannedBlock>> LoadBlocksAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken);
        Task<BlockOccurrence?> FindOverlapAsync(PlannedBlock candidate, CancellationToken cancellationToken);
    }
}
