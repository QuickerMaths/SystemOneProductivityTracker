using Microsoft.EntityFrameworkCore;
using SystemOneProductivityTracker.Application.Interfaces;
using SystemOneProductivityTracker.Domain.Entities;
using SystemOneProductivityTracker.Infrastructure.Persistence;

namespace SystemOneProductivityTracker.Infrastructure.Repository
{
    public class AppCategoryRepository : IAppCategoriesRepository
    {
        private readonly IDbContextFactory<SystemOneProductivityTrackerDbContext> _contextFactory;

        public AppCategoryRepository(IDbContextFactory<SystemOneProductivityTrackerDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<AppCategory> CreateAppCategoryAsync(string name, bool isProductive, string colorHex, CancellationToken cancellationToken)
        {
            await using(var db = await _contextFactory.CreateDbContextAsync(cancellationToken))
            {
                if(await CheckIfCategoryAlreadyExistsAsync(name, cancellationToken))
                {
                    //TODO: ujednolicenie wyjątków w całym projekcie
                    throw new Exception($"Category with name '{name}' already exists.");
                }
                
                var newCategory = new AppCategory
                {
                    Name = name,
                    IsProductive = isProductive,
                    ColorHex = colorHex
                };
                db.AppCategories.Add(newCategory);
                await db.SaveChangesAsync(cancellationToken);
                return newCategory;
            }
        }

        public async Task<List<AppCategory>> LoadAppCategoriesForCurrentBlockAsync(string userId, string currentBlockId, CancellationToken cancellationToken)
        {
            await using(var db = await _contextFactory.CreateDbContextAsync(cancellationToken))
            {
                return await db.AppCategories
                    .AsNoTracking()
                    .Where(x => x.UserId == userId)
                    .Where(x => x.PlannedBlocks.Any(b => b.PlannedBlockId == currentBlockId))
                    .ToListAsync(cancellationToken);
            }
        }

        private async Task<bool> CheckIfCategoryAlreadyExistsAsync(string name, CancellationToken cancellationToken)
        {
            await using var db = await _contextFactory.CreateDbContextAsync(cancellationToken);
            return await db.AppCategories.AnyAsync(x => x.Name == name, cancellationToken);
        }
    }
}
