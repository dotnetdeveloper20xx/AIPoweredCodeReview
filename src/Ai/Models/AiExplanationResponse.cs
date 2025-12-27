namespace CodeReviewAnalyzer.Ai.Models;

/// <summary>
/// Response from AI explanation service
/// </summary>
public class AiExplanationResponse
{
    /// <summary>
    /// The AI-generated explanation
    /// </summary>
    public string Explanation { get; set; } = string.Empty;

    /// <summary>
    /// Suggested fix or refactoring (optional)
    /// </summary>
    public string? SuggestedFix { get; set; }

    /// <summary>
    /// Severity assessment from AI ("Critical", "High", "Medium", "Low")
    /// </summary>
    public string? SeverityAssessment { get; set; }

    /// <summary>
    /// Token usage metrics
    /// </summary>
    public TokenUsageMetrics? TokenUsage { get; set; }

    /// <summary>
    /// Indicates if the request passed guardrails
    /// </summary>
    public bool PassedGuardrails { get; set; } = true;

    /// <summary>
    /// Guardrail warnings or failures
    /// </summary>
    public List<string> GuardrailWarnings { get; set; } = new();
}
