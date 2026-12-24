using System.Diagnostics;
using System.Net.WebSockets;
using SystemOneProductivityTracker.Application.Interfaces;
using SystemOneProductivityTracker.Domain.Entities;
using SystemOneProductivityTracker.Domain.Enums;

namespace SystemOneProductivityTracker.Application.Services;

public sealed class BlockScheduleService : IBlockScheduleService
{
    private readonly IPlannedBlockRepository _plannedBlockRepository;
    private readonly IAuthService _authService;
    public List<AppCategory>? allowedCategories { get; private set; }
    public List<TrackedApp>? alwaysAllowedApps { get; private set; }
    public BlockOccurrence? currentBlock { get; private set; }

    public event Action? ScheduleChanged;


    public BlockScheduleService(IPlannedBlockRepository plannedBlockRepository, IAuthService authService)
    {
        _plannedBlockRepository = plannedBlockRepository;
        _authService = authService;
    }

    public async Task<BlockOccurrence?> RefreshActiveAsync(DateTime localNow, CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(localNow);
        var blocks = await LoadBlocksAsync(today.AddDays(-1), today, cancellationToken);
        var nextBlock = blocks
            .SelectMany(b => BlockOccurrences.InRange(
                b,
                today.AddDays(-1),
                today))
            .FirstOrDefault(b => b.Start <= localNow && localNow < b.End);

        if(!IsSameOccurence(currentBlock, nextBlock))
        {
            Debug.WriteLine($"Active block changed from {currentBlock?.Block.Title} to {nextBlock?.Block.Title}");
            currentBlock = nextBlock;
        }

        return currentBlock;
    }

    private static bool IsSameOccurence(BlockOccurrence? a, BlockOccurrence? b) =>
        a?.Block.PlannedBlockId == b?.Block.PlannedBlockId
        && a?.Start == b?.Start
        && a?.End == b?.End;

    public async Task<bool> CanModifyAsync(PlannedBlock block, DateTime localNow, CancellationToken cancellationToken)
    {
        return currentBlock is null || currentBlock.Block.PlannedBlockId != block.PlannedBlockId;
    }

    public async Task<BlockOccurrence?> FindOverlapAsync(PlannedBlock candidate, CancellationToken cancellationToken)
    {
        var others = await LoadBlocksAsync(DateOnly.MinValue, DateOnly.MaxValue, cancellationToken);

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

    public Task<List<PlannedBlock>> LoadBlocksAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        return _plannedBlockRepository.LoadPlannedBlocksAsync(_authService.CurrentUserId, from, to, cancellationToken);
    }

    public async Task<DateTime?> GetNextTransitionAsync(DateTime localNow, CancellationToken cancellationToken)
    {
        var blocks = await LoadBlocksAsync(DateOnly.MinValue, DateOnly.MaxValue, cancellationToken);

        var today = DateOnly.FromDateTime(localNow);
        DateTime? nextTransition = null;

        foreach(var block in blocks)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if(block.RecurrenceType == RecurrenceType.None)
            {
                Consider(BlockOccurrences.ForDate(block, block.StartDate));
                continue;
            }

            var firstDate = block.StartDate > today.AddDays(-1)
                ? block.StartDate
                : today.AddDays(-1);

            for (var offset = 0; offset <=7; offset++)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var date = firstDate.AddDays(offset);

                if(block.RepeatUntil is { } repeatUntil && date > repeatUntil)
                {
                    break;
                }

                Consider(BlockOccurrences.ForDate(block, date));
            }
        }

        return nextTransition;

        void Consider(BlockOccurrence? blockOccurrence)
        {
            if(blockOccurrence is null)
            {
                return;
            }

            ConsiderBoundary(blockOccurrence.Start);
            ConsiderBoundary(blockOccurrence.End);
        }

        void ConsiderBoundary(DateTime boundary)
        {
            if (boundary > localNow && (nextTransition is null || boundary < nextTransition.Value))
            {
                nextTransition = boundary;
            }
        }
    }

    public void NotifyScheduleChanged() => ScheduleChanged?.Invoke();
}
