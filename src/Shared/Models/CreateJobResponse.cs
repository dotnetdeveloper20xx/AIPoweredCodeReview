namespace CodeReviewAnalyzer.Shared.Models;

public class CreateJobResponse
{
    public string JobId { get; set; } = string.Empty;
    public JobStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
}
