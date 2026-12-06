using Microsoft.EntityFrameworkCore;
using SystemOneProductivityTracker.Application.Interfaces;
using SystemOneProductivityTracker.Domain.Entities;
using SystemOneProductivityTracker.Infrastructure.Persistence;

namespace SystemOneProductivityTracker.Infrastructure.Services;

public sealed class ProductivityDataStore : IProductivityDataStore
{
    private readonly IDbContextFactory<SystemOneProductivityTrackerDbContext> _contextFactory;

    public ProductivityDataStore(IDbContextFactory<SystemOneProductivityTrackerDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<List<PlannedBlock>> LoadPlannedBlocksAsync(string? userId, DateOnly from, DateOnly to)
    {
        if (userId is null)
            return [];

        await using var db = await _contextFactory.CreateDbContextAsync();
        return await db.PlannedBlocks
            .AsNoTracking()
            .Include(b => b.Days)
            .Where(b => b.UserId == userId)
            .Where(b => b.StartDate <= to)
            .Where(b => b.RepeatUntil == null || b.RepeatUntil >= from)
            .ToListAsync();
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

    public async Task SaveActivitySessionAsync(ActivitySession session)
    {
        await using var db = await _contextFactory.CreateDbContextAsync();
        db.ActivitySessions.Add(session);
        await db.SaveChangesAsync();
    }
}
