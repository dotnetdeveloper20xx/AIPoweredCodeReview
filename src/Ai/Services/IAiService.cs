using CodeReviewAnalyzer.Ai.Models;
using CodeReviewAnalyzer.Analysis.Models;

namespace CodeReviewAnalyzer.Ai.Services;

/// <summary>
/// Interface for AI-powered code explanation and review services
/// </summary>
public interface IAiService
{
    /// <summary>
    /// Generates a natural language explanation for a code violation
    /// </summary>
    /// <param name="violation">The rule violation to explain</param>
    /// <param name="codeContext">Surrounding code for context</param>
    /// <param name="filePath">File path for additional context</param>
    /// <returns>AI-generated explanation</returns>
    Task<AiExplanationResponse> ExplainViolationAsync(
        RuleViolation violation,
        string codeContext,
        string filePath);

    /// <summary>
    /// Generates a senior developer-style code review comment
    /// </summary>
    /// <param name="analysisResult">The complete analysis result</param>
    /// <returns>Senior dev review comment</returns>
    Task<AiExplanationResponse> GenerateSeniorDevReviewAsync(
        AnalysisResult analysisResult);

    /// <summary>
    /// Suggests a safe refactoring to fix a violation
    /// </summary>
    /// <param name="violation">The violation to fix</param>
    /// <param name="currentCode">Current code snippet</param>
    /// <returns>Refactoring suggestion</returns>
    Task<AiExplanationResponse> SuggestRefactoringAsync(
        RuleViolation violation,
        string currentCode);

    /// <summary>
    /// Prioritizes technical debt items based on impact and risk
    /// </summary>
    /// <param name="violations">All violations to prioritize</param>
    /// <param name="metrics">Code metrics for context</param>
    /// <returns>Prioritized tech debt recommendations</returns>
    Task<string> PrioritizeTechDebtAsync(
        List<RuleViolation> violations,
        CodeMetrics metrics);
}
