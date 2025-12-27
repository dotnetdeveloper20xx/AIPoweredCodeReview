namespace CodeReviewAnalyzer.Shared.Models;

public class AnalysisJob
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string RepositoryUrl { get; set; } = string.Empty;
    public string? FileName { get; set; }
    public JobStatus Status { get; set; } = JobStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string? ErrorMessage { get; set; }
    public int ProgressPercentage { get; set; } = 0;

    // Analysis Results (populated after analysis completes)
    public int? TotalViolations { get; set; }
    public int? CriticalViolations { get; set; }
    public int? ErrorViolations { get; set; }
    public int? WarningViolations { get; set; }
    public int? InfoViolations { get; set; }
    public double? MaintainabilityIndex { get; set; }
    public int? MaxComplexity { get; set; }
}

public enum JobStatus
{
    Pending,
    Running,
    Completed,
    Failed
}
