using SystemOneProductivityTracker.Application.Interfaces;
using SystemOneProductivityTracker.Domain.Entities;

namespace SystemOneProductivityTracker.Application.Services;

public sealed class BlockScheduleService : IBlockScheduleService
{
    private readonly IPlannedBlockRepository _plannedBlockRepository;
    private readonly IAuthService _auth;

    public BlockScheduleService(IPlannedBlockRepository plannedBlockRepository, IAuthService auth)
    {
        _plannedBlockRepository = plannedBlockRepository;
        _auth = auth;
    }

    public async Task<BlockOccurrence?> GetActiveAsync(DateTime localNow)
    {
        var today = DateOnly.FromDateTime(localNow);
        var blocks = await LoadBlocksAsync(today.AddDays(-1), today);

        return blocks
            .SelectMany(b => BlockOccurrences.InRange(b, today.AddDays(-1), today))
            .FirstOrDefault(o => o.Start <= localNow && localNow < o.End);
    }

    public async Task<bool> CanModifyAsync(PlannedBlock block, DateTime localNow)
    {
        var active = await GetActiveAsync(localNow);
        return active?.Block.PlannedBlockId != block.PlannedBlockId;
    }

    public async Task<BlockOccurrence?> FindOverlapAsync(PlannedBlock candidate)
    {
        var others = await LoadBlocksAsync(DateOnly.MinValue, DateOnly.MaxValue);

        foreach (var other in others.Where(o => o.PlannedBlockId != candidate.PlannedBlockId))
        {
            var m = candidate.StartDate > other.StartDate ? candidate.StartDate : other.StartDate;
            var from = m.AddDays(-1);
            var to = m.AddDays(7);

            var mine = BlockOccurrences.InRange(candidate, from, to).ToList();
            var theirs = BlockOccurrences.InRange(other, from, to);

            var clash = theirs.FirstOrDefault(t => mine.Any(a => a.Start < t.End && t.Start < a.End));
            if (clash is not null) return clash;
        }
        return null;
    }

    public Task<List<PlannedBlock>> LoadBlocksAsync(DateOnly from, DateOnly to)
    {
        return _plannedBlockRepository.LoadPlannedBlocksAsync(_auth.CurrentUserId, from, to);
    }
}
