using SystemOneProductivityTracker.Domain.Entities;

namespace SystemOneProductivityTracker.Application.Interfaces;

public interface ITrackedAppRepository
{
    Task<List<TrackedApp>> LoadTrackedAppsAsync(string userId);
    Task AddTrackedAppAsync(TrackedApp trackedApp);
}
