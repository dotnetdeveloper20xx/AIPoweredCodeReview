using CodeReviewAnalyzer.Analysis.Models;

namespace CodeReviewAnalyzer.Functions.Models;

public class FileAnalysisResult
{
    public string FilePath { get; set; } = string.Empty;
    public List<RuleViolation> Violations { get; set; } = new();
    public CodeMetrics? Metrics { get; set; }
}
