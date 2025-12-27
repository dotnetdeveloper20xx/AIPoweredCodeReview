using CodeReviewAnalyzer.Ai.Models;
using CodeReviewAnalyzer.Ai.Services;
using CodeReviewAnalyzer.Analysis.Models;
using Microsoft.AspNetCore.Mvc;

namespace CodeReviewAnalyzer.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AiController : ControllerBase
{
    private readonly IAiService _aiService;
    private readonly ITokenUsageTracker _tokenTracker;
    private readonly ILogger<AiController> _logger;

    public AiController(
        IAiService aiService,
        ITokenUsageTracker tokenTracker,
        ILogger<AiController> logger)
    {
        _aiService = aiService;
        _tokenTracker = tokenTracker;
        _logger = logger;
    }

    /// <summary>
    /// Gets an AI explanation for a code violation
    /// </summary>
    [HttpPost("explain")]
    public async Task<ActionResult<AiExplanationResponse>> ExplainViolation(
        [FromBody] ExplainViolationRequest request)
    {
        _logger.LogInformation("Received AI explanation request for rule {RuleId}", request.Violation.RuleId);

        try
        {
            var response = await _aiService.ExplainViolationAsync(
                request.Violation,
                request.CodeContext,
                request.FilePath);

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating AI explanation");
            return StatusCode(500, new { Error = "Failed to generate explanation", Details = ex.Message });
        }
    }

    /// <summary>
    /// Gets a senior developer review for analysis results
    /// </summary>
    [HttpPost("review")]
    public async Task<ActionResult<AiExplanationResponse>> GenerateReview(
        [FromBody] AnalysisResult analysisResult)
    {
        _logger.LogInformation("Received AI review request for {FilePath}", analysisResult.FilePath);

        try
        {
            var response = await _aiService.GenerateSeniorDevReviewAsync(analysisResult);
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating AI review");
            return StatusCode(500, new { Error = "Failed to generate review", Details = ex.Message });
        }
    }

    /// <summary>
    /// Gets a refactoring suggestion for a violation
    /// </summary>
    [HttpPost("refactor")]
    public async Task<ActionResult<AiExplanationResponse>> SuggestRefactoring(
        [FromBody] RefactorRequest request)
    {
        _logger.LogInformation("Received refactoring request for rule {RuleId}", request.Violation.RuleId);

        try
        {
            var response = await _aiService.SuggestRefactoringAsync(
                request.Violation,
                request.CurrentCode);

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating refactoring suggestion");
            return StatusCode(500, new { Error = "Failed to generate suggestion", Details = ex.Message });
        }
    }

    /// <summary>
    /// Gets prioritized technical debt recommendations
    /// </summary>
    [HttpPost("prioritize")]
    public async Task<ActionResult<string>> PrioritizeTechDebt(
        [FromBody] PrioritizeTechDebtRequest request)
    {
        _logger.LogInformation("Received tech debt prioritization request");

        try
        {
            var response = await _aiService.PrioritizeTechDebtAsync(
                request.Violations,
                request.Metrics);

            return Ok(new { Recommendations = response });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error prioritizing tech debt");
            return StatusCode(500, new { Error = "Failed to prioritize", Details = ex.Message });
        }
    }

    /// <summary>
    /// Gets token usage summary
    /// </summary>
    [HttpGet("usage")]
    public async Task<ActionResult<TokenUsageSummary>> GetUsage(
        [FromQuery] DateTime? since = null)
    {
        _logger.LogInformation("Received token usage request");

        try
        {
            var summary = await _tokenTracker.GetUsageSummaryAsync(since);
            return Ok(summary);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting token usage");
            return StatusCode(500, new { Error = "Failed to get usage", Details = ex.Message });
        }
    }
}

// Request DTOs
public class ExplainViolationRequest
{
    public RuleViolation Violation { get; set; } = null!;
    public string CodeContext { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
}

public class RefactorRequest
{
    public RuleViolation Violation { get; set; } = null!;
    public string CurrentCode { get; set; } = string.Empty;
}

public class PrioritizeTechDebtRequest
{
    public List<RuleViolation> Violations { get; set; } = new();
    public CodeMetrics Metrics { get; set; } = new();
}
