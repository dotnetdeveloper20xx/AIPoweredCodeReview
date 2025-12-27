namespace CodeReviewAnalyzer.Ai.Models;

/// <summary>
/// Token usage metrics for AI requests
/// </summary>
public class TokenUsageMetrics
{
    /// <summary>
    /// Number of tokens in the prompt
    /// </summary>
    public int PromptTokens { get; set; }

    /// <summary>
    /// Number of tokens in the completion
    /// </summary>
    public int CompletionTokens { get; set; }

    /// <summary>
    /// Total tokens used
    /// </summary>
    public int TotalTokens => PromptTokens + CompletionTokens;

    /// <summary>
    /// Estimated cost in USD (if available)
    /// </summary>
    public decimal? EstimatedCost { get; set; }

    /// <summary>
    /// Timestamp of the request
    /// </summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Model used for the request
    /// </summary>
    public string ModelUsed { get; set; } = string.Empty;
}
