using CodeReviewAnalyzer.Ai.Services;
using CodeReviewAnalyzer.Functions.Models;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace CodeReviewAnalyzer.Functions.Activities;

public class ExplainViolationActivity
{
    private readonly ILogger<ExplainViolationActivity> _logger;
    private readonly IAiService _aiService;

    public ExplainViolationActivity(
        ILogger<ExplainViolationActivity> logger,
        IAiService aiService)
    {
        _logger = logger;
        _aiService = aiService;
    }

    [Function(nameof(ExplainViolationActivity))]
    public async Task<AiExplanation> Run([ActivityTrigger] ViolationInput input)
    {
        _logger.LogInformation(
            "Generating AI explanation for {RuleId} in {File}",
            input.Violation.RuleId,
            input.FilePath);

        try
        {
            var explanation = await _aiService.ExplainViolationAsync(
                input.Violation,
                input.CodeContext,
                input.FilePath);

            return new AiExplanation
            {
                ViolationId = input.Violation.RuleId,
                FilePath = input.FilePath,
                Explanation = explanation.Explanation,
                TokensUsed = explanation.TokenUsage?.TotalTokens ?? 0
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating explanation for {RuleId}", input.Violation.RuleId);
            throw;
        }
    }
}
