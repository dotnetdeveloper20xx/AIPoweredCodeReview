using System.Collections.Concurrent;
using CodeReviewAnalyzer.Shared.Models;

namespace CodeReviewAnalyzer.Api.Services;

public class InMemoryJobQueueService : IJobQueueService
{
    private readonly ConcurrentDictionary<string, AnalysisJob> _jobs = new();
    private readonly ILogger<InMemoryJobQueueService> _logger;

    public InMemoryJobQueueService(ILogger<InMemoryJobQueueService> logger)
    {
        _logger = logger;
    }

    public string EnqueueJob(string repositoryUrl)
    {
        var job = new AnalysisJob
        {
            RepositoryUrl = repositoryUrl,
            Status = JobStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        _jobs.TryAdd(job.Id, job);
        _logger.LogInformation("Job {JobId} enqueued for repository {RepositoryUrl}", job.Id, repositoryUrl);

        return job.Id;
    }

    public AnalysisJob? GetJob(string jobId)
    {
        _jobs.TryGetValue(jobId, out var job);
        return job;
    }

    public IEnumerable<AnalysisJob> GetAllJobs()
    {
        return _jobs.Values.OrderByDescending(j => j.CreatedAt);
    }

    public bool UpdateJobStatus(string jobId, JobStatus status, int progressPercentage = 0)
    {
        if (!_jobs.TryGetValue(jobId, out var job))
        {
            _logger.LogWarning("Attempted to update non-existent job {JobId}", jobId);
            return false;
        }

        job.Status = status;
        job.ProgressPercentage = progressPercentage;

        if (status == JobStatus.Running && job.StartedAt == null)
        {
            job.StartedAt = DateTime.UtcNow;
        }

        if (status == JobStatus.Completed || status == JobStatus.Failed)
        {
            job.CompletedAt = DateTime.UtcNow;
            job.ProgressPercentage = 100;
        }

        _logger.LogInformation("Job {JobId} status updated to {Status} ({Progress}%)",
            jobId, status, progressPercentage);

        return true;
    }
}
