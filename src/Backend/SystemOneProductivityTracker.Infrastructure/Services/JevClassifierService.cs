using Jev.Net;
using System.Diagnostics;
using SystemOneProductivityTracker.Application.Interfaces;
using SystemOneProductivityTracker.Domain.Entities;

namespace SystemOneProductivityTracker.Application.Services
{
    sealed class AppClassification : SystemOneResponse
    {
        // public NoulAnswer Blocked { get; set; } = null!;
        public ChoiceAnswer Classification { get; set; } = null!;
    }

    public sealed class JevClassifierService : IJevClassficationService
    {
        private readonly ITypeSafeClient _typeSafeClient;

        public event Action<JevClassificationResult>? AppClassified;

        public JevClassifierService(ITypeSafeClient typeSafeClient)
        {
            _typeSafeClient = typeSafeClient;
        }

        public async Task ClassifyAppAsync(
            JevClassificationRequest request,
            BlockOccurrence currentBlock,
            List<AppCategory> allowedCategories,
            CancellationToken cancellationToken)
        {

            var categories = new List<AppCategory>()
            {
                new AppCategory { Name = "Work", IsProductive = true, ColorHex = "#007ACC" },
            };
            cancellationToken.ThrowIfCancellationRequested();
            //TODO: dodac description do kategorii i wyswietlac w promptcie
            var state = $"Current block name is {currentBlock.Block.Title}. This block allows to run only processes related to it's name.";
            var questions = new Dictionary<string, Question>
            {
                ["classification"] = new Choice(
                    categories.ToDictionary(
                        category => category.Name,
                        category => (JsonContent?)null),
                    $"Classify the {request.ProcessName} process.")
            };

            try
            {
                var result = await _typeSafeClient.SystemOneAsync<AppClassification>(state, questions, null, cancellationToken);
                cancellationToken.ThrowIfCancellationRequested();

                string classification = result.Choices["classification"].Choice;

                // TODO: zwrocic dopasowane category Id w evencie zapisac klasyfikacje w bazie i wywolac event update cache
                var classificationResult = new JevClassificationResult(classification);

                AppClassified?.Invoke(classificationResult);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message ?? "500");
            }
        }
    }
}