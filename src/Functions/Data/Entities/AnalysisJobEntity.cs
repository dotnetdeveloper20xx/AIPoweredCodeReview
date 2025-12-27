using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CodeReviewAnalyzer.Functions.Data.Entities;

[Table("AnalysisJobs")]
public class AnalysisJobEntity
{
    [Key]
    public string JobId { get; set; } = string.Empty;

    [Required]
    public string RepositoryUrl { get; set; } = string.Empty;

    public string? BranchName { get; set; }

    public int FileCount { get; set; }

    public int TotalViolations { get; set; }

    public int TotalTokensUsed { get; set; }

    public DateTime StartedAt { get; set; }

    public DateTime CompletedAt { get; set; }

    public string Status { get; set; } = "Completed";

    // Navigation properties
    public virtual ICollection<FileAnalysisEntity> FileAnalyses { get; set; } = new List<FileAnalysisEntity>();
}
