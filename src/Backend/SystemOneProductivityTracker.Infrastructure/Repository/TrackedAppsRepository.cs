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

    public async Task<List<TrackedApp>> LoadTrackedAppsAsync(string userId)
    {
        await using var db = await _contextFactory.CreateDbContextAsync();
        return await db.TrackedApps
            .Where(x => x.UserId == userId)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task AddTrackedAppAsync(TrackedApp trackedApp)
    {
        await using var db = await _contextFactory.CreateDbContextAsync();
        db.TrackedApps.Add(trackedApp);
        await db.SaveChangesAsync();
    }
}
