namespace CodeReviewAnalyzer.Analysis.Models;

public class RuleViolation
{
    public string RuleId { get; set; } = string.Empty;
    public string RuleName { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public Severity Severity { get; set; }
    public int LineNumber { get; set; }
    public int CharPosition { get; set; }
    public string CodeSnippet { get; set; } = string.Empty;
}

public enum Severity
{
    Info,
    Warning,
    Error,
    Critical
}
