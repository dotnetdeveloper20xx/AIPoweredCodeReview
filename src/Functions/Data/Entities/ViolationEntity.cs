using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CodeReviewAnalyzer.Functions.Data.Entities;

[Table("Violations")]
public class ViolationEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    public int FileAnalysisId { get; set; }

    [Required]
    public string RuleId { get; set; } = string.Empty;

    [Required]
    public string RuleName { get; set; } = string.Empty;

    [Required]
    public string Message { get; set; } = string.Empty;

    [Required]
    public string Severity { get; set; } = string.Empty;

    public int LineNumber { get; set; }

    public int CharPosition { get; set; }

    [Column(TypeName = "nvarchar(max)")]
    public string CodeSnippet { get; set; } = string.Empty;

    // Navigation properties
    [ForeignKey(nameof(FileAnalysisId))]
    public virtual FileAnalysisEntity? FileAnalysis { get; set; }

    public virtual AiExplanationEntity? AiExplanation { get; set; }
}
