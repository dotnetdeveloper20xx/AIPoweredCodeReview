using CodeReviewAnalyzer.Analysis.Models;

namespace CodeReviewAnalyzer.Ai.Models;

/// <summary>
/// Request for AI explanation of a code violation
/// </summary>
public class AiExplanationRequest
{
    /// <summary>
    /// The rule violation to explain
    /// </summary>
    public RuleViolation Violation { get; set; } = null!;

    /// <summary>
    /// The surrounding code context
    /// </summary>
    public string CodeContext { get; set; } = string.Empty;

    /// <summary>
    /// Additional file path information
    /// </summary>
    public string FilePath { get; set; } = string.Empty;

    /// <summary>
    /// Request type: "explain", "senior_review", "refactor"
    /// </summary>
    public string RequestType { get; set; } = "explain";
}
