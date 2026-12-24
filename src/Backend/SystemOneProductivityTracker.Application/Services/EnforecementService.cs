using System.Diagnostics;
using SystemOneProductivityTracker.Application.Interfaces;
using SystemOneProductivityTracker.Domain.Entities;
using SystemOneProductivityTracker.Domain.Enums;

namespace SystemOneProductivityTracker.Application.Services
{
    public sealed class EnforecementService
    {
        private IAuthService _authService;
        private readonly ActivityMonitorService _activityMonitorSerivce;
        private readonly IBlockScheduleService _blockScheduleService;
        private readonly IJevClassficationService _classificationService;
        private readonly ITrackedAppStore _trackedAppStore;
        private readonly CancellationTokenSource _cts = new();
        private readonly CancellationToken _ct;

        public EnforecementService(IAuthService authService, 
            ActivityMonitorService activityMonitorService, 
            IBlockScheduleService blockScheduleService,
            IJevClassficationService classificationService, 
            ITrackedAppStore trackedAppStore, 
            IPlannedBlockRepository plannedBlockRepository)
        {
            _authService = authService;
            _activityMonitorSerivce = activityMonitorService;
            _blockScheduleService = blockScheduleService;
            _classificationService = classificationService;
            _trackedAppStore = trackedAppStore;
            _ct = _cts.Token;

            _activityMonitorSerivce.SpanshotCaptured += OnSpanshotCaptured;
            _classificationService.AppClassified += OnAppClassified;
        }

        private async void OnSpanshotCaptured(ActiveWindowSnapshot obj)
        {
            var isAuthenticated = _authService.IsAuthenticated;

            if (_blockScheduleService.currentBlock is null || !isAuthenticated)
            {
                return;
            }

            var cacheHit = TryProcessRequestFromCache(obj);

            if (!cacheHit)
            {
                var request = new JevClassificationRequest()
                {
                    ProcessName = obj.ProcessName
                };

                // await _classificationService.ClassifyAppAsync(request, _blockScheduleService.currentBlock, _blockScheduleService.allowedCategories, _ct);
            }
        }

        private void OnAppClassified(JevClassificationResult result)
        {
            Debug.WriteLine("App classified: " + result.classification);
        }

        private bool TryProcessRequestFromCache(ActiveWindowSnapshot snapshot)
        {
            Debug.WriteLine($"Checking cache for process {snapshot.ProcessName}...");

            if (CheckIfAppIsAlwaysAllowed())
            {
                Debug.WriteLine($"Process {snapshot.ProcessName} is always allowed.");
                return true;
            }

            if (CheckIfAppBelongsToAllowedCategory(snapshot))
            {
                Debug.WriteLine($"Process {snapshot.ProcessName} is allowed in current block.");
                return true;
            }

            return false;

            bool CheckIfAppBelongsToAllowedCategory(ActiveWindowSnapshot snapshot)
            {
                if(_trackedAppStore.TryGet(_authService.CurrentUserId!, snapshot.ProcessName, out TrackedApp app))
                {
                    
                    if(app.CategoryConfidence > ConfidenceScore.High)
                    {
                        return _blockScheduleService.allowedCategories?.Any(x => x.Name == app.AppCategory?.Name) ?? false;
                    }

                    return false;
                }

                return false;
            }

            bool CheckIfAppIsAlwaysAllowed()
            {
                return _blockScheduleService.alwaysAllowedApps?.Any(x => x.ProcessName == snapshot.ProcessName) ?? false;
            }
        }
    }
}
