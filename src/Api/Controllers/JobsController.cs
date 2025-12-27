using CodeReviewAnalyzer.Api.Services;
using CodeReviewAnalyzer.Shared.Models;
using Microsoft.AspNetCore.Mvc;

namespace CodeReviewAnalyzer.Api.Controllers;

[ApiController]
[Route("api/analysis/[controller]")]
public class JobsController : ControllerBase
{
    private readonly IJobQueueService _jobQueue;
    private readonly IJobProgressNotifier _notifier;
    private readonly ILogger<JobsController> _logger;

    public JobsController(
        IJobQueueService jobQueue,
        IJobProgressNotifier notifier,
        ILogger<JobsController> logger)
    {
        _jobQueue = jobQueue;
        _notifier = notifier;
        _logger = logger;
    }

    [HttpPost]
    public async Task<ActionResult<CreateJobResponse>> CreateJob([FromBody] CreateJobRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.RepositoryUrl))
        {
            return BadRequest(new { Error = "Repository URL is required" });
        }

        var jobId = _jobQueue.EnqueueJob(request.RepositoryUrl);
        var job = _jobQueue.GetJob(jobId);

        if (job == null)
        {
            return StatusCode(500, new { Error = "Failed to create job" });
        }

        // Notify clients about new job
        await _notifier.NotifyJobUpdated(job);

        // Simulate job progress (will be replaced with real orchestration in Sprint 4)
        _ = Task.Run(async () =>
        {
            await Task.Delay(1000);
            _jobQueue.UpdateJobStatus(jobId, JobStatus.Running, 25);
            await _notifier.NotifyJobUpdated(_jobQueue.GetJob(jobId)!);

            await Task.Delay(2000);
            _jobQueue.UpdateJobStatus(jobId, JobStatus.Running, 50);
            await _notifier.NotifyJobUpdated(_jobQueue.GetJob(jobId)!);

            await Task.Delay(2000);
            _jobQueue.UpdateJobStatus(jobId, JobStatus.Running, 75);
            await _notifier.NotifyJobUpdated(_jobQueue.GetJob(jobId)!);

            await Task.Delay(1000);
            _jobQueue.UpdateJobStatus(jobId, JobStatus.Completed, 100);
            await _notifier.NotifyJobUpdated(_jobQueue.GetJob(jobId)!);
        });

        return CreatedAtAction(nameof(GetJob), new { id = jobId }, new CreateJobResponse
        {
            JobId = job.Id,
            Status = job.Status,
            CreatedAt = job.CreatedAt
        });
    }

    [HttpGet("{id}")]
    public ActionResult<AnalysisJob> GetJob(string id)
    {
        var job = _jobQueue.GetJob(id);
        if (job == null)
        {
            return NotFound(new { Error = $"Job {id} not found" });
        }

        return Ok(job);
    }

    [HttpGet]
    public ActionResult<IEnumerable<AnalysisJob>> GetAllJobs()
    {
        var jobs = _jobQueue.GetAllJobs();
        return Ok(jobs);
    }
}
