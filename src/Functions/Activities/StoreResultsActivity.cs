using CodeReviewAnalyzer.Functions.Data;
using CodeReviewAnalyzer.Functions.Data.Entities;
using CodeReviewAnalyzer.Functions.Models;
using Microsoft.Azure.Functions.Worker;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CodeReviewAnalyzer.Functions.Activities;

public class StoreResultsActivity
{
    private readonly ILogger<StoreResultsActivity> _logger;
    private readonly AnalysisDbContext _dbContext;

    public StoreResultsActivity(
        ILogger<StoreResultsActivity> logger,
        AnalysisDbContext dbContext)
    {
        _logger = logger;
        _dbContext = dbContext;
    }

    [Function(nameof(StoreResultsActivity))]
    public async Task Run([ActivityTrigger] StoreResultsInput input)
    {
        _logger.LogInformation("Storing results for job: {JobId}", input.JobId);

        try
        {
            // Ensure database is created
            await _dbContext.Database.EnsureCreatedAsync();

            var totalViolations = input.AnalysisResults.Sum(r => r.Violations.Count);
            var totalTokens = input.Explanations.Sum(e => e.TokensUsed);

            // Create job entity
            var jobEntity = new AnalysisJobEntity
            {
                JobId = input.JobId,
                RepositoryUrl = "N/A", // TODO: Pass this from orchestrator
                FileCount = input.AnalysisResults.Count,
                TotalViolations = totalViolations,
                TotalTokensUsed = totalTokens,
                StartedAt = DateTime.UtcNow.AddMinutes(-5), // Approximate
                CompletedAt = DateTime.UtcNow,
                Status = "Completed"
            };

            _dbContext.AnalysisJobs.Add(jobEntity);

            // Create file analysis entities
            foreach (var fileResult in input.AnalysisResults)
            {
                var fileEntity = new FileAnalysisEntity
                {
                    JobId = input.JobId,
                    FilePath = fileResult.FilePath,
                    ViolationCount = fileResult.Violations.Count,
                    TotalLines = fileResult.Metrics?.TotalLines ?? 0,
                    CodeLines = fileResult.Metrics?.CodeLines ?? 0,
                    CommentLines = fileResult.Metrics?.CommentLines ?? 0,
                    BlankLines = fileResult.Metrics?.BlankLines ?? 0,
                    AverageCyclomaticComplexity = fileResult.Metrics?.AverageCyclomaticComplexity ?? 0,
                    MaxCyclomaticComplexity = fileResult.Metrics?.MaxCyclomaticComplexity ?? 0,
                    MaintainabilityIndex = fileResult.Metrics?.MaintainabilityIndex ?? 0,
                    AnalyzedAt = DateTime.UtcNow
                };

                _dbContext.FileAnalyses.Add(fileEntity);
                await _dbContext.SaveChangesAsync(); // Save to get ID

                // Create violation entities
                foreach (var violation in fileResult.Violations)
                {
                    var violationEntity = new ViolationEntity
                    {
                        FileAnalysisId = fileEntity.Id,
                        RuleId = violation.RuleId,
                        RuleName = violation.RuleName,
                        Message = violation.Message,
                        Severity = violation.Severity.ToString(),
                        LineNumber = violation.LineNumber,
                        CharPosition = violation.CharPosition,
                        CodeSnippet = violation.CodeSnippet
                    };

                    _dbContext.Violations.Add(violationEntity);
                }

                await _dbContext.SaveChangesAsync();
            }

            // Create AI explanation entities
            foreach (var explanation in input.Explanations)
            {
                // Find the matching violation by RuleId and FilePath
                var violation = await _dbContext.Violations
                    .Where(v => v.FileAnalysis!.FilePath == explanation.FilePath &&
                               v.RuleId == explanation.ViolationId)
                    .FirstOrDefaultAsync();

                if (violation != null)
                {
                    var explanationEntity = new AiExplanationEntity
                    {
                        ViolationId = violation.Id,
                        Explanation = explanation.Explanation,
                        TokensUsed = explanation.TokensUsed,
                        GeneratedAt = DateTime.UtcNow
                    };

                    _dbContext.AiExplanations.Add(explanationEntity);
                }
            }

            await _dbContext.SaveChangesAsync();

            _logger.LogInformation(
                "Successfully stored results for job {JobId}: {FileCount} files, {ViolationCount} violations, {ExplanationCount} AI explanations",
                input.JobId,
                input.AnalysisResults.Count,
                totalViolations,
                input.Explanations.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error storing results for job {JobId}", input.JobId);
            throw;
        }
    }
}
