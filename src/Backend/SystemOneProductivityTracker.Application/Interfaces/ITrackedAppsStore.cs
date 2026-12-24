using SystemOneProductivityTracker.Domain.Entities;
using SystemOneProductivityTracker.Domain.Enums;

namespace SystemOneProductivityTracker.Application.Interfaces
{
    public interface ITrackedAppStore
    {
        bool TryGet(string userId, string processName, out TrackedApp app);     
        Task<TrackedApp> GetOrCreateAsync(string userId, string processName, string? displayName, CancellationToken ct);
        Task LoadForUserAsync(string userId, CancellationToken ct);              
        Task SetCategoryAsync(string trackedAppId, string categoryId, CategorySource source, double? confidence, CancellationToken ct);
        Task SetAlwaysAllowedAsync(string trackedAppId, bool value, CancellationToken ct);
        void Clear();                                                              
        event Action<TrackedApp>? Changed;
    }
}
