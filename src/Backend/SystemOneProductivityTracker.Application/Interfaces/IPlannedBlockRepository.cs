using SystemOneProductivityTracker.Domain.Entities;

namespace SystemOneProductivityTracker.Application.Interfaces;

public interface IPlannedBlockRepository
{
    Task<List<PlannedBlock>> LoadPlannedBlocksAsync(string? userId, DateOnly from, DateOnly to);
    Task AddPlannedBlockAsync(PlannedBlock plannedBlock);
}
