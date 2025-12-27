using CodeReviewAnalyzer.Ai.Models;

namespace CodeReviewAnalyzer.Ai.Services;

/// <summary>
/// Interface for tracking token usage and costs
/// </summary>
public interface ITokenUsageTracker
{
    /// <summary>
    /// Records token usage for a request
    /// </summary>
    /// <param name="metrics">Token usage metrics</param>
    Task TrackUsageAsync(TokenUsageMetrics metrics);

    /// <summary>
    /// Gets total token usage for a time period
    /// </summary>
    /// <param name="since">Start date (optional, defaults to beginning of current month)</param>
    /// <returns>Total usage metrics</returns>
    Task<TokenUsageSummary> GetUsageSummaryAsync(DateTime? since = null);

    /// <summary>
    /// Gets estimated cost for a time period
    /// </summary>
    /// <param name="since">Start date (optional, defaults to beginning of current month)</param>
    /// <returns>Estimated cost in USD</returns>
    Task<decimal> GetEstimatedCostAsync(DateTime? since = null);
}

/// <summary>
/// Summary of token usage over a time period
/// </summary>
public class TokenUsageSummary
{
    /// <summary>
    /// Total prompt tokens used
    /// </summary>
    public int TotalPromptTokens { get; set; }

    /// <summary>
    /// Total completion tokens used
    /// </summary>
    public int TotalCompletionTokens { get; set; }

    /// <summary>
    /// Total tokens used (prompt + completion)
    /// </summary>
    public int TotalTokens => TotalPromptTokens + TotalCompletionTokens;

    /// <summary>
    /// Number of requests made
    /// </summary>
    public int RequestCount { get; set; }

    /// <summary>
    /// Estimated total cost in USD
    /// </summary>
    public decimal EstimatedCost { get; set; }

    /// <summary>
    /// Start date of the summary period
    /// </summary>
    public DateTime StartDate { get; set; }

    /// <summary>
    /// End date of the summary period
    /// </summary>
    public DateTime EndDate { get; set; }
}
