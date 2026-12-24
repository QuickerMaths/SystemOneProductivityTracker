using Microsoft.EntityFrameworkCore;
using SystemOneProductivityTracker.Application.Interfaces;
using SystemOneProductivityTracker.Domain.Entities;
using SystemOneProductivityTracker.Infrastructure.Persistence;

namespace SystemOneProductivityTracker.Infrastructure.Repository;

public sealed class TrackedAppsRepository : ITrackedAppRepository
{
    private readonly IDbContextFactory<SystemOneProductivityTrackerDbContext> _contextFactory;

    public TrackedAppsRepository(IDbContextFactory<SystemOneProductivityTrackerDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<List<TrackedApp>> LoadTrackedAppsAsync(string userId, CancellationToken ct)
    {
        await using var db = await _contextFactory.CreateDbContextAsync(ct);
        return await db.TrackedApps
            .Where(x => x.UserId == userId)
            .AsNoTracking()
            .ToListAsync(ct);
    }

    public async Task AddTrackedAppAsync(TrackedApp trackedApp, CancellationToken ct)
    {
        await using var db = await _contextFactory.CreateDbContextAsync(ct);
        db.TrackedApps.Add(trackedApp);
        await db.SaveChangesAsync(ct);
    }

    public async Task<List<TrackedApp>> LoadAlwaysAllowedTrackedAppsForCurrentBlockAsync(string userId, CancellationToken ct)
    {
        await using var db = await _contextFactory.CreateDbContextAsync(ct);
        return await db.TrackedApps
            .AsNoTracking()
            .Where(x => x.UserId == userId)
            .Where(x => x.IsAlwaysAllowed)
            .ToListAsync(ct);
    }

    public async Task UpdateTrackedAppAsync(TrackedApp trackedApp, CancellationToken ct)
    {
        await using var db = await _contextFactory.CreateDbContextAsync(ct);
        db.TrackedApps.Update(trackedApp);
        await db.SaveChangesAsync(ct);
    }
}
