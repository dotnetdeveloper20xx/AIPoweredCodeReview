using CodeReviewAnalyzer.Analysis.Models;

namespace CodeReviewAnalyzer.Functions.Models;

public class ViolationInput
{
    public RuleViolation Violation { get; set; } = new();
    public string CodeContext { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
}
