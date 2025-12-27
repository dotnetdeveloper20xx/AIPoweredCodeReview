namespace CodeReviewAnalyzer.Ai.Configuration;

/// <summary>
/// OpenAI API specific configuration
/// </summary>
public class OpenAIOptions
{
    /// <summary>
    /// OpenAI API key
    /// </summary>
    public string ApiKey { get; set; } = string.Empty;

    /// <summary>
    /// Organization ID (optional)
    /// </summary>
    public string? OrganizationId { get; set; }

    /// <summary>
    /// Model name (e.g., "gpt-4o", "gpt-4-turbo")
    /// </summary>
    public string ModelName { get; set; } = "gpt-4o";
}
