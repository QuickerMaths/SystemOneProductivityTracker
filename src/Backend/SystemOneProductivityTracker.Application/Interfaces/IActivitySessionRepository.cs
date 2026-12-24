using SystemOneProductivityTracker.Domain.Entities;

namespace SystemOneProductivityTracker.Application.Interfaces;

public interface IActivitySessionRepository
{
    Task SaveActivitySessionAsync(ActivitySession session, CancellationToken cancellationToken);
}
