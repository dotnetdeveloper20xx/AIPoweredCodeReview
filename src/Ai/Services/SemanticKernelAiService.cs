using CodeReviewAnalyzer.Ai.Configuration;
using CodeReviewAnalyzer.Ai.Guardrails;
using CodeReviewAnalyzer.Ai.Models;
using CodeReviewAnalyzer.Ai.Prompts;
using CodeReviewAnalyzer.Analysis.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;

namespace CodeReviewAnalyzer.Ai.Services;

/// <summary>
/// AI service implementation using Microsoft Semantic Kernel
/// </summary>
public class SemanticKernelAiService : IAiService
{
    private readonly Kernel _kernel;
    private readonly AiOptions _options;
    private readonly ILogger<SemanticKernelAiService> _logger;
    private readonly IGuardrailValidator _guardrailValidator;
    private readonly ITokenUsageTracker _tokenTracker;

    public SemanticKernelAiService(
        IOptions<AiOptions> options,
        ILogger<SemanticKernelAiService> logger,
        IGuardrailValidator guardrailValidator,
        ITokenUsageTracker tokenTracker)
    {
        _options = options.Value;
        _logger = logger;
        _guardrailValidator = guardrailValidator;
        _tokenTracker = tokenTracker;
        _kernel = BuildKernel();
    }

    private Kernel BuildKernel()
    {
        var builder = Kernel.CreateBuilder();

        if (_options.Provider == "AzureOpenAI")
        {
            builder.AddAzureOpenAIChatCompletion(
                deploymentName: _options.AzureOpenAI.DeploymentName,
                endpoint: _options.AzureOpenAI.Endpoint,
                apiKey: _options.AzureOpenAI.ApiKey);

            _logger.LogInformation("Initialized Semantic Kernel with Azure OpenAI");
        }
        else if (_options.Provider == "OpenAI")
        {
            builder.AddOpenAIChatCompletion(
                modelId: _options.OpenAI.ModelName,
                apiKey: _options.OpenAI.ApiKey,
                orgId: _options.OpenAI.OrganizationId);

            _logger.LogInformation("Initialized Semantic Kernel with OpenAI");
        }
        else
        {
            throw new InvalidOperationException($"Unknown AI provider: {_options.Provider}");
        }

        return builder.Build();
    }

    public async Task<AiExplanationResponse> ExplainViolationAsync(
        RuleViolation violation,
        string codeContext,
        string filePath)
    {
        _logger.LogInformation("Explaining violation {RuleId} at {FilePath}:{LineNumber}",
            violation.RuleId, filePath, violation.LineNumber);

        var response = new AiExplanationResponse();

        // Guardrails check
        if (_options.EnableGuardrails)
        {
            var guardrailResult = _guardrailValidator.Validate(codeContext);
            if (!guardrailResult.IsValid)
            {
                response.PassedGuardrails = false;
                response.GuardrailWarnings = guardrailResult.Warnings;
                response.Explanation = "Cannot process: Failed guardrail validation.";
                _logger.LogWarning("Guardrail validation failed: {Warnings}",
                    string.Join(", ", guardrailResult.Warnings));
                return response;
            }
        }

        try
        {
            // Build prompt with template variables
            var executionSettings = new OpenAIPromptExecutionSettings
            {
                MaxTokens = _options.MaxTokens,
                Temperature = _options.Temperature
            };

            var arguments = new KernelArguments(executionSettings)
            {
                ["ruleId"] = violation.RuleId,
                ["ruleName"] = violation.RuleName,
                ["ruleDescription"] = violation.Message,
                ["severity"] = violation.Severity.ToString(),
                ["filePath"] = filePath,
                ["lineNumber"] = violation.LineNumber.ToString(),
                ["codeSnippet"] = violation.CodeSnippet ?? "N/A",
                ["codeContext"] = codeContext
            };

            // Execute prompt
            var result = await _kernel.InvokePromptAsync(
                PromptTemplates.ExplainViolation,
                arguments);

            response.Explanation = result.ToString();

            // Track token usage
            if (_options.EnableTokenTracking && result.Metadata != null)
            {
                response.TokenUsage = ExtractTokenUsage(result.Metadata);
                await _tokenTracker.TrackUsageAsync(response.TokenUsage);
            }

            _logger.LogInformation("Successfully generated explanation for {RuleId}", violation.RuleId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating AI explanation for {RuleId}", violation.RuleId);
            response.Explanation = $"Error generating explanation: {ex.Message}";
        }

        return response;
    }

    public async Task<AiExplanationResponse> GenerateSeniorDevReviewAsync(
        AnalysisResult analysisResult)
    {
        _logger.LogInformation("Generating senior dev review for {FilePath}",
            analysisResult.FilePath);

        var response = new AiExplanationResponse();

        try
        {
            // Format top issues
            var topIssues = analysisResult.Violations
                .OrderByDescending(v => v.Severity)
                .Take(5)
                .Select(v => $"- [{v.Severity}] {v.RuleName}: {v.Message} (Line {v.LineNumber})")
                .ToList();

            var executionSettings = new OpenAIPromptExecutionSettings
            {
                MaxTokens = _options.MaxTokens,
                Temperature = _options.Temperature
            };

            var arguments = new KernelArguments(executionSettings)
            {
                ["totalViolations"] = analysisResult.Violations.Count.ToString(),
                ["criticalCount"] = analysisResult.Violations.Count(v => v.Severity == Severity.Error).ToString(),
                ["warningCount"] = analysisResult.Violations.Count(v => v.Severity == Severity.Warning).ToString(),
                ["filePath"] = analysisResult.FilePath,
                ["topIssues"] = string.Join("\n", topIssues),
                ["complexity"] = analysisResult.Metrics.AverageCyclomaticComplexity.ToString("F1"),
                ["loc"] = analysisResult.Metrics.CodeLines.ToString(),
                ["maintainabilityIndex"] = analysisResult.Metrics.MaintainabilityIndex.ToString("F1")
            };

            var result = await _kernel.InvokePromptAsync(
                PromptTemplates.SeniorDevReview,
                arguments);

            response.Explanation = result.ToString();

            // Track token usage
            if (_options.EnableTokenTracking && result.Metadata != null)
            {
                response.TokenUsage = ExtractTokenUsage(result.Metadata);
                await _tokenTracker.TrackUsageAsync(response.TokenUsage);
            }

            _logger.LogInformation("Successfully generated senior dev review");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating senior dev review");
            response.Explanation = $"Error generating review: {ex.Message}";
        }

        return response;
    }

    public async Task<AiExplanationResponse> SuggestRefactoringAsync(
        RuleViolation violation,
        string currentCode)
    {
        _logger.LogInformation("Suggesting refactoring for {RuleId}", violation.RuleId);

        var response = new AiExplanationResponse();

        // Guardrails check
        if (_options.EnableGuardrails)
        {
            var guardrailResult = _guardrailValidator.Validate(currentCode);
            if (!guardrailResult.IsValid)
            {
                response.PassedGuardrails = false;
                response.GuardrailWarnings = guardrailResult.Warnings;
                response.Explanation = "Cannot process: Failed guardrail validation.";
                return response;
            }
        }

        try
        {
            var executionSettings = new OpenAIPromptExecutionSettings
            {
                MaxTokens = _options.MaxTokens * 2, // Allow more tokens for code generation
                Temperature = 0.3 // Lower temperature for more deterministic code generation
            };

            var arguments = new KernelArguments(executionSettings)
            {
                ["ruleName"] = violation.RuleName,
                ["ruleId"] = violation.RuleId,
                ["message"] = violation.Message,
                ["currentCode"] = currentCode
            };

            var result = await _kernel.InvokePromptAsync(
                PromptTemplates.SuggestRefactoring,
                arguments);

            response.SuggestedFix = result.ToString();
            response.Explanation = "Refactoring suggestion generated";

            // Track token usage
            if (_options.EnableTokenTracking && result.Metadata != null)
            {
                response.TokenUsage = ExtractTokenUsage(result.Metadata);
                await _tokenTracker.TrackUsageAsync(response.TokenUsage);
            }

            _logger.LogInformation("Successfully generated refactoring suggestion");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating refactoring suggestion");
            response.Explanation = $"Error generating suggestion: {ex.Message}";
        }

        return response;
    }

    public async Task<string> PrioritizeTechDebtAsync(
        List<RuleViolation> violations,
        CodeMetrics metrics)
    {
        _logger.LogInformation("Prioritizing {Count} tech debt items", violations.Count);

        try
        {
            // Format violations
            var formattedViolations = violations
                .Select(v => $"- [{v.Severity}] {v.RuleId} - {v.RuleName}: {v.Message} (Line {v.LineNumber})")
                .ToList();

            var executionSettings = new OpenAIPromptExecutionSettings
            {
                MaxTokens = _options.MaxTokens * 2,
                Temperature = _options.Temperature
            };

            var arguments = new KernelArguments(executionSettings)
            {
                ["allViolations"] = string.Join("\n", formattedViolations),
                ["fileCount"] = "1", // TODO: Support multi-file analysis
                ["totalLoc"] = metrics.TotalLines.ToString(),
                ["avgComplexity"] = metrics.AverageCyclomaticComplexity.ToString("F1")
            };

            var result = await _kernel.InvokePromptAsync(
                PromptTemplates.PrioritizeTechDebt,
                arguments);

            // Track token usage
            if (_options.EnableTokenTracking && result.Metadata != null)
            {
                var tokenUsage = ExtractTokenUsage(result.Metadata);
                await _tokenTracker.TrackUsageAsync(tokenUsage);
            }

            _logger.LogInformation("Successfully prioritized tech debt");
            return result.ToString();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error prioritizing tech debt");
            return $"Error: {ex.Message}";
        }
    }

    private TokenUsageMetrics ExtractTokenUsage(IReadOnlyDictionary<string, object?> metadata)
    {
        var metrics = new TokenUsageMetrics
        {
            ModelUsed = _options.DefaultModel
        };

        // Try to extract usage from metadata (OpenAI format)
        if (metadata.TryGetValue("Usage", out var usage) && usage != null)
        {
            var usageDict = usage as IDictionary<string, object>;
            if (usageDict != null)
            {
                if (usageDict.TryGetValue("PromptTokens", out var promptTokens))
                    metrics.PromptTokens = Convert.ToInt32(promptTokens);

                if (usageDict.TryGetValue("CompletionTokens", out var completionTokens))
                    metrics.CompletionTokens = Convert.ToInt32(completionTokens);
            }
        }

        return metrics;
    }
}
