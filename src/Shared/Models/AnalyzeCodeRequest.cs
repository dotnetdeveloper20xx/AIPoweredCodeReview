namespace CodeReviewAnalyzer.Shared.Models;

public class AnalyzeCodeRequest
{
    public string Code { get; set; } = string.Empty;
    public string FileName { get; set; } = "source.cs";
}
