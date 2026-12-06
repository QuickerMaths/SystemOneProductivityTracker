using SystemOneProductivityTracker.Domain.Entities;

namespace SystemOneProductivityTracker.Application.Interfaces
{
    public record BlockOccurrence(PlannedBlock Block, DateTime Start, DateTime End);
    public interface IBlockScheduleService
    {
        Task<BlockOccurrence?> GetActiveAsync(DateTime localNow);
        Task<bool> CanModifyAsync(PlannedBlock block, DateTime localNow);
        Task<List<PlannedBlock>> LoadBlocksAsync(DateOnly from, DateOnly to);
        Task<BlockOccurrence?> FindOverlapAsync(PlannedBlock candidate);
    }
}
