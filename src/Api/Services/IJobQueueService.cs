using CodeReviewAnalyzer.Shared.Models;

namespace CodeReviewAnalyzer.Api.Services;

public interface IJobQueueService
{
    string EnqueueJob(string repositoryUrl);
    AnalysisJob? GetJob(string jobId);
    IEnumerable<AnalysisJob> GetAllJobs();
    bool UpdateJobStatus(string jobId, JobStatus status, int progressPercentage = 0);
}
