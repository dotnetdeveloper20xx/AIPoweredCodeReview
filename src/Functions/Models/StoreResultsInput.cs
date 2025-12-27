namespace CodeReviewAnalyzer.Functions.Models;

public class StoreResultsInput
{
    public string JobId { get; set; } = string.Empty;
    public List<FileAnalysisResult> AnalysisResults { get; set; } = new();
    public List<AiExplanation> Explanations { get; set; } = new();
}
