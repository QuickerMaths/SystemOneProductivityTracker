using SystemOneProductivityTracker.Domain.Entities;

namespace SystemOneProductivityTracker.Application.Interfaces;

public interface ITrackedAppRepository
{
    Task<List<TrackedApp>> LoadTrackedAppsAsync(string userId, CancellationToken ct);
    Task<List<TrackedApp>> LoadAlwaysAllowedTrackedAppsForCurrentBlockAsync(string userId, CancellationToken ct);
    Task AddTrackedAppAsync(TrackedApp trackedApp, CancellationToken ct);
    Task UpdateTrackedAppAsync(TrackedApp trackedApp, CancellationToken ct);
}
