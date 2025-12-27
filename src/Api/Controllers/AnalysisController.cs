using CodeReviewAnalyzer.Analysis.Engine;
using CodeReviewAnalyzer.Shared.Models;
using Microsoft.AspNetCore.Mvc;

namespace CodeReviewAnalyzer.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AnalysisController : ControllerBase
{
    private readonly ICodeAnalyzer _analyzer;
    private readonly ILogger<AnalysisController> _logger;

    public AnalysisController(ICodeAnalyzer analyzer, ILogger<AnalysisController> logger)
    {
        _analyzer = analyzer;
        _logger = logger;
    }

    [HttpPost("analyze")]
    public async Task<ActionResult> AnalyzeCode([FromBody] AnalyzeCodeRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Code))
        {
            return BadRequest(new { Error = "Code is required" });
        }

        _logger.LogInformation("Analyzing code for file: {FileName}", request.FileName);

        var result = await _analyzer.AnalyzeAsync(request.Code, request.FileName);

        if (!result.Success)
        {
            return BadRequest(new
            {
                Success = false,
                ErrorMessage = result.ErrorMessage
            });
        }

        return Ok(new
        {
            Success = true,
            FilePath = result.FilePath,
            AnalyzedAt = result.AnalyzedAt,
            Metrics = new
            {
                result.Metrics.TotalLines,
                result.Metrics.CodeLines,
                result.Metrics.CommentLines,
                result.Metrics.BlankLines,
                result.Metrics.AverageCyclomaticComplexity,
                result.Metrics.MaxCyclomaticComplexity,
                result.Metrics.MaintainabilityIndex,
                MethodComplexities = result.Metrics.MethodComplexities
            },
            Violations = result.Violations.Select(v => new
            {
                v.RuleId,
                v.RuleName,
                v.Message,
                Severity = v.Severity.ToString(),
                v.LineNumber,
                v.CharPosition,
                v.CodeSnippet
            }),
            Summary = new
            {
                TotalViolations = result.Violations.Count,
                CriticalViolations = result.Violations.Count(v => v.Severity == Analysis.Models.Severity.Critical),
                ErrorViolations = result.Violations.Count(v => v.Severity == Analysis.Models.Severity.Error),
                WarningViolations = result.Violations.Count(v => v.Severity == Analysis.Models.Severity.Warning),
                InfoViolations = result.Violations.Count(v => v.Severity == Analysis.Models.Severity.Info)
            }
        });
    }
}
