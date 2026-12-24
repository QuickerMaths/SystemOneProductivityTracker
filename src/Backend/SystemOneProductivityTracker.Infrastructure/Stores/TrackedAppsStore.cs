using System.Diagnostics;
using SystemOneProductivityTracker.Application.Interfaces;
using SystemOneProductivityTracker.Domain.Entities;
using SystemOneProductivityTracker.Domain.Enums;

namespace SystemOneProductivityTracker.Infrastructure.Stores
{
    public sealed class TrackedAppsStore : ITrackedAppStore
    {
        private readonly Dictionary<string, TrackedApp> _trackedAppsCache = new(StringComparer.OrdinalIgnoreCase);
        private readonly ITrackedAppRepository _trackedAppRepository;

        public TrackedAppsStore(ITrackedAppRepository trackedAppRepository)
        {
            _trackedAppRepository = trackedAppRepository;
        }

        // TODO: consume in the WPF viewmodels
        public event Action<TrackedApp>? Changed;

        public void Clear()
        {
            _trackedAppsCache.Clear();
        }

        public async Task<TrackedApp> GetOrCreateAsync(string userId, string processName, string? displayName, CancellationToken cancellationToken)
        {
            if (_trackedAppsCache.TryGetValue(processName, out var existingApp))
                return existingApp;

            var newApp = new TrackedApp
            {
                UserId = userId,
                ProcessName = processName,
                DisplayName = displayName,
                IsAlwaysAllowed = false,
                AppCategoryId = null
            };

            await _trackedAppRepository.AddTrackedAppAsync(newApp, cancellationToken);
            Debug.WriteLine($"New tracked app: {displayName ?? processName}");

            _trackedAppsCache[newApp.ProcessName] = newApp;
            return newApp;
        }

        public async Task LoadForUserAsync(string userId, CancellationToken ct)
        {
            var userApps = await _trackedAppRepository.LoadTrackedAppsAsync(userId, ct);

            Clear();
            foreach (var app in userApps)
            {
                _trackedAppsCache[app.ProcessName] = app;
            }

            Debug.WriteLine($"Loaded {_trackedAppsCache.Count} known apps");
        }

        public async Task SetAlwaysAllowedAsync(string trackedAppId, bool value, CancellationToken ct)
        {
            if (_trackedAppsCache.TryGetValue(trackedAppId, out var app))
            {
                app.IsAlwaysAllowed = value;
                await _trackedAppRepository.UpdateTrackedAppAsync(app, ct);

                Changed?.Invoke(app);
            }
        }

        public async Task SetCategoryAsync(string trackedAppId, string categoryId, CategorySource source, double? confidence, CancellationToken ct)
        {
            if (_trackedAppsCache.TryGetValue(trackedAppId, out var app))
            {
                app.AppCategoryId = categoryId;
                app.CategorySource = source;
                app.CategoryConfidence = confidence;
                await _trackedAppRepository.UpdateTrackedAppAsync(app, ct);

                Changed?.Invoke(app);
            }
        }

        public bool TryGet(string userId, string processName, out TrackedApp app)
        {
            return _trackedAppsCache.TryGetValue(processName, out app) && app.UserId == userId;
        }
    }
}
