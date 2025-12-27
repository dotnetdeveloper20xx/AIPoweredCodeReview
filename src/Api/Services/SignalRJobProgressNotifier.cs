using CodeReviewAnalyzer.Api.Hubs;
using CodeReviewAnalyzer.Shared.Models;
using Microsoft.AspNetCore.SignalR;

namespace CodeReviewAnalyzer.Api.Services;

public class SignalRJobProgressNotifier : IJobProgressNotifier
{
    private readonly IHubContext<JobProgressHub> _hubContext;
    private readonly ILogger<SignalRJobProgressNotifier> _logger;

    public SignalRJobProgressNotifier(
        IHubContext<JobProgressHub> hubContext,
        ILogger<SignalRJobProgressNotifier> logger)
    {
        _hubContext = hubContext;
        _logger = logger;
    }

    public async Task NotifyJobUpdated(AnalysisJob job)
    {
        _logger.LogInformation("Broadcasting job update: {JobId} - {Status}", job.Id, job.Status);
        await _hubContext.Clients.All.SendAsync("JobUpdated", job);
    }
}
