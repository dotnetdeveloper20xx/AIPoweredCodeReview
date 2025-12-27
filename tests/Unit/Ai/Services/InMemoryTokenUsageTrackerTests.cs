using CodeReviewAnalyzer.Ai.Models;
using CodeReviewAnalyzer.Ai.Services;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace CodeReviewAnalyzer.Tests.Unit.Ai.Services;

public class InMemoryTokenUsageTrackerTests
{
    private readonly InMemoryTokenUsageTracker _sut;
    private readonly Mock<ILogger<InMemoryTokenUsageTracker>> _loggerMock;

    public InMemoryTokenUsageTrackerTests()
    {
        _loggerMock = new Mock<ILogger<InMemoryTokenUsageTracker>>();
        _sut = new InMemoryTokenUsageTracker(_loggerMock.Object);
    }

    [Fact]
    public async Task TrackUsageAsync_WithValidMetrics_ShouldCalculateCost()
    {
        // Arrange
        var metrics = new TokenUsageMetrics
        {
            PromptTokens = 100,
            CompletionTokens = 50,
            ModelUsed = "gpt-4o"
        };

        // Act
        await _sut.TrackUsageAsync(metrics);

        // Assert
        metrics.EstimatedCost.Should().NotBeNull();
        metrics.EstimatedCost.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task TrackUsageAsync_WithGpt4Model_ShouldCalculateHigherCost()
    {
        // Arrange
        var gpt4Metrics = new TokenUsageMetrics
        {
            PromptTokens = 1000,
            CompletionTokens = 1000,
            ModelUsed = "gpt-4o"
        };

        var gpt35Metrics = new TokenUsageMetrics
        {
            PromptTokens = 1000,
            CompletionTokens = 1000,
            ModelUsed = "gpt-3.5-turbo"
        };

        // Act
        await _sut.TrackUsageAsync(gpt4Metrics);
        await _sut.TrackUsageAsync(gpt35Metrics);

        // Assert
        gpt4Metrics.EstimatedCost.Should().NotBeNull();
        gpt35Metrics.EstimatedCost.Should().NotBeNull();
        gpt4Metrics.EstimatedCost.Value.Should().BeGreaterThan(gpt35Metrics.EstimatedCost.Value);
    }

    [Fact]
    public async Task GetUsageSummaryAsync_WithNoUsage_ShouldReturnZeros()
    {
        // Act
        var summary = await _sut.GetUsageSummaryAsync();

        // Assert
        summary.TotalPromptTokens.Should().Be(0);
        summary.TotalCompletionTokens.Should().Be(0);
        summary.RequestCount.Should().Be(0);
        summary.EstimatedCost.Should().Be(0);
    }

    [Fact]
    public async Task GetUsageSummaryAsync_WithMultipleRequests_ShouldAggregate()
    {
        // Arrange
        var metrics1 = new TokenUsageMetrics
        {
            PromptTokens = 100,
            CompletionTokens = 50,
            ModelUsed = "gpt-4o",
            Timestamp = DateTime.UtcNow
        };

        var metrics2 = new TokenUsageMetrics
        {
            PromptTokens = 200,
            CompletionTokens = 100,
            ModelUsed = "gpt-4o",
            Timestamp = DateTime.UtcNow
        };

        await _sut.TrackUsageAsync(metrics1);
        await _sut.TrackUsageAsync(metrics2);

        // Act
        var summary = await _sut.GetUsageSummaryAsync();

        // Assert
        summary.TotalPromptTokens.Should().Be(300);
        summary.TotalCompletionTokens.Should().Be(150);
        summary.TotalTokens.Should().Be(450);
        summary.RequestCount.Should().Be(2);
        summary.EstimatedCost.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task GetUsageSummaryAsync_WithDateFilter_ShouldFilterCorrectly()
    {
        // Arrange
        var oldMetrics = new TokenUsageMetrics
        {
            PromptTokens = 100,
            CompletionTokens = 50,
            ModelUsed = "gpt-4o",
            Timestamp = DateTime.UtcNow.AddMonths(-2)
        };

        var recentMetrics = new TokenUsageMetrics
        {
            PromptTokens = 200,
            CompletionTokens = 100,
            ModelUsed = "gpt-4o",
            Timestamp = DateTime.UtcNow
        };

        await _sut.TrackUsageAsync(oldMetrics);
        await _sut.TrackUsageAsync(recentMetrics);

        // Act
        var summary = await _sut.GetUsageSummaryAsync(since: DateTime.UtcNow.AddDays(-1));

        // Assert
        summary.TotalPromptTokens.Should().Be(200);
        summary.TotalCompletionTokens.Should().Be(100);
        summary.RequestCount.Should().Be(1);
    }

    [Fact]
    public async Task GetEstimatedCostAsync_ShouldMatchSummary()
    {
        // Arrange
        var metrics = new TokenUsageMetrics
        {
            PromptTokens = 100,
            CompletionTokens = 50,
            ModelUsed = "gpt-4o"
        };

        await _sut.TrackUsageAsync(metrics);

        // Act
        var cost = await _sut.GetEstimatedCostAsync();
        var summary = await _sut.GetUsageSummaryAsync();

        // Assert
        cost.Should().Be(summary.EstimatedCost);
    }

    [Fact]
    public async Task TrackUsageAsync_WithNullMetrics_ShouldNotThrow()
    {
        // Act
        var act = async () => await _sut.TrackUsageAsync(null!);

        // Assert
        await act.Should().NotThrowAsync();
    }

    [Fact]
    public async Task TokenUsageMetrics_TotalTokens_ShouldCalculateCorrectly()
    {
        // Arrange
        var metrics = new TokenUsageMetrics
        {
            PromptTokens = 123,
            CompletionTokens = 456
        };

        await _sut.TrackUsageAsync(metrics);

        // Act & Assert
        metrics.TotalTokens.Should().Be(579);
    }
}
