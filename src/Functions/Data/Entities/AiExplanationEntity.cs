using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CodeReviewAnalyzer.Functions.Data.Entities;

[Table("AiExplanations")]
public class AiExplanationEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    public int ViolationId { get; set; }

    [Required]
    [Column(TypeName = "nvarchar(max)")]
    public string Explanation { get; set; } = string.Empty;

    public int TokensUsed { get; set; }

    public DateTime GeneratedAt { get; set; }

    // Navigation properties
    [ForeignKey(nameof(ViolationId))]
    public virtual ViolationEntity? Violation { get; set; }
}
