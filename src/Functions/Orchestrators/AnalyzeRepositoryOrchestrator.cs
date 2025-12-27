using CodeReviewAnalyzer.Functions.Models;
using Microsoft.Azure.Functions.Worker;
using Microsoft.DurableTask;
using Microsoft.Extensions.Logging;

namespace CodeReviewAnalyzer.Functions.Orchestrators;

public class AnalyzeRepositoryOrchestrator
{
    private readonly ILogger<AnalyzeRepositoryOrchestrator> _logger;

    public AnalyzeRepositoryOrchestrator(ILogger<AnalyzeRepositoryOrchestrator> logger)
    {
        _logger = logger;
    }

    [Function(nameof(AnalyzeRepositoryOrchestrator))]
    public async Task<AnalysisResult> RunOrchestrator(
        [OrchestrationTrigger] TaskOrchestrationContext context)
    {
        var input = context.GetInput<AnalyzeRepoRequest>()!;

        // Use the replay-safe logger for orchestrators
        var logger = context.CreateReplaySafeLogger<AnalyzeRepositoryOrchestrator>();
        logger.LogInformation("Starting analysis orchestration for job: {JobId}, repo: {Repo}",
            input.JobId, input.RepositoryUrl);

        // Configure retry policy for activities
        var retryPolicy = new Microsoft.DurableTask.RetryPolicy(
            maxNumberOfAttempts: 3,
            firstRetryInterval: TimeSpan.FromSeconds(5),
            backoffCoefficient: 2.0,
            maxRetryInterval: TimeSpan.FromMinutes(1));

        var retryOptions = Microsoft.DurableTask.TaskOptions.FromRetryPolicy(retryPolicy);

        try
        {
            // Step 1: Clone the repository
            logger.LogInformation("Step 1: Cloning repository");
            var repoPath = await context.CallActivityAsync<string>(
                nameof(Activities.CloneRepositoryActivity),
                input.RepositoryUrl,
                retryOptions);

            // Step 2: Find C# files in the repository
            logger.LogInformation("Step 2: Finding C# files");
            var files = await context.CallActivityAsync<List<string>>(
                nameof(Activities.FindCSharpFilesActivity),
                (repoPath, input.MaxFilesToAnalyze),
                retryOptions);

            if (files.Count == 0)
            {
                logger.LogWarning("No C# files found in repository");
                return new AnalysisResult
                {
                    JobId = input.JobId,
                    FileCount = 0,
                    TotalViolations = 0,
                    TotalTokensUsed = 0,
                    CompletedAt = context.CurrentUtcDateTime
                };
            }

            // Step 3: Analyze files in parallel (fan-out pattern)
            logger.LogInformation("Step 3: Analyzing {Count} files in parallel", files.Count);
            var analysisTasks = files.Select(file =>
                context.CallActivityAsync<FileAnalysisResult>(
                    nameof(Activities.AnalyzeFileActivity),
                    file,
                    retryOptions));

            var analysisResults = await Task.WhenAll(analysisTasks);

            // Step 4: Generate AI explanations for violations (fan-out pattern)
            // Extract violations that need explanations
            var violationsToExplain = analysisResults
                .SelectMany(r => r.Violations.Select(v => new ViolationInput
                {
                    Violation = v,
                    CodeContext = v.CodeSnippet,
                    FilePath = r.FilePath
                }))
                .Take(50) // Limit to first 50 violations to control costs
                .ToList();

            logger.LogInformation("Step 4: Generating AI explanations for {Count} violations",
                violationsToExplain.Count);

            List<AiExplanation> explanations = new();
            if (violationsToExplain.Any())
            {
                var explanationTasks = violationsToExplain.Select(v =>
                    context.CallActivityAsync<AiExplanation>(
                        nameof(Activities.ExplainViolationActivity),
                        v,
                        retryOptions));

                explanations = (await Task.WhenAll(explanationTasks)).ToList();
            }

            // Step 5: Store results
            logger.LogInformation("Step 5: Storing results");
            var storeInput = new StoreResultsInput
            {
                JobId = input.JobId,
                AnalysisResults = analysisResults.ToList(),
                Explanations = explanations
            };

            await context.CallActivityAsync(
                nameof(Activities.StoreResultsActivity),
                storeInput,
                retryOptions);

            // Step 6: Return final result
            var totalViolations = analysisResults.Sum(r => r.Violations.Count);
            var totalTokens = explanations.Sum(e => e.TokensUsed);

            logger.LogInformation(
                "Analysis completed for job {JobId}: {FileCount} files, {ViolationCount} violations, {TokenCount} tokens used",
                input.JobId, files.Count, totalViolations, totalTokens);

            return new AnalysisResult
            {
                JobId = input.JobId,
                FileCount = files.Count,
                TotalViolations = totalViolations,
                TotalTokensUsed = totalTokens,
                CompletedAt = context.CurrentUtcDateTime
            };
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Orchestration failed for job {JobId}", input.JobId);
            throw;
        }
    }
}
