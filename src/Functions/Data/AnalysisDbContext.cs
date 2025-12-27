using CodeReviewAnalyzer.Functions.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace CodeReviewAnalyzer.Functions.Data;

public class AnalysisDbContext : DbContext
{
    public AnalysisDbContext(DbContextOptions<AnalysisDbContext> options)
        : base(options)
    {
    }

    public DbSet<AnalysisJobEntity> AnalysisJobs { get; set; } = null!;
    public DbSet<FileAnalysisEntity> FileAnalyses { get; set; } = null!;
    public DbSet<ViolationEntity> Violations { get; set; } = null!;
    public DbSet<AiExplanationEntity> AiExplanations { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure relationships
        modelBuilder.Entity<AnalysisJobEntity>()
            .HasMany(j => j.FileAnalyses)
            .WithOne(f => f.Job)
            .HasForeignKey(f => f.JobId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<FileAnalysisEntity>()
            .HasMany(f => f.Violations)
            .WithOne(v => v.FileAnalysis)
            .HasForeignKey(v => v.FileAnalysisId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ViolationEntity>()
            .HasOne(v => v.AiExplanation)
            .WithOne(e => e.Violation)
            .HasForeignKey<AiExplanationEntity>(e => e.ViolationId)
            .OnDelete(DeleteBehavior.Cascade);

        // Indexes for performance
        modelBuilder.Entity<AnalysisJobEntity>()
            .HasIndex(j => j.CompletedAt);

        modelBuilder.Entity<FileAnalysisEntity>()
            .HasIndex(f => f.JobId);

        modelBuilder.Entity<ViolationEntity>()
            .HasIndex(v => v.FileAnalysisId);

        modelBuilder.Entity<ViolationEntity>()
            .HasIndex(v => v.Severity);

        modelBuilder.Entity<AiExplanationEntity>()
            .HasIndex(e => e.ViolationId)
            .IsUnique();
    }
}
