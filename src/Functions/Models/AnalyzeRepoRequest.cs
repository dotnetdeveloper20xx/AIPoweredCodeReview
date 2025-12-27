namespace CodeReviewAnalyzer.Functions.Models;

public class AnalyzeRepoRequest
{
    public string JobId { get; set; } = string.Empty;
    public string RepositoryUrl { get; set; } = string.Empty;
    public string? BranchName { get; set; }
    public int MaxFilesToAnalyze { get; set; } = 100;
}
