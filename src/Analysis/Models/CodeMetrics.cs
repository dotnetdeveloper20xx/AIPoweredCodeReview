namespace CodeReviewAnalyzer.Analysis.Models;

public class CodeMetrics
{
    public int TotalLines { get; set; }
    public int CodeLines { get; set; }
    public int CommentLines { get; set; }
    public int BlankLines { get; set; }
    public double AverageCyclomaticComplexity { get; set; }
    public int MaxCyclomaticComplexity { get; set; }
    public double MaintainabilityIndex { get; set; }
    public Dictionary<string, int> MethodComplexities { get; set; } = new();
}
