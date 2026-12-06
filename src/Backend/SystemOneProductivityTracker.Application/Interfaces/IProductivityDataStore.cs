using SystemOneProductivityTracker.Domain.Entities;

namespace SystemOneProductivityTracker.Application.Interfaces;

public interface IProductivityDataStore
{
    Task<List<PlannedBlock>> LoadPlannedBlocksAsync(string? userId, DateOnly from, DateOnly to);
    Task<List<TrackedApp>> LoadTrackedAppsAsync(string userId);
    Task AddTrackedAppAsync(TrackedApp trackedApp);
    Task SaveActivitySessionAsync(ActivitySession session);
}
