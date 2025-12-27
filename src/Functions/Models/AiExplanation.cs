namespace CodeReviewAnalyzer.Functions.Models;

public class AiExplanation
{
    public string ViolationId { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public string Explanation { get; set; } = string.Empty;
    public int TokensUsed { get; set; }
}
