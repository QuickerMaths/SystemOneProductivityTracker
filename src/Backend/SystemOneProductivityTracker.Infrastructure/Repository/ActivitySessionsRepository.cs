using Microsoft.EntityFrameworkCore;
using SystemOneProductivityTracker.Application.Interfaces;
using SystemOneProductivityTracker.Domain.Entities;
using SystemOneProductivityTracker.Infrastructure.Persistence;

namespace SystemOneProductivityTracker.Infrastructure.Repository;

public sealed class ActivitySessionsRepository : IActivitySessionRepository
{
    private readonly IDbContextFactory<SystemOneProductivityTrackerDbContext> _contextFactory;

    public ActivitySessionsRepository(IDbContextFactory<SystemOneProductivityTrackerDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task SaveActivitySessionAsync(ActivitySession session)
    {
        await using var db = await _contextFactory.CreateDbContextAsync();
        db.ActivitySessions.Add(session);
        await db.SaveChangesAsync();
    }
}
