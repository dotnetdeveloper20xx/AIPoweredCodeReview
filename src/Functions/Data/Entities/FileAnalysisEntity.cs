using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CodeReviewAnalyzer.Functions.Data.Entities;

[Table("FileAnalyses")]
public class FileAnalysisEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    public string JobId { get; set; } = string.Empty;

    [Required]
    public string FilePath { get; set; } = string.Empty;

    public int ViolationCount { get; set; }

    // Metrics
    public int TotalLines { get; set; }
    public int CodeLines { get; set; }
    public int CommentLines { get; set; }
    public int BlankLines { get; set; }
    public double AverageCyclomaticComplexity { get; set; }
    public int MaxCyclomaticComplexity { get; set; }
    public double MaintainabilityIndex { get; set; }

    public DateTime AnalyzedAt { get; set; }

    // Navigation properties
    [ForeignKey(nameof(JobId))]
    public virtual AnalysisJobEntity? Job { get; set; }

    public virtual ICollection<ViolationEntity> Violations { get; set; } = new List<ViolationEntity>();
}
