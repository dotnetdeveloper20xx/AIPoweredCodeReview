using CodeReviewAnalyzer.Ai.Models;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;

namespace CodeReviewAnalyzer.Ai.Services;

/// <summary>
/// In-memory implementation of token usage tracker
/// NOTE: For production, use a persistent store (database, Azure Table Storage, etc.)
/// </summary>
public class InMemoryTokenUsageTracker : ITokenUsageTracker
{
    private readonly ConcurrentBag<TokenUsageMetrics> _usageHistory = new();
    private readonly ILogger<InMemoryTokenUsageTracker> _logger;

    // Pricing (as of 2024 - update these based on actual pricing)
    private const decimal GPT4_INPUT_COST_PER_1K = 0.03m;   // $0.03 per 1K input tokens
    private const decimal GPT4_OUTPUT_COST_PER_1K = 0.06m;  // $0.06 per 1K output tokens
    private const decimal GPT35_INPUT_COST_PER_1K = 0.0015m; // $0.0015 per 1K input tokens
    private const decimal GPT35_OUTPUT_COST_PER_1K = 0.002m; // $0.002 per 1K output tokens

    public InMemoryTokenUsageTracker(ILogger<InMemoryTokenUsageTracker> logger)
    {
        _logger = logger;
    }

    public Task TrackUsageAsync(TokenUsageMetrics metrics)
    {
        if (metrics == null)
        {
            _logger.LogWarning("Attempted to track null metrics");
            return Task.CompletedTask;
        }

        // Calculate estimated cost
        metrics.EstimatedCost = CalculateCost(metrics);

        _usageHistory.Add(metrics);

        _logger.LogInformation(
            "Tracked token usage: {PromptTokens} prompt + {CompletionTokens} completion = {TotalTokens} total (${Cost:F4})",
            metrics.PromptTokens,
            metrics.CompletionTokens,
            metrics.TotalTokens,
            metrics.EstimatedCost);

        return Task.CompletedTask;
    }

    public Task<TokenUsageSummary> GetUsageSummaryAsync(DateTime? since = null)
    {
        var startDate = since ?? new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);
        var endDate = DateTime.UtcNow;

        var relevantMetrics = _usageHistory
            .Where(m => m.Timestamp >= startDate && m.Timestamp <= endDate)
            .ToList();

        var summary = new TokenUsageSummary
        {
            TotalPromptTokens = relevantMetrics.Sum(m => m.PromptTokens),
            TotalCompletionTokens = relevantMetrics.Sum(m => m.CompletionTokens),
            RequestCount = relevantMetrics.Count,
            EstimatedCost = relevantMetrics.Sum(m => m.EstimatedCost ?? 0),
            StartDate = startDate,
            EndDate = endDate
        };

        _logger.LogInformation(
            "Usage summary: {Requests} requests, {TotalTokens} tokens, ${Cost:F2} estimated cost",
            summary.RequestCount,
            summary.TotalTokens,
            summary.EstimatedCost);

        return Task.FromResult(summary);
    }

    public async Task<decimal> GetEstimatedCostAsync(DateTime? since = null)
    {
        var summary = await GetUsageSummaryAsync(since);
        return summary.EstimatedCost;
    }

    private decimal CalculateCost(TokenUsageMetrics metrics)
    {
        // Determine if GPT-4 or GPT-3.5 based on model name
        var isGpt4 = metrics.ModelUsed.Contains("gpt-4", StringComparison.OrdinalIgnoreCase);

        var inputCostPer1K = isGpt4 ? GPT4_INPUT_COST_PER_1K : GPT35_INPUT_COST_PER_1K;
        var outputCostPer1K = isGpt4 ? GPT4_OUTPUT_COST_PER_1K : GPT35_OUTPUT_COST_PER_1K;

        var inputCost = (metrics.PromptTokens / 1000m) * inputCostPer1K;
        var outputCost = (metrics.CompletionTokens / 1000m) * outputCostPer1K;

        return inputCost + outputCost;
    }
}
