namespace CodeReviewAnalyzer.Ai.Guardrails;

/// <summary>
/// Interface for validating content against guardrails
/// </summary>
public interface IGuardrailValidator
{
    /// <summary>
    /// Validates content for secrets and prompt injection
    /// </summary>
    /// <param name="content">Content to validate</param>
    /// <returns>Validation result</returns>
    GuardrailResult Validate(string content);
}
