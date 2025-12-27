namespace CodeReviewAnalyzer.Analysis.Models;

public class AnalysisResult
{
    public string FilePath { get; set; } = string.Empty;
    public List<RuleViolation> Violations { get; set; } = new();
    public CodeMetrics Metrics { get; set; } = new();
    public bool Success { get; set; }
    public string? ErrorMessage { get; set; }
    public DateTime AnalyzedAt { get; set; } = DateTime.UtcNow;
}
