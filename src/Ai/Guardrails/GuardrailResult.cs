namespace CodeReviewAnalyzer.Ai.Guardrails;

/// <summary>
/// Result of guardrail validation
/// </summary>
public class GuardrailResult
{
    /// <summary>
    /// Indicates if the content passed all guardrail checks
    /// </summary>
    public bool IsValid { get; set; } = true;

    /// <summary>
    /// List of warnings or failures
    /// </summary>
    public List<string> Warnings { get; set; } = new();

    /// <summary>
    /// List of detected secrets (obfuscated)
    /// </summary>
    public List<string> DetectedSecrets { get; set; } = new();

    /// <summary>
    /// Indicates if potential prompt injection was detected
    /// </summary>
    public bool PotentialPromptInjection { get; set; }
}
