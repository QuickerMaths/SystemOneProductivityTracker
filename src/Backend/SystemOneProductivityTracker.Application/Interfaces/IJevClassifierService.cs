using SystemOneProductivityTracker.Domain.Entities;

namespace SystemOneProductivityTracker.Application.Interfaces
{
    public record struct JevClassificationRequest(
        string ProcessName,
        string? SampleWindowTitle);

    public record struct JevClassificationResult(string classification);

    public interface IJevClassficationService
    {
        event Action<JevClassificationResult> AppClassified;

        Task ClassifyAppAsync(
            JevClassificationRequest request,
            BlockOccurrence currentBlock,
            List<AppCategory> allowedCategories,
            CancellationToken cancellationToken);
    }
}
