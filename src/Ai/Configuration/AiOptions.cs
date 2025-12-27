namespace CodeReviewAnalyzer.Ai.Configuration;

/// <summary>
/// Configuration options for AI services
/// </summary>
public class AiOptions
{
    public const string SectionName = "Ai";

    /// <summary>
    /// Provider to use: "AzureOpenAI" or "OpenAI"
    /// </summary>
    public string Provider { get; set; } = "AzureOpenAI";

    /// <summary>
    /// Azure OpenAI configuration
    /// </summary>
    public AzureOpenAIOptions AzureOpenAI { get; set; } = new();

    /// <summary>
    /// OpenAI configuration
    /// </summary>
    public OpenAIOptions OpenAI { get; set; } = new();

    /// <summary>
    /// Default model to use for explanations
    /// </summary>
    public string DefaultModel { get; set; } = "gpt-4o";

    /// <summary>
    /// Maximum tokens for AI responses
    /// </summary>
    public int MaxTokens { get; set; } = 1000;

    /// <summary>
    /// Temperature for AI responses (0.0 - 2.0)
    /// </summary>
    public double Temperature { get; set; } = 0.7;

    /// <summary>
    /// Enable guardrails for secret detection and prompt injection
    /// </summary>
    public bool EnableGuardrails { get; set; } = true;

    /// <summary>
    /// Enable token usage tracking
    /// </summary>
    public bool EnableTokenTracking { get; set; } = true;
}
