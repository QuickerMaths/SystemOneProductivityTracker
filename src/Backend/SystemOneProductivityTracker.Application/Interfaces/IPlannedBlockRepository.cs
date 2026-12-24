using SystemOneProductivityTracker.Domain.Entities;

namespace SystemOneProductivityTracker.Application.Interfaces;

public interface IPlannedBlockRepository
{
    Task<List<PlannedBlock>> LoadPlannedBlocksAsync(string? userId, DateOnly from, DateOnly to, CancellationToken cancellationToken);
    Task AddPlannedBlockAsync(PlannedBlock plannedBlock, CancellationToken cancellationToken);
}
