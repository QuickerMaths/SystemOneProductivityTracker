using Microsoft.EntityFrameworkCore;
using SystemOneProductivityTracker.Application.Interfaces;
using SystemOneProductivityTracker.Domain.Entities;
using SystemOneProductivityTracker.Infrastructure.Persistence;

namespace SystemOneProductivityTracker.Infrastructure.Repository;

public sealed class PlannedBlocksRepository : IPlannedBlockRepository
{
    private readonly IDbContextFactory<SystemOneProductivityTrackerDbContext> _contextFactory;

    public PlannedBlocksRepository(IDbContextFactory<SystemOneProductivityTrackerDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<List<PlannedBlock>> LoadPlannedBlocksAsync(string? userId, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        if (userId is null)
            return [];

        await using var db = await _contextFactory.CreateDbContextAsync(cancellationToken);
        return await db.PlannedBlocks
            .AsNoTracking()
            .Include(b => b.Days)
            .Where(b => b.UserId == userId)
            .Where(b => b.StartDate <= to)
            .Where(b => b.RepeatUntil == null || b.RepeatUntil >= from)
            .ToListAsync(cancellationToken);
    }

    public async Task AddPlannedBlockAsync(PlannedBlock plannedBlock, CancellationToken cancellationToken)
    {
        await using var db = await _contextFactory.CreateDbContextAsync(cancellationToken);
        db.PlannedBlocks.Add(plannedBlock);
        await db.SaveChangesAsync(cancellationToken);
    }
}
