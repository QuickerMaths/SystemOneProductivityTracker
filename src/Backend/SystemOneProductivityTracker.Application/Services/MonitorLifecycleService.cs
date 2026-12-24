using System.Diagnostics;
using SystemOneProductivityTracker.Application.Interfaces;

namespace SystemOneProductivityTracker.Application.Services;

public sealed class MonitorLifecycleService : IDisposable
{
    private readonly IAuthService _authService;
    private readonly IBlockScheduleService _blockSchedule;
    private readonly ActivityMonitorService _monitor;
    private readonly SessionRecorderService _recorder;
    private readonly ITrackedAppStore _trackedApps;
    private readonly CancellationTokenSource _stop = new();
    private readonly SemaphoreSlim _reconcileLock = new(1, 1);
    private readonly SemaphoreSlim _wakeSignal = new(0, 1);

    private bool _monitorWasRunning;
    private string? _loadedUserId;

    public MonitorLifecycleService(
        IAuthService authService,
        IBlockScheduleService blockSchedule,
        ActivityMonitorService monitor,
        SessionRecorderService recorder,
        ITrackedAppStore trackedApps)
    {
        _authService = authService;
        _blockSchedule = blockSchedule;
        _monitor = monitor;
        _recorder = recorder;
        _trackedApps = trackedApps;

        _authService.AuthenticationStateChanged += OnAuthenticationStateChanged;
        _blockSchedule.ScheduleChanged += OnScheduleChanged;
    }

    private void OnScheduleChanged() => Wake();
    private void OnAuthenticationStateChanged() => Wake();

    private void Wake()
    {
        try
        {
            _wakeSignal.Release();
        }
        catch (SemaphoreFullException)
        {
        }
    }

    public async Task RunScheduleChecksAsync(CancellationToken cancellationToken)
    {
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, _stop.Token);

        while(!linked.IsCancellationRequested)
        {
            Debug.WriteLine("Running schedule checks...");
            await ReconcileAsync(linked.Token);

            var now = DateTime.Now;
            var nextTransition = _authService.IsAuthenticated
                ? await _blockSchedule.GetNextTransitionAsync(now, linked.Token)
                : null;

            var wait = nextTransition is { } transition
                ? transition - now
                : TimeSpan.FromMinutes(5);

            if (wait <= TimeSpan.Zero || wait > TimeSpan.FromMinutes(5))
            {
                wait = TimeSpan.FromMinutes(5);
            }

            await _wakeSignal.WaitAsync(wait, linked.Token);
        }
    }

    public void NotifyScheduleChanged() => Wake();

    private async Task ReconcileAsync(CancellationToken cancellationToken)
    {
        await _reconcileLock.WaitAsync(cancellationToken);

        try
        {
            var userId = _authService.CurrentUserId;

            if(!_authService.IsAuthenticated || userId is null)
            {
                _monitor.Stop();

                if(_monitorWasRunning)
                {
                    await _recorder.FlushCurrentSessionToDbAsync(cancellationToken);
                }

                _monitorWasRunning = false;
                _loadedUserId = null;
                _trackedApps.Clear();
                return;
            }

            if(_loadedUserId != userId)
            {
                await _trackedApps.LoadForUserAsync(userId, cancellationToken);
                _loadedUserId = userId;
            }

            var activeBlock = await _blockSchedule.RefreshActiveAsync(DateTime.Now, cancellationToken);

            if(activeBlock is not null)
            {
                Debug.WriteLine($"Active block: {activeBlock.Block.Title} ({activeBlock.Start} - {activeBlock.End})");
                _monitor.Start();
                _monitorWasRunning = true;
            }
            else
            {
                _monitor.Stop();

                if(_monitorWasRunning)
                {
                    await _recorder.FlushCurrentSessionToDbAsync(cancellationToken);
                }

                _monitorWasRunning = false;
            }
        }
        finally
        {
            _reconcileLock.Release();
        }
    }

    public void Dispose()
    {
        _authService.AuthenticationStateChanged -= OnAuthenticationStateChanged;
        _blockSchedule.ScheduleChanged -= OnScheduleChanged;
        _stop.Cancel();
        _stop.Dispose();
        _reconcileLock.Dispose();
    }
}
