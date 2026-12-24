using SystemOneProductivityTracker.Domain.Entities;

namespace SystemOneProductivityTracker.Application.Interfaces
{
    public interface IAppCategoriesRepository
    {
        Task<AppCategory> CreateAppCategoryAsync(string name, bool isProductive, string colorHex, CancellationToken cancellationToken);
        Task<List<AppCategory>> LoadAppCategoriesForCurrentBlockAsync(string userId, string currentBlockId, CancellationToken cancellationToken);
    }
}
