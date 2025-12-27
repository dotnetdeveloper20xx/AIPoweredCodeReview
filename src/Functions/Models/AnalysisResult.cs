namespace CodeReviewAnalyzer.Functions.Models;

public class AnalysisResult
{
    public string JobId { get; set; } = string.Empty;
    public int FileCount { get; set; }
    public int TotalViolations { get; set; }
    public int TotalTokensUsed { get; set; }
    public DateTime CompletedAt { get; set; }
}
