namespace CodeReviewAnalyzer.Ai.Configuration;

/// <summary>
/// Azure OpenAI specific configuration
/// </summary>
public class AzureOpenAIOptions
{
    /// <summary>
    /// Azure OpenAI endpoint (e.g., https://your-resource.openai.azure.com/)
    /// </summary>
    public string Endpoint { get; set; } = string.Empty;

    /// <summary>
    /// Azure OpenAI API key
    /// </summary>
    public string ApiKey { get; set; } = string.Empty;

    /// <summary>
    /// Deployment name for the model
    /// </summary>
    public string DeploymentName { get; set; } = string.Empty;

    /// <summary>
    /// API version (e.g., "2024-02-15-preview")
    /// </summary>
    public string ApiVersion { get; set; } = "2024-02-15-preview";
}
