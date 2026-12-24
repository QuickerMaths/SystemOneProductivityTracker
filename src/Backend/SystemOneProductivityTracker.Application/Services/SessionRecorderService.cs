using System.Diagnostics;
using SystemOneProductivityTracker.Application.Interfaces;
using SystemOneProductivityTracker.Domain.Entities;

namespace SystemOneProductivityTracker.Application.Services;

public sealed class SessionRecorderService : IDisposable
{
    private readonly ActivityMonitorService _monitor;
    private readonly IAuthService _authService;
    private readonly ITrackedAppStore _trackedAppStore;
    private readonly IActivitySessionRepository _activitySessionRepository;
    private readonly SemaphoreSlim _syncLock = new(1, 1);
    private readonly CancellationTokenSource _lifetimeCancellation = new();
    private readonly CancellationToken _lifetimeToken;
    private readonly object _stateLock = new();
    private ActivitySession? _currentSession;
    private string? _currentProcessName;

    //TODO: tylko test ui, usunac
    public event Action<string, TimeSpan>? CurrentActivityUpdated;

    public SessionRecorderService(
        ActivityMonitorService monitor,
        IAuthService authService,
        ITrackedAppStore trackedAppStore,
        IActivitySessionRepository activitySessionRepository)
    {
        _monitor = monitor;
        _authService = authService;
        _trackedAppStore = trackedAppStore;
        _activitySessionRepository = activitySessionRepository;
        _lifetimeToken = _lifetimeCancellation.Token;

        _monitor.SpanshotCaptured += OnSnapShotCaptured;
    }

    private async void OnSnapShotCaptured(ActiveWindowSnapshot snapshot)
    {
        if (!_authService.IsAuthenticated || _authService.CurrentUserId is null)
            return;

        var cancellationToken = _lifetimeToken;
        var lockAcquired = false;

        try
        {
            lockAcquired = await _syncLock.WaitAsync(0, cancellationToken);
            if (!lockAcquired)
                return;

            if (snapshot.IsIdle)
            {
                if (_currentSession is not null)
                    await FlushCurrentSessionToDbAsync(cancellationToken);
                CurrentActivityUpdated?.Invoke("Idle", TimeSpan.Zero);
                return;
            }

            if (_currentSession is not null
                && string.Equals(_currentProcessName, snapshot.ProcessName, StringComparison.OrdinalIgnoreCase))
            {
                _currentSession.EndedAt = DateTime.UtcNow;
                _currentSession.WindowTitle = snapshot.WindowTitle ?? _currentSession.WindowTitle;

                var elapsed = _currentSession.EndedAt - _currentSession.StartedAt;
                CurrentActivityUpdated?.Invoke(snapshot.DisplayName ?? snapshot.ProcessName, elapsed);
                return;
            }

            if (_currentSession is not null)
                await FlushCurrentSessionToDbAsync(cancellationToken);

            var trackedApp = await _trackedAppStore.GetOrCreateAsync(_authService.CurrentUserId, snapshot.ProcessName, snapshot.DisplayName, cancellationToken);

            var now = DateTime.UtcNow;
            _currentProcessName = snapshot.ProcessName;
            _currentSession = new ActivitySession
            {
                UserId = _authService.CurrentUserId,
                TrackedAppId = trackedApp.TrackedAppId,
                WindowTitle = snapshot.WindowTitle,
                StartedAt = now,
                EndedAt = now
            };

            CurrentActivityUpdated?.Invoke(trackedApp.DisplayName ?? trackedApp.ProcessName, TimeSpan.Zero);
        }
        catch (OperationCanceledException) when (_lifetimeCancellation.IsCancellationRequested)
        {
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"er: {ex.Message}");
        }
        finally
        {
            if (lockAcquired)
                _syncLock.Release();
        }
    }

    public async Task FlushCurrentSessionToDbAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var snapshot = DetachSessionToFlush();
        if (snapshot is null) return;

        var (sessionToFlush, processName) = snapshot.Value;
        try
        {
            await _activitySessionRepository.SaveActivitySessionAsync(sessionToFlush, cancellationToken);
            Debug.WriteLine("Session flushed");
        }
        catch
        {
            lock (_stateLock)
            {
                if (_currentSession is null)
                {
                    _currentSession = sessionToFlush;
                    _currentProcessName = processName;
                }
            }

            throw;
        }

        (ActivitySession Session, string ProcessName)? DetachSessionToFlush()
        {
            lock (_stateLock)
            {
                if (_currentSession is null || _currentProcessName is null) return null;
                if ((_currentSession.EndedAt - _currentSession.StartedAt).TotalSeconds < 2) return null;

                var result = (_currentSession, _currentProcessName);
                _currentSession = null;
                _currentProcessName = null;
                return result;
            }
        }
    }

    public void Dispose()
    {
        _monitor.SpanshotCaptured -= OnSnapShotCaptured;
        _lifetimeCancellation.Cancel();
    }
}
